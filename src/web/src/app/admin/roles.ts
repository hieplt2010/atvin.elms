import { Component, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { catchError, forkJoin, map, of, tap } from 'rxjs';
import { api, Session } from '../session';
import { Listing, LoadState, Pager } from '../data';
import { diffKeys, Permission } from './preview';
import { editable, lostAccess, messages, Role, Saver, SaverView, validName } from './shared';

interface RolePermissionsView {
  roleId: string; permissionKeys: string[]; version: string;
  delegableKeys: string[]; editable: boolean; editBlockedBy: string | null;
}
const actionNames: Partial<Record<string, string>> = {read: 'Xem', create: 'Tạo', update: 'Sửa'};

@Component({
  imports: [ReactiveFormsModule, RouterLink, Pager, LoadState, SaverView],
  template: `
    <p class="eyebrow">Quản trị</p>
    <h1>Vai trò</h1>
    <section class="tile">
      <form [formGroup]="form" (ngSubmit)="search()" class="filters">
        <label>Tìm kiếm<input type="search" formControlName="search" placeholder="Tên hoặc mã vai trò"></label>
        <label>Mã chính xác<input formControlName="code" placeholder="Nhập mã"></label>
        <label>Sắp xếp
          <select formControlName="sort">
            <option value="code">Mã tăng dần</option><option value="-code">Mã giảm dần</option>
            <option value="displayName">Tên A – Z</option><option value="-displayName">Tên Z – A</option>
          </select>
        </label>
        <label>Số dòng
          <select formControlName="pageSize">
            @for(size of [10, 20, 50, 100]; track size) {<option [ngValue]="size">{{size}}</option>}
          </select>
        </label>
        <button class="primary">Tìm</button>
        <button type="button" (click)="clear()">Đặt lại</button>
      </form>
      <div aria-live="polite">
        @if(result().value; as data) {
          @if(data.items.length) {
            <table aria-label="Danh sách vai trò">
              <thead><tr><th>Mã</th><th>Tên hiển thị</th></tr></thead>
              <tbody>
                @for(role of data.items; track role.id) {
                  <tr><td><span class="tag">{{role.code}}</span></td><td>
                    @if(session.can('permission.read')) {
                      <a [routerLink]="['/admin/roles', role.id, 'permissions']">{{role.displayName}} <span aria-hidden="true">→</span></a>
                    } @else { {{role.displayName}} }
                  </td></tr>
                }
              </tbody>
            </table>
            <elms-pager [data]="data" unit="vai trò" (go)="page($event)"/>
          } @else { <p class="empty">Không có vai trò phù hợp.</p> }
        }
        <elms-state [result]="result()" what="vai trò" (retry)="retry()"/>
      </div>
    </section>
    <section [class.tile]="session.can('role.create')" [class.body]="session.can('role.create')">
      @if(session.can('role.create')) { <h2 class="sub">Tạo vai trò</h2> }
      <elms-saver [saver]="saver" (reload)="restart()"/>
      @if(created() && session.can('permission.read')) {
        <p class="links"><a [routerLink]="['/admin/roles', created(), 'permissions']">Mở ma trận quyền của vai trò vừa tạo</a></p>
      }
      @if(session.can('role.create')) {
        <form [formGroup]="draft" (ngSubmit)="create()" class="stack" novalidate>
          <label>Mã vai trò
            <input formControlName="code" autocapitalize="none" spellcheck="false" required [readOnly]="saver.busy()"
              aria-describedby="code-rule">
          </label>
          <p id="code-rule" class="hint">Không đổi được sau khi tạo. Gồm chữ không dấu, số, dấu chấm, gạch dưới hoặc gạch nối.</p>
          <label>Tên hiển thị<input formControlName="displayName" required [readOnly]="saver.busy()"></label>
          <button class="primary" [disabled]="saver.busy() || saver.locked()">{{saver.busy() ? 'Đang lưu…' : 'Tạo vai trò'}}</button>
        </form>
      }
    </section>
  `,
})
export class Roles extends Listing<Role> {
  protected readonly session = inject(Session);
  readonly saver = new Saver();
  protected readonly created = signal('');
  protected readonly draft = inject(FormBuilder).nonNullable.group({code: '', displayName: ''});

  constructor() { super('/roles', 'vai trò', {search: '', code: '', sort: 'code', pageSize: 20}); }

  protected restart() {
    this.saver.reset();
    this.draft.reset();
    this.retry();
  }

  create() {
    const code = this.draft.getRawValue().code.trim();
    const displayName = this.draft.getRawValue().displayName.trim();
    if (!/^[A-Za-z0-9._-]{1,64}$/.test(code)) return this.saver.fail('role_code_invalid');
    if (!validName(displayName)) return this.saver.fail('display_name_invalid');
    this.created.set('');
    this.saver.send(this.http.post<Role>(api + '/roles', {code, displayName}, {timeout: 20000}), role => {
      this.restart();
      this.created.set(role.id);
      this.saver.notice.set(`Đã tạo vai trò ${role.code}. Vai trò chưa có quyền nào.`);
    }, () => {
      this.restart();
      this.saver.error.set(lostAccess);
    });
  }
}

@Component({
  imports: [ReactiveFormsModule, RouterLink, LoadState, SaverView],
  template: `
    @if(session.can('role.read')) { <a class="back" routerLink="/admin/roles">← Danh sách vai trò</a> }
    <div class="tile detail">
      <p class="eyebrow">Ma trận quyền</p>
      <elms-saver [saver]="saver" (reload)="page.reload()"/>
      @if(page.result().value; as data) {
        <h1>{{data.role?.displayName ?? data.roleId}}</h1>
        @if(data.role) { <p><span class="tag">{{data.role.code}}</span></p> }

        @if(session.can('role.update')) {
          <form [formGroup]="form" class="find" (ngSubmit)="rename()" novalidate>
            <label>Tên hiển thị mới<input formControlName="displayName" [readOnly]="saver.busy()" required></label>
            <button [disabled]="saver.busy() || saver.locked() || changed()">Lưu tên</button>
          </form>
          @if(changed()) { <p class="hint">Lưu ma trận hoặc bỏ thay đổi trước khi đổi tên.</p> }
        }

        @if(!data.editable) { <p class="warn">{{messages[data.editBlockedBy ?? ''] ?? messages['forbidden']}}</p> }
        <table class="matrix" aria-label="Ma trận quyền">
          <thead><tr><th scope="col">Nhóm</th>
            @for(action of actions(); track action) {<th scope="col">{{actionNames[action] ?? action}}</th>}</tr></thead>
          <tbody>
            @for(module of modules(); track module.name) {
              <tr><th scope="row">{{module.name}}</th>
                @for(cell of module.cells; track $index) {
                  <td>@if(cell) {
                    <input type="checkbox" [attr.aria-label]="cell.name" [checked]="keys().includes(cell.key)"
                      [disabled]="!data.editable || saver.busy() || !data.delegableKeys.includes(cell.key)" (change)="toggle(cell.key)">
                    @if(cell.scopeKind === 'Global') {<span aria-hidden="true">*</span>}
                  }</td>
                }
              </tr>
            }
          </tbody>
        </table>
        <p class="hint">* Quyền chỉ có hiệu lực khi vai trò được cấp ở phạm vi toàn hệ thống.</p>
        @if(data.editable) {
          <div aria-live="polite">
            @if(diff().added.length) { <p><strong>Thêm:</strong> {{names(diff().added)}}</p> }
            @if(diff().removed.length) { <p><strong>Bỏ:</strong> {{names(diff().removed)}}</p> }
            @if(!changed()) { <p class="hint">Chưa có thay đổi.</p> }
          </div>
          <div class="actions">
            <button type="button" class="primary" [disabled]="!changed() || saver.busy() || saver.locked()" (click)="save()">
              {{saver.busy() ? 'Đang lưu…' : 'Lưu ma trận'}}</button>
            <button type="button" [disabled]="!changed() || saver.busy()" (click)="keys.set(data.permissionKeys)">Bỏ thay đổi</button>
          </div>
        }
      }
      <elms-state [result]="page.result()" what="ma trận quyền" (retry)="page.refresh()"/>
    </div>
  `,
})
export class RolePermissions {
  private readonly http = inject(HttpClient);
  protected readonly session = inject(Session);
  protected readonly messages = messages;
  protected readonly actionNames = actionNames;
  protected readonly keys = signal<string[]>([]);
  protected readonly form = inject(FormBuilder).nonNullable.group({displayName: ''});
  protected readonly page = editable('vai trò', id => forkJoin({
    view: this.http.get<RolePermissionsView>(`${api}/roles/${id}/permissions`),
    catalog: this.http.get<{items: Permission[]}>(api + '/permissions'),
    role: this.session.can('role.read')
      ? this.http.get<Role>(api + '/roles/' + id).pipe(catchError(() => of(null))) : of(null),
  }).pipe(
    map(({view, catalog, role}) => ({...view, catalog: catalog.items, role})),
    tap(({permissionKeys}) => {
      this.keys.set(permissionKeys);
      this.form.reset();
    }),
  ));
  readonly saver = this.page.saver;

  private readonly catalog = computed(() => this.page.result().value?.catalog ?? []);
  protected readonly actions = computed(() => [...new Set(this.catalog().map(x => x.action))]
    .sort((a, b) => Object.keys(actionNames).indexOf(a) - Object.keys(actionNames).indexOf(b)));
  protected readonly modules = computed(() => [...new Set(this.catalog().map(x => x.module))].map(module => {
    const items = this.catalog().filter(x => x.module === module);
    return {name: items[0].moduleName, cells: this.actions().map(action => items.find(x => x.action === action))};
  }));
  protected readonly diff = computed(() => diffKeys(this.page.result().value?.permissionKeys ?? [], this.keys()));
  protected readonly changed = computed(() => this.diff().added.length + this.diff().removed.length > 0);

  protected names(keys: string[]) {
    return keys.map(key => this.catalog().find(x => x.key === key)?.name ?? key).join(', ');
  }

  protected toggle(key: string) {
    this.saver.notice.set('');
    this.keys.update(keys => keys.includes(key) ? keys.filter(x => x !== key) : [...keys, key]);
  }

  save() {
    this.put('/permissions', {permissionKeys: this.keys()}, 'Đã lưu ma trận quyền.');
  }

  rename() {
    const displayName = this.form.getRawValue().displayName.trim();
    if (!validName(displayName)) return this.saver.fail('display_name_invalid');
    this.put('', {displayName}, 'Đã lưu tên vai trò.');
  }

  // Tên hiển thị và ma trận dùng chung một version.
  private put(path: string, fields: object, message: string) {
    const version = this.page.result().value?.version;
    if (!version) return;
    this.page.save(this.http.put<void>(`${api}/roles/${this.page.id()}${path}`, {...fields, version}, {timeout: 20000}), message);
  }
}
