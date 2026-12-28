import { Component, DestroyRef, inject, signal } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, RouterLink, RouterOutlet } from '@angular/router';
import { catchError, map, merge, Observable, of, startWith, Subject, switchMap } from 'rxjs';
import { Session, api } from './session';

interface Branch { id: string; code: string; name: string }
interface BranchPage { items: Branch[]; page: number; pageSize: number; totalCount: number; totalPages: number }
interface Result<T> { value?: T; error?: string; retry?: boolean }

export function problem(status: number): Result<never> {
  switch (status) {
    case 400: return {error: 'Thông tin tìm kiếm không hợp lệ.'};
    case 401: return {error: 'Phiên đã hết hạn.'};
    case 403: return {error: 'Bạn không có quyền xem chi nhánh.'};
    case 404: return {error: 'Không tìm thấy chi nhánh.'};
    default: return {error: 'Không thể tải dữ liệu. Vui lòng kiểm tra kết nối.', retry: true};
  }
}

// Bỏ kết quả cũ ngay khi bắt đầu truy vấn hoặc đổi phạm vi.
function load<T>(source: Observable<T>): Observable<Result<T>> {
  return source.pipe(
    map(value => ({value})),
    catchError((err: HttpErrorResponse) => of(problem(err.status))),
    startWith({})
  );
}

@Component({
  imports: [RouterLink, RouterOutlet],
  template: `
    @if(session.token()) {
      <header>
        <div class="wrap bar">
          <a routerLink="/branches" class="brand"><img src="mark.svg" width="36" height="36" alt="">ELMS</a>
          <span class="username">{{user()}}</span>
          <a class="account" routerLink="/account/change-password">Đổi mật khẩu</a>
          <button (click)="logout()" [disabled]="busy()">{{busy() ? 'Đang thoát…' : 'Đăng xuất'}}</button>
        </div>
      </header>
      <main class="wrap space">
        @if(error()) { <p role="alert">{{error()}}</p> }
        <router-outlet/>
      </main>
    }
  `,
})
export class Workspace {
  protected readonly session = inject(Session);
  private readonly destroy = inject(DestroyRef);
  protected readonly busy = signal(false);
  protected readonly error = signal('');
  protected readonly user = signal('');

  constructor() {
    this.session.profile().pipe(takeUntilDestroyed()).subscribe({
      next: profile => this.user.set(profile.userName),
      error: () => this.user.set(''),
    });
  }

  logout() {
    if (this.busy()) return;
    this.busy.set(true);
    this.error.set('');
    this.session.logout().pipe(takeUntilDestroyed(this.destroy)).subscribe({
      error: () => {
        this.busy.set(false);
        this.error.set('Chưa thể đăng xuất. Vui lòng kiểm tra kết nối và thử đăng xuất lại.');
      },
    });
  }
}

@Component({
  imports: [RouterLink, ReactiveFormsModule],
  templateUrl: './branches.html',
})
export class Branches {
  private readonly http = inject(HttpClient);
  private readonly refresh = new Subject<void>();
  protected readonly form = inject(FormBuilder).nonNullable.group({
    search: '', code: '', sort: 'code', pageSize: 20,
  });
  protected readonly result = signal<Result<BranchPage>>({});
  private query = {...this.form.getRawValue(), page: 1};

  constructor() {
    this.refresh.pipe(
      startWith(undefined),
      switchMap(() => load(this.http.get<BranchPage>(api + '/branches', { params: this.query }))),
      takeUntilDestroyed()
    ).subscribe(response => this.result.set(response));
  }

  search() {
    const q = this.form.getRawValue();
    this.query = {...q, search: q.search.trim(), code: q.code.trim(), page: 1};
    this.retry();
  }

  clear() { this.form.reset(); this.search(); }
  retry() { this.refresh.next(); }
  page(page: number) {
    this.query = {...this.query, page};
    this.form.patchValue(this.query);
    this.retry();
  }
}

@Component({
  imports: [RouterLink],
  template: `
    <a class="back" routerLink="/branches">← Danh sách chi nhánh</a>
    <div class="tile detail" aria-live="polite">
      <p class="eyebrow">Chi tiết chi nhánh</p>
      @if(result().value; as item) {
        <h1>{{item.name}}</h1>
        <dl><dt>Mã chi nhánh</dt><dd>{{item.code}}</dd>
        <dt>Định danh</dt><dd>{{item.id}}</dd></dl>
      } @else if(result().error) {
        <p role="alert">{{result().error}}</p>
        @if(result().retry){<button (click)="refresh.next()">Thử lại</button>}
      } @else { <p>Đang tải chi nhánh…</p> }
    </div>
  `,
})
export class Detail {
  private readonly route = inject(ActivatedRoute);
  private readonly http = inject(HttpClient);
  protected readonly refresh = new Subject<void>();
  protected readonly result = signal<Result<Branch>>({});

  constructor() {
    merge(this.route.paramMap, this.refresh).pipe(
      switchMap(() => {
        const id = this.route.snapshot.paramMap.get('id') ?? '';
        if (!/^[a-zA-Z0-9-]+$/.test(id)) return of(problem(404));
        return load(this.http.get<Branch>(api + '/branches/' + encodeURIComponent(id)));
      }),
      takeUntilDestroyed()
    ).subscribe(response => this.result.set(response));
  }
}
