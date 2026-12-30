import { Component, computed, DestroyRef, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ReactiveFormsModule } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router, RouterLink, RouterOutlet } from '@angular/router';
import { catchError, filter, merge, of, switchMap } from 'rxjs';
import { Session, api } from './session';
import { Branch, Listing, LoadState, Pager, problem, record } from './data';

export { problem };

@Component({
  imports: [RouterLink, RouterOutlet],
  template: `
    @if(session.token()) {
      <header>
        <div class="wrap bar">
          <a routerLink="/branches" class="brand"><img src="mark.svg" width="36" height="36" alt="">ELMS</a>
          @if(session.can('user.read') || session.can('user.create') || session.can('role.read')) {
            <nav class="menu" aria-label="Quản trị">
              @if(session.can('user.read')) { <a routerLink="/admin/users">Người dùng</a> }
              @else if(session.can('user.create')) { <a routerLink="/admin/users/new">Tạo người dùng</a> }
              @if(session.can('role.read')) { <a routerLink="/admin/roles">Vai trò</a> }
            </nav>
          }
          <span class="username">{{session.profile()?.userName}}</span>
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

  constructor() {
    merge(inject(Router).events.pipe(filter(event => event instanceof NavigationEnd)), this.session.recheck).pipe(
      switchMap(() => this.session.loadProfile().pipe(catchError(() => of(null)))),
      takeUntilDestroyed()
    ).subscribe(profile => this.session.profile.set(profile));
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
  imports: [RouterLink, ReactiveFormsModule, Pager, LoadState],
  templateUrl: './branches.html',
})
export class Branches extends Listing<Branch> {
  private readonly session = inject(Session);
  protected readonly editOnly = computed(() =>
    (this.session.branches('branch.update') ?? []).filter(id => !this.session.can('branch.read', id)));

  constructor() { super('/branches', 'chi nhánh', {search: '', code: '', sort: 'code', pageSize: 20}); }
}

@Component({
  imports: [RouterLink, LoadState],
  template: `
    <a class="back" routerLink="/branches">← Danh sách chi nhánh</a>
    <div class="tile detail" aria-live="polite">
      <p class="eyebrow">Chi tiết chi nhánh</p>
      @if(branch.result().value; as item) {
        <h1>{{item.name}}</h1>
        <dl><dt>Mã chi nhánh</dt><dd>{{item.code}}</dd>
        <dt>Định danh</dt><dd>{{item.id}}</dd></dl>
        @if(session.can('branch.update', item.id)) {
          <a [routerLink]="['/branches', item.id, 'rename']">Sửa tên chi nhánh</a>
        }
      }
      <elms-state [result]="branch.result()" what="chi nhánh" (retry)="branch.refresh()"/>
    </div>
  `,
})
export class Detail {
  private readonly http = inject(HttpClient);
  protected readonly session = inject(Session);
  protected readonly branch = record('chi nhánh', id => this.http.get<Branch>(api + '/branches/' + id));
}
