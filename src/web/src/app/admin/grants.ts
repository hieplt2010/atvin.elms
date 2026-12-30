import { Component, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { RouterLink } from '@angular/router';
import { catchError, forkJoin, map, of, tap } from 'rxjs';
import { api, Session } from '../session';
import { LoadState } from '../data';
import { Change, noEffect, Permission, Preview, preview } from './preview';
import { BranchDirectory, BranchPicker, editable, messages, SaverView, User } from './shared';

interface Grant {
  roleId: string; roleCode: string; roleDisplayName: string;
  scope: string; branchIds: string[] | null; permissionKeys: string[];
}
interface Assignable {
  roleId: string; code: string; displayName: string;
  permissionKeys: string[]; scopes: string[]; branchIds: string[] | null;
}
interface UserRolesView {
  userId: string; version: string; grants: Grant[]; hiddenGrants: boolean;
  editable: boolean; editBlockedBy: string | null; assignableRoles: Assignable[];
}
interface Row { roleId: string; scope: string; branchIds: string[] }

const scopeNames: Partial<Record<string, string>> = {
  Global: 'Toàn hệ thống', Branch: 'Theo chi nhánh', Assigned: 'Theo phân công', Customer: 'Theo khách hàng',
  None: 'Thiếu phạm vi, không có hiệu lực',
};

@Component({
  imports: [RouterLink, LoadState, BranchPicker, SaverView],
  providers: [BranchDirectory],
  template: `
    @if(session.can('user.read')) {
      <a class="back" [routerLink]="['/admin/users', page.id()]">← Chi tiết người dùng</a>
    }
    <div class="tile detail">
      <p class="eyebrow">Vai trò của người dùng</p>
      <elms-saver [saver]="saver" (reload)="page.reload()"/>
      @if(page.result().value; as data) {
        <h1>{{data.userName ?? data.userId}}</h1>
        @if(data.hiddenGrants) { <p class="warn">Người này có quyền ngoài phạm vi bạn quản lý.</p> }
        @if(!data.editable) { <p class="warn">{{messages[data.editBlockedBy ?? ''] ?? messages['forbidden']}}</p> }

        @for(row of rows(); track row.roleId) {
          <fieldset class="grant" [disabled]="saver.busy()">
            <legend>{{role(row.roleId)?.displayName}} <span class="tag">{{role(row.roleId)?.code}}</span></legend>
            <p class="hint">Quyền: {{names(role(row.roleId)?.permissionKeys ?? [])}}</p>
            @if(data.editable) {
              <label>Phạm vi
                <select #scope (change)="edit(row, {scope: scope.value})">
                  <option value="" [selected]="!row.scope">— Chọn phạm vi —</option>
                  @for(name of role(row.roleId)?.scopes; track name) {
                    <option [value]="name" [selected]="row.scope === name">{{scopeNames[name] ?? name}}</option>
                  }
                </select>
              </label>
              @if(row.scope === 'Branch') {
                <elms-branch-picker legend="Chi nhánh được cấp" [multiple]="true" [allowed]="role(row.roleId)?.branchIds ?? null"
                  [disabled]="saver.busy()" [value]="row.branchIds" (valueChange)="edit(row, {branchIds: $event})"/>
              }
              @if(pending(row.scope)) { <p class="hint">{{noEffect.source}}.</p> }
              <button type="button" (click)="remove(row)">Gỡ vai trò {{role(row.roleId)?.displayName}}</button>
            } @else {
              <p>Phạm vi: {{scopeNames[row.scope || 'None']}}@if(pending(row.scope)) {. {{noEffect.source}}}</p>
              @if(row.scope === 'Branch') {
                <ul>@for(id of row.branchIds; track id) {<li>{{directory.label(id)}}</li>} @empty {<li>Chưa có chi nhánh</li>}</ul>
              }
            }
          </fieldset>
        } @empty { <p class="empty">Chưa có vai trò nào.</p> }

        @if(data.editable) {
          <div class="find">
            <label>Thêm vai trò
              <select #added>
                <option value="">— Chọn vai trò —</option>
                @for(item of available(); track item.roleId) {
                  <option [value]="item.roleId">{{item.displayName}} ({{item.code}})</option>
                }
              </select>
            </label>
            <button type="button" [disabled]="saver.busy()" (click)="add(added.value); added.value = ''">Thêm</button>
          </div>
          <div aria-live="polite">
            @if(plan(); as plan) {
              <section class="preview" aria-label="Xem trước thay đổi">
                <h2 class="sub">Xem trước thay đổi</h2>
                @if(!plan.added.length && !plan.removed.length) { <p>Không thêm hoặc bỏ quyền có hiệu lực nào.</p> }
                @for(group of [{title: 'Thêm', items: plan.added}, {title: 'Bỏ', items: plan.removed}]; track group.title) {
                  @if(group.items.length) {
                    <h3>{{group.title}}</h3>
                    <ul [attr.aria-label]="group.title">
                      @for(item of group.items; track item.key + item.branchId) {<li>{{names([item.key])}} · {{place(item)}}</li>}
                    </ul>
                  }
                }
                @if(plan.idle.length) {
                  <h3>Lưu ý</h3>
                  <ul aria-label="Lưu ý">@for(item of plan.idle; track $index) {<li>{{names([item.key])}} · {{item.reason}}</li>}</ul>
                }
              </section>
            }
          </div>
          <div class="actions">
            <button type="button" [disabled]="saver.busy() || saver.locked()" (click)="check()">Xem trước</button>
            @if(plan()) {
              <button type="button" class="primary" [disabled]="saver.busy() || saver.locked()" (click)="save()">
                {{saver.busy() ? 'Đang lưu…' : 'Lưu vai trò'}}
              </button>
            } @else { <span class="hint">Xem trước để lưu.</span> }
          </div>
        }
      }
      <elms-state [result]="page.result()" what="vai trò của người dùng" (retry)="page.refresh()"/>
    </div>
  `,
})
export class UserRoles {
  private readonly http = inject(HttpClient);
  protected readonly session = inject(Session);
  protected readonly directory = inject(BranchDirectory);
  protected readonly messages = messages;
  protected readonly scopeNames = scopeNames;
  protected readonly noEffect = noEffect;
  protected readonly rows = signal<Row[]>([]);
  protected readonly plan = signal<Preview | null>(null);
  protected readonly page = editable('vai trò của người dùng', id => forkJoin({
    view: this.http.get<UserRolesView>(`${api}/users/${id}/roles`),
    catalog: this.http.get<{items: Permission[]}>(api + '/permissions'),
    // Tên chỉ để nhận diện, không có quyền xem thì hiển thị định danh.
    user: this.session.can('user.read')
      ? this.http.get<User>(api + '/users/' + id).pipe(catchError(() => of(null))) : of(null),
  }).pipe(
    map(({view, catalog, user}) => ({...view, catalog: catalog.items, userName: user?.userName})),
    tap(({grants}) => {
      this.plan.set(null);
      this.rows.set(grants.map(({roleId, scope, branchIds}) =>
        ({roleId, scope: scope === 'None' ? '' : scope, branchIds: branchIds ?? []})));
    }),
  ));
  readonly saver = this.page.saver;

  private readonly roles = computed(() => {
    const value = this.page.result().value;
    const held = (value?.grants ?? []).map((x): Assignable => ({
      roleId: x.roleId, code: x.roleCode, displayName: x.roleDisplayName,
      permissionKeys: x.permissionKeys, scopes: [], branchIds: [],
    }));
    return new Map([...held, ...value?.assignableRoles ?? []].map(x => [x.roleId, x]));
  });
  protected readonly available = computed(() => (this.page.result().value?.assignableRoles ?? [])
    .filter(role => !this.rows().some(row => row.roleId === role.roleId)));

  protected role(id: string) { return this.roles().get(id); }
  protected pending(scope: string) { return scope === 'Assigned' || scope === 'Customer'; }
  protected names(keys: string[]) {
    const catalog = this.page.result().value?.catalog;
    return keys.map(key => catalog?.find(x => x.key === key)?.name ?? key).join(', ') || 'chưa có quyền nào';
  }
  protected place({branchId, remaining}: Change) {
    if (branchId) return this.directory.label(branchId);
    const kept = remaining.map(id => this.directory.label(id)).join(', ');
    return 'Toàn hệ thống' + (kept && ` (còn lại: ${kept})`);
  }

  // Mọi thay đổi đều phải xem trước lại.
  private change(rows: Row[]) {
    this.rows.set(rows);
    this.plan.set(null);
    this.saver.notice.set('');
  }
  protected edit(row: Row, patch: Partial<Row>) {
    this.change(this.rows().map(x => x.roleId === row.roleId ? {...x, ...patch} : x));
  }
  protected remove(row: Row) { this.change(this.rows().filter(x => x.roleId !== row.roleId)); }
  protected add(roleId: string) {
    if (roleId) this.change([...this.rows(), {roleId, scope: '', branchIds: []}]);
  }

  private payload() {
    return this.rows().map(({roleId, scope, branchIds}) =>
      scope === 'Branch' ? {roleId, scope, branchIds} : {roleId, scope});
  }

  check() {
    const view = this.page.result().value;
    if (!view) return;
    const grants = this.payload();
    // Dòng Branch rỗng chỉ được giữ khi máy chủ đang lưu đúng như vậy.
    const stored = (roleId: string) => view.grants.some(x =>
      x.roleId === roleId && x.scope === 'Branch' && !x.branchIds?.length);
    if (grants.some(x => !x.scope)) return this.saver.fail('scope_required');
    if (grants.some(x => x.branchIds?.length === 0 && !stored(x.roleId))) return this.saver.fail('branch_required');
    if (grants.length > 20 || grants.reduce((sum, x) => sum + (x.branchIds?.length ?? 0), 0) > 300) {
      return this.saver.fail('too_many_items');
    }
    this.saver.reset();
    const after = grants.map(x => ({...x, permissionKeys: this.role(x.roleId)?.permissionKeys ?? []}));
    this.plan.set(preview(view.grants, after, view.catalog));
  }

  save() {
    const version = this.page.result().value?.version;
    if (!version || !this.plan()) return;
    this.page.save(this.http.put<void>(`${api}/users/${this.page.id()}/roles`,
      {version, grants: this.payload()}, {timeout: 20000}), 'Đã lưu vai trò của người dùng.');
  }
}
