import { Component, computed, DestroyRef, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { toSignal } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { map } from 'rxjs';
import { api, Session } from '../session';
import { Listing, LoadState, Pager, record } from '../data';
import { policy } from '../change-password';
import { BranchDirectory, BranchPicker, lostAccess, Saver, SaverView, User } from './shared';

const working = (value: boolean) => value ? 'Đang làm việc' : 'Ngừng làm việc';

@Component({
  imports: [ReactiveFormsModule, RouterLink, Pager, LoadState, BranchPicker],
  providers: [BranchDirectory],
  template: `
    <p class="eyebrow">Quản trị</p>
    <h1>Người dùng</h1>
    @if(session.can('user.create')) { <p class="links"><a routerLink="/admin/users/new">Tạo người dùng</a></p> }
    <section class="tile">
      <form [formGroup]="form" (ngSubmit)="search()" class="filters">
        <label>Tìm kiếm<input type="search" formControlName="search" placeholder="Tên đăng nhập"></label>
        <label>Trạng thái
          <select formControlName="working">
            <option value="">Tất cả</option><option value="true">Đang làm việc</option>
            <option value="false">Ngừng làm việc</option>
          </select>
        </label>
        <label>Sắp xếp
          <select formControlName="sort">
            <option value="userName">Tên A – Z</option><option value="-userName">Tên Z – A</option>
          </select>
        </label>
        <label>Số dòng
          <select formControlName="pageSize">
            @for(size of [10, 20, 50, 100]; track size) {<option [ngValue]="size">{{size}}</option>}
          </select>
        </label>
        <button class="primary">Tìm</button>
        <button type="button" (click)="clear()">Đặt lại</button>
        <elms-branch-picker legend="Chi nhánh quản lý" placeholder="Tất cả chi nhánh" [allowed]="session.branches('user.read')"
          [value]="branch()" (valueChange)="form.patchValue({branchId: $event.at(0) ?? ''})"/>
      </form>
      <div aria-live="polite">
        @if(result().value; as data) {
          @if(data.items.length) {
            <table aria-label="Danh sách người dùng">
              <thead><tr><th>Tên đăng nhập</th><th>Trạng thái</th><th>Chi nhánh quản lý</th></tr></thead>
              <tbody>
                @for(user of data.items; track user.id) {
                  <tr><td><a [routerLink]="['/admin/users', user.id]">{{user.userName}}</a></td>
                    <td>{{working(user.working)}}</td><td>{{directory.label(user.managementBranchId)}}</td></tr>
                }
              </tbody>
            </table>
            <elms-pager [data]="data" unit="người dùng" (go)="page($event)"/>
          } @else { <p class="empty">Không có người dùng phù hợp.</p> }
        }
        <elms-state [result]="result()" what="người dùng" (retry)="retry()"/>
      </div>
    </section>
  `,
})
export class Users extends Listing<User> {
  protected readonly session = inject(Session);
  protected readonly directory = inject(BranchDirectory);
  protected readonly working = working;
  protected readonly branch = toSignal(
    this.form.controls['branchId'].valueChanges.pipe(map(id => id ? [String(id)] : [])), {initialValue: []});

  constructor() {
    super('/users', 'người dùng', {search: '', working: '', sort: 'userName', pageSize: 20, branchId: ''});
  }
}

@Component({
  imports: [RouterLink, LoadState],
  providers: [BranchDirectory],
  template: `
    <a class="back" routerLink="/admin/users">← Danh sách người dùng</a>
    <div class="tile detail" aria-live="polite">
      <p class="eyebrow">Chi tiết người dùng</p>
      @if(user.result().value; as item) {
        <h1>{{item.userName}}</h1>
        <dl><dt>Trạng thái</dt><dd>{{working(item.working)}}</dd>
        <dt>Chi nhánh quản lý</dt><dd>{{directory.label(item.managementBranchId)}}</dd>
        <dt>Định danh</dt><dd>{{item.id}}</dd></dl>
        @if(session.can('grant.read', item.managementBranchId)) {
          <a [routerLink]="['/admin/users', item.id, 'roles']">Vai trò của người dùng</a>
        }
      }
      <elms-state [result]="user.result()" what="người dùng" (retry)="user.refresh()"/>
    </div>
  `,
})
export class UserDetail {
  private readonly http = inject(HttpClient);
  protected readonly session = inject(Session);
  protected readonly directory = inject(BranchDirectory);
  protected readonly working = working;
  protected readonly user = record('người dùng', id => this.http.get<User>(api + '/users/' + id));
}

@Component({
  imports: [ReactiveFormsModule, RouterLink, BranchPicker, SaverView],
  providers: [BranchDirectory],
  template: `
    <section class="credentials">
      @if(session.can('user.read')) { <a class="back" routerLink="/admin/users">← Danh sách người dùng</a> }
      <div class="tile detail">
        <p class="eyebrow">Quản trị</p>
        <h1>Tạo người dùng</h1>
        <p class="lead">Tài khoản mới đăng nhập được ngay nhưng chưa có quyền nào.</p>
        <elms-saver [saver]="saver" (reload)="restart()"/>
        @if(created(); as user) {
          <p class="links">
            @if(session.can('user.read', user.managementBranchId)) {
              <a [routerLink]="['/admin/users', user.id]">Mở chi tiết</a>
            }
            @if(session.can('grant.read', user.managementBranchId)) {
              <a [routerLink]="['/admin/users', user.id, 'roles']">Cấp vai trò</a>
            }
          </p>
        }
        @if(session.can('user.create')) {
          <form [formGroup]="form" (ngSubmit)="submit()" novalidate>
            <label>Tên đăng nhập
              <input formControlName="userName" autocomplete="off" autocapitalize="none" spellcheck="false" required
                [readOnly]="saver.busy()">
            </label>
            @if(global()) {
              <label class="check"><input type="checkbox" formControlName="unassigned">Chưa xác định chi nhánh</label>
            }
            @if(!unassigned()) {
              <elms-branch-picker legend="Chi nhánh quản lý" [allowed]="session.branches('user.create')"
                [disabled]="saver.busy()" [(value)]="branch"/>
            }
            <label>Mật khẩu ban đầu
              <input type="password" autocomplete="new-password" formControlName="initialPassword" required
                [readOnly]="saver.busy()" aria-describedby="policy">
            </label>
            <p id="policy" class="hint">{{policy}}</p>
            <label>Xác nhận mật khẩu
              <input type="password" autocomplete="new-password" formControlName="confirmPassword" required
                [readOnly]="saver.busy()">
            </label>
            <button class="primary submit" [disabled]="saver.busy() || saver.locked()">
              {{saver.busy() ? 'Đang lưu…' : 'Tạo người dùng'}}
            </button>
          </form>
        } @else { <p class="hint">Bạn không có quyền tạo người dùng.</p> }
      </div>
    </section>
  `,
})
export class UserCreate {
  private readonly http = inject(HttpClient);
  protected readonly session = inject(Session);
  protected readonly policy = policy;
  readonly saver = new Saver();
  protected readonly created = signal<User | null>(null);
  protected readonly branch = signal<string[]>([]);
  protected readonly form = inject(FormBuilder).nonNullable.group({
    userName: '', unassigned: false, initialPassword: '', confirmPassword: '',
  });
  protected readonly global = computed(() => this.session.branches('user.create') === null);
  private readonly checked = toSignal(this.form.controls.unassigned.valueChanges, {initialValue: false});
  protected readonly unassigned = computed(() => this.global() && this.checked());

  constructor() { inject(DestroyRef).onDestroy(() => this.form.reset()); }

  protected restart() {
    this.form.reset();
    this.branch.set([]);
    this.saver.reset();
  }

  submit() {
    if (this.saver.busy() || this.saver.locked()) return;
    const {initialPassword, confirmPassword} = this.form.getRawValue();
    const userName = this.form.getRawValue().userName.trim();
    const managementBranchId = this.unassigned() ? null : this.branch()[0];
    if (!/^[A-Za-z0-9\-._@+]{1,128}$/.test(userName)) return this.saver.fail('user_name_invalid');
    if (managementBranchId === undefined) return this.saver.fail('management_branch_required');
    if (!initialPassword || !confirmPassword) return this.saver.fail('password_required');
    if (initialPassword.length > 1024 || confirmPassword.length > 1024) return this.saver.fail('password_too_long');
    if (initialPassword !== confirmPassword) return this.saver.fail('password_mismatch');

    this.created.set(null);
    const body = {userName, managementBranchId, initialPassword, confirmPassword};
    this.saver.send(this.http.post<User>(api + '/users', body, {timeout: 20000}), user => {
      this.restart();
      this.created.set(user);
      this.saver.notice.set(`Đã tạo người dùng ${user.userName}.`);
    }, () => {
      this.restart();
      this.saver.error.set(lostAccess);
    });
    // Không giữ mật khẩu trên màn hình sau khi gửi, kể cả khi lệnh bị từ chối.
    this.form.patchValue({initialPassword: '', confirmPassword: ''});
  }
}
