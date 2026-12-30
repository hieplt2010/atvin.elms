import { Component, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { catchError, forkJoin, of, tap } from 'rxjs';
import { api, Session } from '../session';
import { Branch, LoadState } from '../data';
import { editable, SaverView, validName } from './shared';

// Người chỉ có quyền sửa làm việc với định danh, không thấy tên hoặc mã đang lưu.
@Component({
  imports: [ReactiveFormsModule, RouterLink, LoadState, SaverView],
  template: `
    <section class="credentials">
      <a class="back" routerLink="/branches">← Danh sách chi nhánh</a>
      <div class="tile detail">
        <p class="eyebrow">Chi nhánh</p>
        <h1>Sửa tên chi nhánh</h1>
        <elms-saver [saver]="saver" (reload)="page.reload()"/>
        @if(page.result().value; as data) {
          <dl>
            @if(data.branch) { <dt>Tên hiện tại</dt><dd>{{data.branch.name}}</dd><dt>Mã chi nhánh</dt><dd>{{data.branch.code}}</dd> }
            <dt>Định danh</dt><dd>{{page.id()}}</dd>
          </dl>
          <form [formGroup]="form" (ngSubmit)="save()" novalidate>
            <label>Tên mới<input formControlName="name" required [readOnly]="saver.busy()"></label>
            <button class="primary submit" [disabled]="saver.busy() || saver.locked()">{{saver.busy() ? 'Đang lưu…' : 'Lưu tên'}}</button>
          </form>
        }
        <elms-state [result]="page.result()" what="chi nhánh cần sửa" (retry)="page.refresh()"/>
      </div>
    </section>
  `,
})
export class BranchRename {
  private readonly http = inject(HttpClient);
  private readonly session = inject(Session);
  protected readonly form = inject(FormBuilder).nonNullable.group({name: ''});
  protected readonly page = editable('chi nhánh cần sửa', id => forkJoin({
    edit: this.http.get<{version: string}>(`${api}/branches/${id}/edit-version`),
    branch: this.session.can('branch.read', id)
      ? this.http.get<Branch>(api + '/branches/' + id).pipe(catchError(() => of(null))) : of(null),
  }).pipe(tap(() => this.form.reset())));
  readonly saver = this.page.saver;

  save() {
    const version = this.page.result().value?.edit.version;
    const name = this.form.getRawValue().name.trim();
    if (!version) return;
    if (!validName(name)) return this.saver.fail('name_invalid');
    this.page.save(this.http.post<void>(`${api}/branches/${this.page.id()}/rename`, {name, version}, {timeout: 20000}),
      'Đã lưu tên chi nhánh.');
  }
}
