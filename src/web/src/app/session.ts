import { inject, Injectable, signal } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { Router } from '@angular/router';
import { catchError, filter, Subject, tap, throwError } from 'rxjs';

export const api = '/api/v1';
interface Ticket { accessToken: string; expiresAtUtc: string }
export interface Access { permission: string; scope: string; branchIds: string[] }
export interface Profile {
  id: string; userName: string; roles: string[]; permissions: string[];
  scope: string; branchIds: string[]; access: Access[];
}

@Injectable({ providedIn: 'root' })
export class Session {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly current = signal<string | null>(null);
  private expiry?: number;
  readonly token = this.current.asReadonly();
  readonly expired = signal(false);
  readonly notice = signal('');
  readonly profile = signal<Profile | null>(null);
  // Yêu cầu Workspace đọc lại quyền ngoài lúc chuyển trang.
  readonly recheck = new Subject<void>();

  login(userName: string, password: string) {
    return this.http.post<Ticket>(api + '/auth/login', { userName: userName.trim(), password })
      .pipe(tap(ticket => {
        const ttl = Date.parse(ticket.expiresAtUtc) - Date.now();
        if (!ticket.accessToken || !(ttl > 0)) throw new Error('Phiên không hợp lệ');
        this.expired.set(false);
        this.notice.set('');
        this.current.set(ticket.accessToken);
        this.expiry = window.setTimeout(() => this.end(true), ttl);
        void this.router.navigateByUrl('/branches', {replaceUrl: true});
      }));
  }

  loadProfile() { return this.http.get<Profile>(api + '/users/me'); }

  // Ba hàm sau chỉ dùng để ẩn hoặc hiện. Máy chủ luôn kiểm tra lại quyền.
  access(permission: string) { return this.profile()?.access.find(x => x.permission === permission); }

  // null là mọi chi nhánh.
  branches(permission: string): string[] | null {
    const access = this.access(permission);
    return access?.scope === 'Global' ? null : access?.branchIds ?? [];
  }

  // Bỏ trống branchId để hỏi quyền hành động. Đích có chi nhánh null cần quyền toàn hệ thống.
  can(permission: string, branchId?: string | null) {
    if (branchId === undefined) return !!this.access(permission);
    const branches = this.branches(permission);
    return !branches || (branchId !== null && branches.includes(branchId));
  }

  logout() {
    return this.http.post<void>(api + '/auth/logout', {}).pipe(tap(() => this.end(false)));
  }

  end(expired: boolean, notice = '') {
    window.clearTimeout(this.expiry);
    this.current.set(null);
    this.profile.set(null);
    this.expired.set(expired);
    this.notice.set(notice);
    void this.router.navigateByUrl('/login', {replaceUrl: true});
  }
}

export const sessionInterceptor: HttpInterceptorFn = (req, next) => {
  const session = inject(Session);
  const token = session.token();
  if (!token || !req.url.startsWith(api + '/') || req.url === api + '/auth/login') return next(req);
  return next(req.clone({ setHeaders: { Authorization: 'Bearer ' + token } })).pipe(
    filter(() => token === session.token()),
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401 && token === session.token()) session.end(true);
      return throwError(() => error);
    })
  );
};
