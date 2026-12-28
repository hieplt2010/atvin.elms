import {Component, inject, signal} from '@angular/core';
import {FormBuilder, ReactiveFormsModule, Validators} from '@angular/forms';
import {takeUntilDestroyed} from '@angular/core/rxjs-interop';
import {DestroyRef} from '@angular/core';
import {Session} from './session';

@Component({
  imports: [ReactiveFormsModule],
  templateUrl: './login.html',
})
export class Login {
  protected readonly session = inject(Session);
  private readonly destroy = inject(DestroyRef);
  protected readonly form = inject(FormBuilder).nonNullable.group({
    userName: ['', [Validators.required, Validators.pattern(/\S/)]],
    password: ['', [Validators.required, Validators.pattern(/\S/)]],
  });
  protected readonly busy = signal(false);
  protected readonly visible = signal(false);
  protected readonly problem = signal('');

  submit() {
    if (this.busy()) return;
    this.session.expired.set(false);
    this.session.notice.set('');
    this.problem.set('');
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const {userName, password} = this.form.getRawValue();
    this.busy.set(true);
    this.session.login(userName, password).pipe(takeUntilDestroyed(this.destroy)).subscribe({
      next: () => this.form.reset(),
      error: ({status}) => {
        this.visible.set(false);
        this.busy.set(false);
        this.problem.set(status === 429 ? 'Bạn đã thử nhiều lần. Vui lòng thử lại sau một phút.'
          : [400, 401, 403].includes(status) ? 'Không thể đăng nhập. Vui lòng kiểm tra lại thông tin.'
          : 'Chưa kết nối được máy chủ. Vui lòng thử lại.');
      },
    });
  }
}
