import { Component, DestroyRef, inject, signal } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { api, Session } from './session';

export const policy = 'Dùng từ 6 đến 1.024 ký tự, có chữ hoa A–Z, chữ thường a–z, số 0–9 và ký tự đặc biệt.';
const mismatch = 'Xác nhận không khớp với mật khẩu mới.';
const unchanged = 'Mật khẩu mới phải khác mật khẩu hiện tại.';
const required = 'Vui lòng nhập đủ ba trường.';
export const tooLong = 'Mỗi trường tối đa 1.024 ký tự.';
const messages = new Map([
  ['password_policy', policy], ['password_mismatch', mismatch], ['password_unchanged', unchanged],
  ['password_invalid', 'Mật khẩu hiện tại không đúng.'], ['password_required', required],
  ['password_too_long', tooLong],
]);

@Component({
  imports: [ReactiveFormsModule, RouterLink],
  template: `
    <section class="credentials">
      <a class="back" routerLink="/branches">← Quay lại</a>
      <form class="tile detail" [formGroup]="form" (ngSubmit)="submit()" novalidate>
        <p class="eyebrow">Tài khoản của tôi</p>
        <h1>Đổi mật khẩu</h1>
        <p class="lead">Sau khi đổi, bạn cần đăng nhập lại trên mọi thiết bị.</p>
        <label>Mật khẩu hiện tại
          <input type="password" autocomplete="current-password" formControlName="currentPassword"
            required [readOnly]="busy()">
        </label>
        <label>Mật khẩu mới
          <input type="password" autocomplete="new-password" formControlName="newPassword"
            required [readOnly]="busy()" aria-describedby="policy">
        </label>
        <p id="policy">{{policyHint}}</p>
        <label>Xác nhận mật khẩu mới
          <input type="password" autocomplete="new-password" formControlName="confirmPassword"
            required [readOnly]="busy()">
        </label>
        @if(error()) {<p role="alert">{{error()}}</p>}
        <button type="submit" class="primary submit" [disabled]="busy()">
          {{busy() ? 'Đang lưu…' : 'Lưu mật khẩu'}}
        </button>
      </form>
    </section>
  `,
  styles: ['#policy{font-size:.88rem;line-height:1.45;color:#52635d;margin:-.8rem 0 1.2rem}'],
})
export class ChangePassword {
  private readonly http = inject(HttpClient);
  private readonly session = inject(Session);
  private readonly destroy = inject(DestroyRef);
  readonly busy = signal(false);
  protected readonly error = signal('');
  protected readonly policyHint = policy;
  protected readonly form = inject(FormBuilder).nonNullable.group({
    currentPassword: ['', Validators.required],
    newPassword: ['', Validators.required],
    confirmPassword: ['', Validators.required],
  });

  constructor() {
    this.destroy.onDestroy(() => this.form.reset());
  }

  submit() {
    if (this.busy()) return;
    const fields = this.form.getRawValue();
    if (this.form.invalid) return this.error.set(required);
    if (Object.values(fields).some(value => value.length > 1024)) return this.error.set(tooLong);
    if (fields.newPassword !== fields.confirmPassword) return this.error.set(mismatch);
    if (fields.newPassword === fields.currentPassword) return this.error.set(unchanged);

    this.error.set('');
    this.busy.set(true);
    this.http.post<void>(api + '/auth/change-password', fields, {timeout: 20000})
      .pipe(takeUntilDestroyed(this.destroy)).subscribe({
        next: () => {
          this.form.reset();
          this.session.end(false, 'Đã đổi mật khẩu. Vui lòng đăng nhập lại.');
        },
        error: ({status, error}: HttpErrorResponse) => {
          if (status === 401) return; // Bộ chặn đã xóa phiên.
          if (status === 409) {
            this.form.reset();
            this.session.end(false, 'Mật khẩu chưa được đổi vì tài khoản vừa có thay đổi khác. Vui lòng đăng nhập lại.');
            return;
          }
          if (status === 0 || status >= 500 || status === 408) {
            this.form.reset();
            this.session.end(false, 'Chưa xác nhận được kết quả đổi mật khẩu. Hãy đăng nhập lại để kiểm tra.');
            return;
          }
          this.busy.set(false);
          this.error.set(status === 429 ? 'Quá nhiều lần thử. Vui lòng đợi 5 phút rồi thử lại.'
            : messages.get(error?.code) ?? 'Không thể đổi mật khẩu. Vui lòng kiểm tra lại thông tin.');
        },
      });
  }
}
