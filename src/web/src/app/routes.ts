import { inject } from '@angular/core';
import { Router, Routes } from '@angular/router';
import { Session } from './session';
import { Login } from './login';
import { Workspace, Branches, Detail } from './branches';
import { ChangePassword } from './change-password';
import { UserCreate, UserDetail, Users } from './admin/users';
import { UserRoles } from './admin/grants';
import { RolePermissions, Roles } from './admin/roles';
import { BranchRename } from './admin/rename';
import { Saver } from './admin/shared';

// Không rời màn hình khi lệnh lưu chưa có kết quả. Xét phiên trước vì khi phiên kết thúc màn hình đã bị hủy.
const settled = (page: {saver: Saver}) => !inject(Session).token() || !page.saver.busy();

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
      {path: ':id', component: Detail, title: 'Chi tiết chi nhánh · ELMS'},
      {path: ':id/rename', component: BranchRename, title: 'Sửa tên chi nhánh · ELMS', canDeactivate: [settled]}
    ]
  },
  {
    path: 'account', component: Workspace,
    canActivate: [() => !!inject(Session).token() || inject(Router).parseUrl('/login')],
    children: [
      {
        path: 'change-password', component: ChangePassword, title: 'Đổi mật khẩu · ELMS',
        canDeactivate: [(page: ChangePassword) => !inject(Session).token() || !page.busy()],
      },
      {path: '', redirectTo: 'change-password', pathMatch: 'full'}
    ]
  },
  {
    path: 'admin', component: Workspace,
    canActivate: [() => !!inject(Session).token() || inject(Router).parseUrl('/login')],
    children: [
      {path: 'users', component: Users, title: 'Người dùng · ELMS'},
      {path: 'users/new', component: UserCreate, title: 'Tạo người dùng · ELMS', canDeactivate: [settled]},
      {path: 'users/:id', component: UserDetail, title: 'Chi tiết người dùng · ELMS'},
      {path: 'users/:id/roles', component: UserRoles, title: 'Vai trò của người dùng · ELMS', canDeactivate: [settled]},
      {path: 'roles', component: Roles, title: 'Vai trò · ELMS', canDeactivate: [settled]},
      {path: 'roles/:id/permissions', component: RolePermissions, title: 'Ma trận quyền · ELMS', canDeactivate: [settled]},
      {path: '', redirectTo: 'users', pathMatch: 'full'}
    ]
  },
  {path: '**', redirectTo: 'branches'}
];
