import { inject } from '@angular/core';
import { Router, Routes } from '@angular/router';
import { Session } from './session';
import { Login } from './login';
import { Workspace, Branches, Detail } from './branches';
import { ChangePassword } from './change-password';

export const routes: Routes = [
  {
    path: 'login', component: Login,
    canActivate: [() => !inject(Session).token() || inject(Router).parseUrl('/branches')],
    title: 'Đăng nhập · ELMS'
  },
  {
    path: 'branches', component: Workspace,
    canActivate: [() => !!inject(Session).token() || inject(Router).parseUrl('/login')],
    children: [
      {path: '', component: Branches, title: 'Chi nhánh · ELMS'},
      {path: ':id', component: Detail, title: 'Chi tiết chi nhánh · ELMS'}
    ]
  },
  {
    path: 'account', component: Workspace,
    canActivate: [() => !!inject(Session).token() || inject(Router).parseUrl('/login')],
    children: [
      {
        path: 'change-password', component: ChangePassword, title: 'Đổi mật khẩu · ELMS',
        canDeactivate: [(page: ChangePassword) => !page.busy() || !inject(Session).token()],
      },
      {path: '', redirectTo: 'change-password', pathMatch: 'full'}
    ]
  },
  {path: '**', redirectTo: 'branches'}
];
