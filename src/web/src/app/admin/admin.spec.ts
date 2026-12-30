import { TestBed } from '@angular/core/testing';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting, TestRequest } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { Access, api, Session, sessionInterceptor } from '../session';
import { routes } from '../routes';

const a = 'a1f2', b = 'b1f2', user = '5b0c', roleId = '77de';
const branch = {[a]: {id: a, code: 'DEMO-A', name: 'Chi nhánh A'}, [b]: {id: b, code: 'DEMO-B', name: 'Chi nhánh B'}};
const page = (...items: unknown[]) => ({items, page: 1, pageSize: 20, totalCount: items.length, totalPages: 1});
const global = (...keys: string[]): Access[] => keys.map(permission => ({permission, scope: 'Global', branchIds: []}));
const only = (branchId: string, ...keys: string[]): Access[] =>
  keys.map(permission => ({permission, scope: 'Branch', branchIds: [branchId]}));

const catalog = {items: [
  {key: 'branch.read', module: 'branch', moduleName: 'Chi nhánh', action: 'read', name: 'Xem chi nhánh', scopeKind: 'Branch'},
  {key: 'branch.update', module: 'branch', moduleName: 'Chi nhánh', action: 'update', name: 'Sửa tên chi nhánh', scopeKind: 'Branch'},
  {key: 'role.create', module: 'role', moduleName: 'Vai trò', action: 'create', name: 'Tạo vai trò', scopeKind: 'Global'},
]};
const role = {id: roleId, code: 'BranchEditor', displayName: 'Sửa chi nhánh', version: '0d3e'};
const matrix = {roleId, permissionKeys: ['branch.update'], version: '0d3e',
  delegableKeys: ['branch.read', 'branch.update'], editable: true, editBlockedBy: null as string | null};
const reader = {roleId: 'c0aa', code: 'Reader', displayName: 'Đọc chi nhánh', permissionKeys: ['branch.read'],
  scopes: ['Global', 'Branch', 'Assigned', 'Customer'], branchIds: null};
const grants = {
  userId: user, version: '9c41',
  grants: [{roleId, roleCode: 'BranchEditor', roleDisplayName: 'Sửa chi nhánh', scope: 'Branch', branchIds: [a],
    permissionKeys: ['branch.update']}],
  hiddenGrants: false, editable: true, editBlockedBy: null as string | null,
  assignableRoles: [{roleId, code: 'BranchEditor', displayName: 'Sửa chi nhánh', permissionKeys: ['branch.update'],
    scopes: ['Global', 'Branch', 'Assigned', 'Customer'], branchIds: null}, reader],
};

