import { inject, Injectable, signal } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { Router } from '@angular/router';
import { catchError, filter, tap, throwError } from 'rxjs';

export const api = '/api/v1';
interface Ticket { accessToken: string; expiresAtUtc: string }
interface Profile {
  id: string; userName: string; roles: string[]; permissions: string[];
  scope: string; branchIds: string[];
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

  profile() { return this.http.get<Profile>(api + '/users/me'); }

  logout() {
    return this.http.post<void>(api + '/auth/logout', {}).pipe(tap(() => this.end(false)));
  }

  end(expired: boolean, notice = '') {
    window.clearTimeout(this.expiry);
    this.current.set(null);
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
