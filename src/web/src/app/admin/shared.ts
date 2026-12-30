import { Component, computed, DestroyRef, inject, Injectable, input, model, output, signal } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { Observable, of, startWith, Subject, switchMap, tap } from 'rxjs';
import { api, Session } from '../session';
import { Branch, load, Page, problem, record, Result } from '../data';
import { policy, tooLong } from '../change-password';

export interface User { id: string; userName: string; working: boolean; managementBranchId: string | null }
export interface Role { id: string; code: string; displayName: string; version: string }

export const messages: Partial<Record<string, string>> = {
  forbidden: 'Bạn chỉ có quyền xem.',
  self_grant: 'Bạn không thể thay đổi vai trò của chính mình.',
  target_exceeds_authority: 'Người này có quyền vượt thẩm quyền của bạn nên bạn không thể thay đổi.',
  grant_exceeds_authority: 'Có vai trò hoặc phạm vi vượt thẩm quyền của bạn. Chưa lưu thay đổi nào.',
  self_role: 'Bạn đang giữ vai trò này nên không thể sửa quyền của nó.',
  role_exceeds_authority: 'Vai trò có quyền vượt thẩm quyền của bạn nên bạn không thể thay đổi.',
  branch_out_of_scope: 'Chi nhánh quản lý nằm ngoài phạm vi của bạn.',
  last_global_admin: 'Hệ thống phải còn ít nhất một quản trị toàn hệ thống.',
  user_name_taken: 'Tên đăng nhập đã được dùng.',
  user_name_invalid: 'Tên đăng nhập dài 1–128 ký tự, chỉ gồm chữ không dấu, số và các ký tự - . _ @ +',
  role_code_taken: 'Mã vai trò đã được dùng.',
  role_code_invalid: 'Mã vai trò dài 1–64 ký tự, chỉ gồm chữ không dấu, số, dấu chấm, gạch dưới hoặc gạch nối.',
  display_name_invalid: 'Tên hiển thị dài 1–150 ký tự.',
  name_invalid: 'Tên chi nhánh dài 1–150 ký tự.',
  role_unknown: 'Có vai trò không còn tồn tại. Hãy tải lại trang.',
  branch_unknown: 'Chi nhánh không còn tồn tại. Hãy chọn lại.',
  permission_unknown: 'Có quyền không còn trong danh mục. Hãy tải lại trang.',
  scope_required: 'Vui lòng chọn phạm vi cho từng vai trò.',
  branch_required: 'Vui lòng chọn ít nhất một chi nhánh cho phạm vi theo chi nhánh.',
  too_many_items: 'Tối đa 20 vai trò và 300 lượt chọn chi nhánh. Cần nhiều hơn, hãy dùng phạm vi toàn hệ thống.',
  management_branch_required: 'Vui lòng chọn chi nhánh quản lý.',
  password_required: 'Vui lòng nhập mật khẩu và xác nhận.',
  password_mismatch: 'Xác nhận không khớp với mật khẩu.',
  password_too_long: tooLong,
  password_policy: policy,
};
// 403 theo thẩm quyền trên dữ liệu đích: giữ biểu mẫu để người dùng sửa lựa chọn.
const authority = ['self_grant', 'target_exceeds_authority', 'grant_exceeds_authority', 'self_role',
  'role_exceeds_authority', 'branch_out_of_scope'];

export function validName(value: string) {
  const name = value.trim();
  return name.length > 0 && name.length <= 150 && !/\p{Cc}/u.test(name);
}

// Trạng thái của một lệnh ghi. Tạo khi khởi tạo component.
export class Saver {
  private readonly destroy = inject(DestroyRef);
  private readonly session = inject(Session);
  readonly busy = signal(false);
  readonly error = signal('');
  readonly notice = signal('');
  // Phải tải bản mới trước khi lưu tiếp: bản cũ hoặc chưa rõ kết quả.
  readonly locked = signal(false);

  reset() {
    this.error.set('');
    this.notice.set('');
    this.locked.set(false);
  }

  fail(code: string) {
    this.notice.set('');
    this.error.set(messages[code] ?? 'Không thể lưu. Vui lòng kiểm tra lại thông tin.');
  }

  send<T>(request: Observable<T>, done: (value: T) => void, denied: (status: number) => void) {
    if (this.busy() || this.locked()) return;
    this.reset();
    this.busy.set(true);
    request.pipe(takeUntilDestroyed(this.destroy)).subscribe({
      next: value => {
        this.busy.set(false);
        done(value);
      },
      error: ({status, error}: HttpErrorResponse) => {
        this.busy.set(false);
        const code: string = error?.code ?? '';
        if (status === 401) return; // Bộ chặn đã xóa phiên.
        if (code === 'version_conflict') {
          this.locked.set(true);
          this.error.set('Dữ liệu đã được người khác thay đổi. Hãy tải bản mới rồi sửa lại.');
        } else if (status === 0 || status === 408 || status >= 500) {
          this.locked.set(true);
          this.error.set('Chưa rõ kết quả lưu. Hãy tải lại để kiểm tra trước khi sửa tiếp.');
        } else if (status === 429) {
          this.error.set('Quá nhiều lệnh trong thời gian ngắn. Vui lòng đợi một phút rồi thử lại.');
        } else if (status === 404 || (status === 403 && !authority.includes(code))) {
          denied(status);
          this.session.recheck.next();
        } else {
          this.fail(code);
        }
      },
    });
  }
}

export const lostAccess = 'Bạn không còn quyền thực hiện thao tác này.';