describe('ELMS-010C.1 màn hình quản trị', () => {
  let http: HttpTestingController;
  let harness: RouterTestingHarness;
  let el: HTMLElement;

  beforeEach(async () => {
    TestBed.configureTestingModule({providers: [
      provideRouter(routes), provideHttpClient(withInterceptors([sessionInterceptor])), provideHttpClientTesting(),
    ]});
    http = TestBed.inject(HttpTestingController);
    harness = await RouterTestingHarness.create();
    el = harness.fixture.nativeElement;
  });
  afterEach(() => {
    http.verify();
    TestBed.inject(Session).end(false);
  });

  async function settle() {
    harness.detectChanges();
    await harness.fixture.whenStable();
    harness.detectChanges();
  }
  const take = (path: string, method = 'GET'): TestRequest =>
    http.expectOne(r => r.url === api + path && r.method === method, method + ' ' + path);
  async function reply(path: string, body: unknown, method = 'GET') {
    take(path, method).flush(body as object);
    await settle();
  }
  async function reject(request: TestRequest, status: number, code: string) {
    request.flush({status, code, detail: 'chi tiết máy chủ'}, {status, statusText: 'Error'});
    await settle();
  }
  const profile = (access: Access[], userName = 'demo.admin') =>
    reply('/users/me', {id: 'me', userName, roles: [], permissions: [], scope: 'None', branchIds: [], access});

  async function login(access: Access[]) {
    TestBed.inject(Session).login('demo.admin', crypto.randomUUID()).subscribe();
    take('/auth/login', 'POST').flush({
      accessToken: crypto.randomUUID(), expiresAtUtc: new Date(Date.now() + 3600000).toISOString(),
    });
    await settle();
    await profile(access);
    await reply('/branches', page());
  }
  // Đăng nhập, mở màn hình, trả quyền mới và danh sách chi nhánh nếu được xem.
  async function open(url: string, access: Access[]) {
    await login(access);
    await harness.navigateByUrl(url);
    await profile(access);
    if (access.some(x => x.permission === 'branch.read')) {
      const lists = http.match(r => r.url === api + '/branches');
      lists.forEach(x => x.flush(page(branch[a], branch[b])));
      await settle();
    }
  }

  const button = (text: string) => {
    const found = Array.from(el.querySelectorAll('button')).find(x => x.textContent?.trim().startsWith(text));
    if (!found) throw Error('Thiếu nút ' + text);
    return found;
  };
  const has = (text: string) => Array.from(el.querySelectorAll('button')).some(x => x.textContent?.trim().startsWith(text));
  async function click(text: string) { button(text).click(); await settle(); }
  const field = <T extends HTMLElement = HTMLInputElement>(label: string) => {
    const found = Array.from(el.querySelectorAll('label')).find(x => x.textContent?.trim().startsWith(label));
    const control = found?.querySelector<T>('input,select') ?? el.querySelector<T>(`[aria-label="${label}"]`);
    if (!control) throw Error('Thiếu trường ' + label);
    return control;
  };
  async function fill(label: string, value: string) {
    const control = field(label);
    control.value = value;
    control.dispatchEvent(new Event('input'));
    control.dispatchEvent(new Event('change'));
    await settle();
  }
  const alert = () => el.querySelector('[role=alert]')?.textContent ?? '';
  const status = () => el.querySelector('[role=status]')?.textContent ?? '';
  const items = (label: string) => Array.from(el.querySelectorAll(`[aria-label="${label}"] li`)).map(x => x.textContent);

  const granter = global('branch.read', 'user.read', 'grant.read', 'grant.update');
  async function loadGrants(view: object = grants) {
    take(`/users/${user}/roles`).flush(view);
    take('/permissions').flush(catalog);
    await reply('/users/' + user, {id: user, userName: 'demo.nv1', working: true, managementBranchId: a});
  }
  async function openGrants(view: object = grants, access = granter) {
    await open(`/admin/users/${user}/roles`, access);
    await loadGrants(view);
  }
  const saveGrants = async () => { await click('Xem trước'); await click('Lưu vai trò'); return take(`/users/${user}/roles`, 'PUT'); };

  const designer = global('role.read', 'role.create', 'role.update', 'permission.read', 'permission.update');
  async function loadMatrix(view: object = matrix) {
    take(`/roles/${roleId}/permissions`).flush(view);
    take('/permissions').flush(catalog);
    await reply('/roles/' + roleId, role);
  }
  async function openMatrix(view: object = matrix) {
    await open(`/admin/roles/${roleId}/permissions`, designer);
    await loadMatrix(view);
  }

  it('AC-IAM-01 menu theo access, quyền làm mới sau mỗi lần chuyển trang', async () => {
    await login(only(a, 'branch.read'));
    expect(el.querySelector('.menu')).toBeNull();
    await harness.navigateByUrl('/account/change-password');
    await profile(global('user.read', 'role.read'));
    expect(el.querySelector('.menu')?.textContent).toContain('Người dùng');
    expect(el.querySelector('.menu')?.textContent).toContain('Vai trò');
  });

  it('AC-IAM-01 danh sách người dùng: lọc, tên chi nhánh, thử lại, 403 xóa dữ liệu cũ', async () => {
    await open('/admin/users', only(a, 'branch.read', 'user.read'));
    const first = take('/users');
    expect(first.request.params.keys().sort()).toEqual(['page', 'pageSize', 'sort']);
    first.flush(page({id: user, userName: 'demo.nv1', working: true, managementBranchId: a},
      {id: 'x', userName: 'demo.nv2', working: false, managementBranchId: 'c1f2'}));
    await settle();
    const rows = Array.from(el.querySelectorAll('tbody tr')).map(x => x.textContent);
    expect(rows[0]).toContain('DEMO-A · Chi nhánh A');
    expect(rows[1]).toContain('Ngừng làm việc');
    expect(rows[1]).toContain('c1f2');
    // Chi nhánh ngoài phạm vi user.read không có trong bộ lọc.
    expect(Array.from(field<HTMLSelectElement>('Chọn chi nhánh').options).map(x => x.value)).toEqual(['', a]);

    await fill('Tìm kiếm', ' nv ');
    await fill('Trạng thái', 'false');
    await fill('Chọn chi nhánh', a);
    await click('Tìm');
    expect(el.textContent).not.toContain('demo.nv1');
    const second = take('/users');
    expect(['search', 'working', 'branchId', 'page'].map(x => second.request.params.get(x))).toEqual(['nv', 'false', a, '1']);
    second.error(new ProgressEvent('error'));
    await settle();
    await click('Thử lại');
    await reply('/users', page());
    expect(el.textContent).toContain('Không có người dùng phù hợp.');
    await click('Đặt lại');
    expect(field('Chọn chi nhánh').value).toBe('');
    await reject(take('/users'), 403, 'forbidden');
    expect(alert()).toBe('Bạn không có quyền xem người dùng.');
    expect(el.querySelector('tbody')).toBeNull();
  });

  it('AC-010C-01 tạo người dùng: kiểm tra trước, xóa mật khẩu sau khi gửi, báo trùng tên', async () => {
    await open('/admin/users/new', global('branch.read', 'user.read', 'user.create', 'grant.read'));
    const secret = ' ' + crypto.randomUUID() + ' ';
    await click('Tạo người dùng');
    expect(alert()).toContain('Tên đăng nhập');
    await fill('Tên đăng nhập', ' demo.nv1 ');
    await click('Tạo người dùng');
    expect(alert()).toBe('Vui lòng chọn chi nhánh quản lý.');
    await fill('Chọn chi nhánh', a);
    await fill('Mật khẩu ban đầu', secret);
    await fill('Xác nhận mật khẩu', secret.trim());
    await click('Tạo người dùng');
    expect(alert()).toContain('không khớp');
    await fill('Xác nhận mật khẩu', secret);
    await click('Tạo người dùng');

    const create = take('/users', 'POST');
    expect(Object.keys(create.request.body).sort())
      .toEqual(['confirmPassword', 'initialPassword', 'managementBranchId', 'userName']);
    expect(create.request.body.userName).toBe('demo.nv1');
    expect(create.request.body.managementBranchId).toBe(a);
    expect(create.request.body.initialPassword === secret).toBe(true);
    expect(Array.from(el.querySelectorAll<HTMLInputElement>('input[type=password]')).every(x => !x.value)).toBe(true);
    expect(button('Đang lưu').disabled).toBe(true);
    await reject(create, 409, 'user_name_taken');
    expect(alert()).toBe('Tên đăng nhập đã được dùng.');
    expect(field('Tên đăng nhập').value).toBe(' demo.nv1 ');
    expect(has('Tải bản mới')).toBe(false);

    // Người có quyền toàn hệ thống được bỏ trống chi nhánh một cách tường minh.
    field('Chưa xác định chi nhánh').click();
    await settle();
    await fill('Mật khẩu ban đầu', secret);
    await fill('Xác nhận mật khẩu', secret);
    await click('Tạo người dùng');
    const again = take('/users', 'POST');
    expect(again.request.body.managementBranchId).toBeNull();
    again.flush({id: user, userName: 'demo.nv1', working: true, managementBranchId: null}, {status: 201, statusText: 'Created'});
    await settle();
    expect(status()).toContain('Đã tạo người dùng demo.nv1.');
    expect(el.querySelector(`a[href="/admin/users/${user}/roles"]`)).not.toBeNull();
  });

  it('AC-010C-01 quản trị chi nhánh chỉ chọn chi nhánh của mình, thấy định danh khi thiếu quyền xem', async () => {
    await open('/admin/users/new', only(a, 'user.create'));
    expect(el.textContent).not.toContain('Chưa xác định chi nhánh');
    expect(Array.from(field<HTMLSelectElement>('Chọn chi nhánh').options).map(x => x.text)).toEqual(['— Chọn chi nhánh —', a]);
    http.expectNone(r => r.url === api + '/branches');
  });

  it('AC-010C-01 tạo vai trò và báo trùng mã', async () => {
    await open('/admin/roles', designer);
    await reply('/roles', page(role));
    await fill('Mã vai trò', 'có dấu');
    await click('Tạo vai trò');
    expect(alert()).toContain('Mã vai trò dài');
    await fill('Mã vai trò', ' Reader ');
    await fill('Tên hiển thị', ' Đọc ');
    await click('Tạo vai trò');
    const create = take('/roles', 'POST');
    expect(create.request.body).toEqual({code: 'Reader', displayName: 'Đọc'});
    await reject(create, 409, 'role_code_taken');
    expect(alert()).toBe('Mã vai trò đã được dùng.');
    await click('Tạo vai trò');
    take('/roles', 'POST').flush({...role, id: 'new', code: 'Reader'}, {status: 201, statusText: 'Created'});
    await settle();
    await reply('/roles', page(role));
    expect(status()).toContain('Đã tạo vai trò Reader.');
    expect(el.querySelector('a[href="/admin/roles/new/permissions"]')).not.toBeNull();
  });

  it('AC-010C-02 cấp vai trò: bắt buộc chọn phạm vi, xem trước rồi mới lưu, đọc lại sau khi lưu', async () => {
    await openGrants();
    expect(el.querySelector('h1')?.textContent).toBe('demo.nv1');
    expect(has('Lưu vai trò')).toBe(false);
    const role2 = field<HTMLSelectElement>('Thêm vai trò');
    expect(Array.from(role2.options).map(x => x.value)).toEqual(['', reader.roleId]);
    role2.value = reader.roleId;
    await click('Thêm');
    const row = () => el.querySelectorAll<HTMLElement>('.grant')[1];
    const scope = () => row().querySelector<HTMLSelectElement>('select')!;
    expect(scope().value).toBe('');
    await click('Xem trước');
    expect(alert()).toBe('Vui lòng chọn phạm vi cho từng vai trò.');
    scope().value = 'Assigned';
    scope().dispatchEvent(new Event('change'));
    await settle();
    expect(row().textContent).toContain('Chưa có hiệu lực, chờ nghiệp vụ nguồn');
    scope().value = 'Branch';
    scope().dispatchEvent(new Event('change'));
    await settle();
    await click('Xem trước');
    expect(alert()).toContain('ít nhất một chi nhánh');
    row().querySelectorAll<HTMLInputElement>('input[type=checkbox]')[1].click();
    await settle();
    await click('Xem trước');
    expect(alert()).toBe('');
    expect(items('Thêm')).toEqual(['Xem chi nhánh · DEMO-B · Chi nhánh B']);

    // Sửa tiếp thì phải xem trước lại.
    await click('Gỡ vai trò Sửa chi nhánh');
    expect(has('Lưu vai trò')).toBe(false);
    await click('Xem trước');
    expect(items('Bỏ')).toEqual(['Sửa tên chi nhánh · DEMO-A · Chi nhánh A']);
    await click('Lưu vai trò');
    const save = take(`/users/${user}/roles`, 'PUT');
    expect(save.request.body).toEqual({version: '9c41', grants: [{roleId: 'c0aa', scope: 'Branch', branchIds: [b]}]});
    expect(button('Đang lưu').disabled).toBe(true);
    save.flush(null, {status: 204, statusText: 'No Content'});
    await settle();
    expect(status()).toContain('Đã lưu');
    await loadGrants({...grants, version: 'moi', grants: []});
    expect(el.textContent).toContain('Chưa có vai trò nào.');
  });

  it('AC-010C-03 dòng thiếu phạm vi phải chọn lại, dòng chi nhánh rỗng đang lưu được giữ', async () => {
    await openGrants({...grants, grants: [{...grants.grants[0], branchIds: []},
      {...grants.grants[0], ...{roleId: 'c0aa', roleCode: 'Reader', roleDisplayName: 'Đọc chi nhánh'}, scope: 'None'}]});
    await click('Xem trước');
    expect(alert()).toBe('Vui lòng chọn phạm vi cho từng vai trò.');
    await click('Gỡ vai trò Đọc chi nhánh');
    const save = await saveGrants();
    expect(save.request.body.grants).toEqual([{roleId, scope: 'Branch', branchIds: []}]);
    await reject(save, 403, 'grant_exceeds_authority');
    expect(alert()).toContain('vượt thẩm quyền');
    expect(el.querySelectorAll('.grant').length).toBe(1);
    expect(button('Lưu vai trò').disabled).toBe(false);
  });

  it('AC-IAM-02 409 giữ lựa chọn, khóa lưu, chỉ thay dữ liệu khi bấm Tải bản mới', async () => {
    await openGrants();
    await click('Gỡ vai trò');
    await reject(await saveGrants(), 409, 'version_conflict');
    expect(alert()).toContain('Dữ liệu đã được người khác thay đổi');
    expect(el.textContent).not.toContain('chi tiết máy chủ');
    expect(el.querySelectorAll('.grant').length).toBe(0);
    expect(button('Lưu vai trò').disabled).toBe(true);
    http.expectNone(`${api}/users/${user}/roles`);
    await click('Tải bản mới');
    await loadGrants({...grants, version: 'moi'});
    expect(alert()).toBe('');
    expect(el.querySelectorAll('.grant').length).toBe(1);
    expect((await saveGrants()).request.body.version).toBe('moi');
  });

  it('AC-IAM-02 mất mạng khi lưu: báo chưa rõ kết quả và yêu cầu tải lại', async () => {
    await openGrants();
    (await saveGrants()).error(new ProgressEvent('error'));
    await settle();
    expect(alert()).toContain('Chưa rõ kết quả lưu');
    expect(button('Lưu vai trò').disabled).toBe(true);
    await click('Tải bản mới');
    await loadGrants();
    expect(alert()).toBe('');
  });

  for (const [code, text] of [[403, 'không còn quyền'], [404, 'Không tìm thấy']] as const) {
    it(`AC-IAM-01 ${code} khi lưu: xóa dữ liệu đang hiển thị và làm mới quyền`, async () => {
      await openGrants();
      await reject(await saveGrants(), code, code === 403 ? 'forbidden' : 'not_found');
      expect(alert()).toContain(text);
      expect(el.textContent).not.toContain('demo.nv1');
      expect(el.querySelector('.grant')).toBeNull();
      await profile([]);
      expect(el.querySelector('.menu')).toBeNull();
    });
  }

  it('AC-010C-03 chỉ đọc: nêu lý do, báo quyền bị ẩn, không có nút sửa', async () => {
    await openGrants({...grants, editable: false, editBlockedBy: 'target_exceeds_authority', hiddenGrants: true, assignableRoles: []});
    expect(el.textContent).toContain('Người này có quyền ngoài phạm vi bạn quản lý');
    expect(el.textContent).toContain('vượt thẩm quyền của bạn');
    expect(el.textContent).toContain('DEMO-A · Chi nhánh A');
    expect(el.querySelector('.tile select, .tile input')).toBeNull();
    expect(['Xem trước', 'Lưu', 'Gỡ', 'Thêm'].some(has)).toBe(false);
  });

  it('AC-010C-02 ma trận: chỉ sửa khóa được ủy nhiệm, nêu thêm và bỏ trước khi lưu', async () => {
    await openMatrix();
    expect(field('Tạo vai trò').disabled).toBe(true);
    expect(button('Lưu ma trận').disabled).toBe(true);
    field('Xem chi nhánh').click();
    field('Sửa tên chi nhánh').click();
    await settle();
    expect(el.textContent).toContain('Thêm: Xem chi nhánh');
    expect(el.textContent).toContain('Bỏ: Sửa tên chi nhánh');
    expect(button('Lưu tên').disabled).toBe(true);
    await click('Lưu ma trận');
    const save = take(`/roles/${roleId}/permissions`, 'PUT');
    expect(save.request.body).toEqual({permissionKeys: ['branch.read'], version: '0d3e'});
    save.flush(null, {status: 204, statusText: 'No Content'});
    await settle();
    await loadMatrix({...matrix, permissionKeys: ['branch.read'], version: 'moi'});
    expect(field('Xem chi nhánh').checked).toBe(true);
    expect(field('Sửa tên chi nhánh').checked).toBe(false);

    await fill('Tên hiển thị mới', ' Biên tập ');
    await click('Lưu tên');
    const rename = take('/roles/' + roleId, 'PUT');
    expect(rename.request.body).toEqual({displayName: 'Biên tập', version: 'moi'});
    await reject(rename, 409, 'version_conflict');
    expect(field('Tên hiển thị mới').value).toBe(' Biên tập ');
    expect(button('Lưu tên').disabled).toBe(true);
  });

  it('AC-010C-03 ma trận của vai trò đang giữ bị khóa', async () => {
    await openMatrix({...matrix, editable: false, editBlockedBy: 'self_role'});
    expect(el.textContent).toContain('Bạn đang giữ vai trò này');
    expect(Array.from(el.querySelectorAll<HTMLInputElement>('.matrix input')).every(x => x.disabled)).toBe(true);
    expect(has('Lưu ma trận')).toBe(false);
  });

  it('AC-010C-02 sửa tên chi nhánh khi không được xem: chỉ dùng định danh và version', async () => {
    const access = only(b, 'branch.update');
    await login(access);
    const link = el.querySelector<HTMLAnchorElement>(`a[href="/branches/${b}/rename"]`)!;
    expect(link.textContent).toContain(b);
    link.click();
    await settle();
    await profile(access);
    await reply(`/branches/${b}/edit-version`, {version: 'e2b7'});
    http.expectNone(api + '/branches/' + b);
    expect(el.textContent).not.toContain('Tên hiện tại');
    await fill('Tên mới', '  ');
    await click('Lưu tên');
    expect(alert()).toContain('1–150');
    await fill('Tên mới', ' Chi nhánh mới ');
    await click('Lưu tên');
    const save = take(`/branches/${b}/rename`, 'POST');
    expect(save.request.body).toEqual({name: 'Chi nhánh mới', version: 'e2b7'});
    save.flush(null, {status: 204, statusText: 'No Content'});
    await settle();
    await reply(`/branches/${b}/edit-version`, {version: 'moi'});
    expect(status()).toContain('Đã lưu tên chi nhánh.');
    expect(field('Tên mới').value).toBe('');
  });

  it('AC-IAM-01 đổi phiên: bỏ phản hồi cũ, xóa quyền và dữ liệu của người trước', async () => {
    await openGrants();
    const save = await saveGrants();
    TestBed.inject(Session).end(false);
    await settle();
    expect(save.cancelled).toBe(true);
    expect(TestBed.inject(Session).profile()).toBeNull();
    expect(el.querySelector('h2')?.textContent).toBe('Đăng nhập');
    expect(el.textContent).not.toContain('demo.nv1');
    await login(only(b, 'branch.read'));
    expect(el.querySelector('.menu')).toBeNull();
    expect(el.textContent).not.toContain('demo.nv1');
  });
});
