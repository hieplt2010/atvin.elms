import { Component, inject, input, output, signal } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { FormBuilder } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';
import { catchError, map, merge, Observable, of, startWith, Subject, switchMap, tap } from 'rxjs';
import { api } from './session';

export interface Branch { id: string; code: string; name: string }
export interface Page<T> { items: T[]; page: number; pageSize: number; totalCount: number; totalPages: number }
export interface Result<T> { value?: T; error?: string; retry?: boolean }
type Filters = Record<string, string | number>;

export function problem(status: number, what = 'chi nhánh'): Result<never> {
  switch (status) {
    case 400: return {error: 'Thông tin tìm kiếm không hợp lệ.'};
    case 401: return {error: 'Phiên đã hết hạn.'};
    case 403: return {error: `Bạn không có quyền xem ${what}.`};
    case 404: return {error: `Không tìm thấy ${what}.`};
    default: return {error: 'Không thể tải dữ liệu. Vui lòng kiểm tra kết nối.', retry: true};
  }
}

// Bỏ kết quả cũ ngay khi bắt đầu truy vấn hoặc đổi phạm vi.
export function load<T>(source: Observable<T>, what?: string): Observable<Result<T>> {
  return source.pipe(
    map(value => ({value})),
    catchError((err: HttpErrorResponse) => of(problem(err.status, what))),
    startWith({})
  );
}

// Tải bản ghi theo :id trên đường dẫn. Gọi khi khởi tạo component.
export function record<T>(what: string, fetch: (id: string) => Observable<T>, opened = () => {}) {
  const route = inject(ActivatedRoute);
  const refresh = new Subject<void>();
  const result = signal<Result<T>>({});
  const id = () => route.snapshot.paramMap.get('id') ?? '';
  merge(route.paramMap.pipe(tap(opened)), refresh).pipe(
    switchMap(() => /^[a-zA-Z0-9-]+$/.test(id()) ? load(fetch(id()), what) : of(problem(404, what))),
    takeUntilDestroyed()
  ).subscribe(response => result.set(response));
  return {id, result, refresh: () => refresh.next()};
}

// Danh sách lọc, sắp xếp, phân trang phía máy chủ. Nhấn Tìm để áp dụng bộ lọc.
export abstract class Listing<T> {
  protected readonly http = inject(HttpClient);
  private readonly refresh = new Subject<void>();
  protected readonly form;
  protected readonly result = signal<Result<Page<T>>>({});
  private query: Filters;

  constructor(path: string, what: string, filters: Filters) {
    this.form = inject(FormBuilder).nonNullable.group(filters);
    this.query = {...filters, page: 1};
    this.refresh.pipe(
      startWith(undefined),
      switchMap(() => load(this.http.get<Page<T>>(api + path, {
        params: Object.fromEntries(Object.entries(this.query).filter(([, value]) => value !== '')),
      }), what)),
      takeUntilDestroyed()
    ).subscribe(response => this.result.set(response));
  }

  search() {
    const filters: Filters = this.form.getRawValue();
    for (const [key, value] of Object.entries(filters)) {
      if (typeof value === 'string') filters[key] = value.trim();
    }
    this.query = {...filters, page: 1};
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
  selector: 'elms-pager',
  template: `
    <nav aria-label="Phân trang">
      <span>{{data().totalCount}} {{unit()}}</span>
      <button type="button" [disabled]="data().page <= 1" (click)="go.emit(data().page - 1)">Trước</button>
      <span>{{data().page}} / {{data().totalPages}}</span>
      <button type="button" [disabled]="data().page >= data().totalPages" (click)="go.emit(data().page + 1)">Sau</button>
    </nav>
  `,
})
export class Pager {
  readonly data = input.required<Page<unknown>>();
  readonly unit = input.required<string>();
  readonly go = output<number>();
}

@Component({
  selector: 'elms-state',
  template: `
    @if(result().error) {
      <div class="empty"><p role="alert">{{result().error}}</p>
      @if(result().retry){<button type="button" (click)="retry.emit()">Thử lại</button>}</div>
    } @else if(!result().value) { <p class="empty">Đang tải {{what()}}…</p> }
  `,
})
export class LoadState {
  readonly result = input.required<Result<unknown>>();
  readonly what = input.required<string>();
  readonly retry = output<void>();
}