// Bản ghi theo :id kèm lệnh lưu. Lưu xong đọc lại từ máy chủ, mất quyền thì xóa dữ liệu đang hiển thị.
export function editable<T>(what: string, fetch: (id: string) => Observable<T>) {
  const saver = new Saver();
  const page = record(what, fetch, () => saver.reset());
  return {
    ...page, saver,
    reload() { saver.reset(); page.refresh(); },
    save(request: Observable<unknown>, message: string) {
      saver.send(request, () => {
        saver.notice.set(message);
        page.refresh();
      }, status => page.result.set(status === 404 ? problem(404, what) : {error: lostAccess}));
    },
  };
}

@Component({
  selector: 'elms-saver',
  template: `
    @if(saver().error()) { <p role="alert">{{saver().error()}}</p> }
    @if(saver().locked()) { <button type="button" (click)="reload.emit()">Tải bản mới</button> }
    <div role="status">@if(saver().notice()) {<p class="notice">{{saver().notice()}}</p>}</div>
  `,
})
export class SaverView {
  readonly saver = input.required<Saver>();
  readonly reload = output<void>();
}

// Tên chi nhánh theo quyền xem hiện tại. Cung cấp riêng cho từng màn hình.
@Injectable()
export class BranchDirectory {
  private readonly http = inject(HttpClient);
  private readonly session = inject(Session);
  private readonly names = signal(new Map<string, string>());
  private readonly refresh = new Subject<void>();
  readonly first = signal<Result<Page<Branch>>>({});

  constructor() {
    const access = computed(() => JSON.stringify(this.session.access('branch.read') ?? null));
    toObservable(access).pipe(
      tap(() => this.names.set(new Map())),
      switchMap(value => value === 'null' ? of({}) : this.refresh.pipe(
        startWith(undefined), switchMap(() => this.find('')))),
      takeUntilDestroyed()
    ).subscribe(result => this.first.set(result));
  }

  retry() { this.refresh.next(); }

  find(search: string) {
    const params: Record<string, string | number> = search ? {search, pageSize: 100} : {pageSize: 100};
    return load(this.http.get<Page<Branch>>(api + '/branches', {params}).pipe(tap(page =>
      this.names.update(names => new Map([...names, ...page.items.map(x => [x.id, x.code + ' · ' + x.name] as const)]))
    )));
  }

  label(id: string | null) { return id === null ? 'Chưa xác định chi nhánh' : this.names().get(id) ?? id; }
}

@Component({
  selector: 'elms-branch-picker',
  template: `
    <fieldset class="picker" [disabled]="disabled()">
      <legend>{{legend()}}</legend>
      @if(readable()) {
        <div class="find">
          <label>Tìm theo mã hoặc tên<input type="search" #text (keydown.enter)="$event.preventDefault(); search(text.value)"></label>
          <button type="button" (click)="search(text.value)">Tìm chi nhánh</button>
        </div>
      }
      @if(multiple()) {
        <div class="checks">
          @for(id of options(); track id) {
            <label class="check"><input type="checkbox" [checked]="value().includes(id)" (change)="toggle(id)">{{directory.label(id)}}</label>
          }
        </div>
      } @else {
        <label>Chọn chi nhánh
          <select #choice (change)="value.set(choice.value ? [choice.value] : [])">
            <option value="" [selected]="!value().length">{{placeholder()}}</option>
            @for(id of options(); track id) {
              <option [value]="id" [selected]="value()[0] === id">{{directory.label(id)}}</option>
            }
          </select>
        </label>
      }
      <div aria-live="polite">
        @if(list().error) {
          <p class="hint">Không tải được tên chi nhánh. <button type="button" (click)="retry()">Thử lại</button></p>
        } @else if(list().value; as page) {
          @if(page.totalCount > page.items.length) {
            <p class="hint">Đang hiện {{page.items.length}} trong {{page.totalCount}} chi nhánh. Hãy tìm để thu hẹp.</p>
          } @else if(!options().length) { <p class="hint">Không có chi nhánh phù hợp.</p> }
        } @else if(!readable() && !options().length) {
          <p class="hint">Bạn không có quyền xem chi nhánh nên chưa có danh sách để chọn.</p>
        }
      </div>
    </fieldset>
  `,
})
export class BranchPicker {
  private readonly session = inject(Session);
  protected readonly directory = inject(BranchDirectory);
  private readonly searches = new Subject<string>();
  private readonly found = signal<Result<Page<Branch>> | null>(null);
  private last = '';
  readonly legend = input.required<string>();
  readonly placeholder = input('— Chọn chi nhánh —');
  readonly allowed = input<string[] | null>(null); // null là mọi chi nhánh
  readonly multiple = input(false);
  readonly disabled = input(false);
  readonly value = model<string[]>([]);

  protected readonly readable = computed(() => this.session.can('branch.read'));
  protected readonly list = computed(() => this.found() ?? this.directory.first());
  protected readonly options = computed(() => {
    const allowed = this.allowed();
    const listed = (this.list().value?.items ?? []).map(x => x.id).filter(id => !allowed || allowed.includes(id));
    // Chi nhánh được chọn nhưng không được xem thì chỉ có định danh.
    const unnamed = (allowed ?? []).filter(id => !this.session.can('branch.read', id));
    return [...new Set([...listed, ...unnamed, ...this.value()])];
  });

  constructor() {
    this.searches.pipe(switchMap(text => this.directory.find(text)), takeUntilDestroyed())
      .subscribe(result => this.found.set(result));
  }

  protected search(text: string) { this.last = text.trim(); this.searches.next(this.last); }
  protected retry() { if (this.found()) this.searches.next(this.last); else this.directory.retry(); }
  protected toggle(id: string) {
    this.value.update(ids => ids.includes(id) ? ids.filter(x => x !== id) : [...ids, id]);
  }
}
