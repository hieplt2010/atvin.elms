import {expect, test, type Locator, type Page} from '@playwright/test';

// ELMS-010C.1 trên API thật, cần demo.admin và demo.admin.a (Start-Demo.ps1 -Test).
// Gộp một luồng và chỉ đăng nhập ba lần vì mọi tệp E2E dùng chung giới hạn 30 lượt mỗi phút.

const env = (globalThis as typeof globalThis & {process: {env: Record<string, string | undefined>}}).process.env;
const id = crypto.randomUUID().slice(0, 8);
const reader = {code: 'e2e-read-' + id, name: 'Đọc thử ' + id};
const editor = {code: 'e2e-edit-' + id, name: 'Sửa thử ' + id};
const userName = 'e2e.' + id;

// Không để Playwright in giá trị mật khẩu khi thao tác lỗi.
async function enter(field: Locator, value: string) {
  await expect(field).toBeVisible();
  try {
    await field.fill(value);
  } catch {
    throw Error('Không thể điền trường mật khẩu thử.');
  }
}

async function login(page: Page, user: string, secret: string) {
  await page.goto('/login');
  await page.locator('#account').fill(user);
  await enter(page.locator('#password'), secret);
  const auth = page.waitForResponse('**/api/v1/auth/login');
  await page.getByRole('button', {name: 'Đăng nhập'}).click();
  expect((await auth).status()).toBe(200);
  await expect(page).toHaveURL(/\/branches$/);
  await expect(page.locator('.username')).toHaveText(user);
}

// Chuyển trang nội bộ, giữ nguyên phiên chỉ có trong bộ nhớ.
async function open(page: Page, path: string) {
  const profile = page.waitForResponse('**/api/v1/users/me');
  await page.evaluate(url => {
    history.pushState(null, '', url);
    window.dispatchEvent(new PopStateEvent('popstate'));
  }, path);
  await profile;
}

async function send(page: Page, button: string, method: string, path: RegExp, status: number) {
  const response = page.waitForResponse(r => r.request().method() === method && path.test(new URL(r.url()).pathname));
  await page.getByRole('button', {name: button, exact: true}).click();
  expect((await response).status()).toBe(status);
}

async function fits(page: Page) {
  const size = page.viewportSize();
  await page.setViewportSize({width: 390, height: 844});
  expect(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth)).toBe(true);
  if (size) await page.setViewportSize(size);
}

const row = (page: Page, role: {name: string}) => page.getByRole('group', {name: role.name});
const alert = (page: Page) => page.getByRole('alert');
const status = (page: Page) => page.getByRole('status');

async function addRole(page: Page, role: {code: string; name: string}, code: string) {
  await page.getByLabel('Thêm vai trò').selectOption({label: `${role.name} (${role.code})`});
  await page.getByRole('button', {name: 'Thêm', exact: true}).click();
  const group = row(page, role);
  await expect(group.getByLabel('Phạm vi')).toHaveValue('');
  await group.getByLabel('Phạm vi').selectOption('Branch');
  await group.getByRole('checkbox', {name: code}).check();
}

async function saveGrants(page: Page, group: 'Thêm' | 'Bỏ', lines: RegExp[], expected = 204) {
  await expect(page.getByRole('button', {name: 'Lưu vai trò'})).toHaveCount(0);
  await page.getByRole('button', {name: 'Xem trước'}).click();
  await expect(page.getByRole('list', {name: group, exact: true}).getByRole('listitem')).toHaveText(lines);
  await send(page, 'Lưu vai trò', 'PUT', /\/users\/[^/]+\/roles$/, expected);
  if (expected === 204) await expect(status(page)).toHaveText('Đã lưu vai trò của người dùng.');
}

async function createRole(page: Page, role: {code: string; name: string}, permission: string) {
  await page.getByRole('link', {name: 'Vai trò', exact: true}).click();
  await page.getByLabel('Mã vai trò').fill(role.code);
  await page.getByLabel('Tên hiển thị').fill(role.name);
  await send(page, 'Tạo vai trò', 'POST', /\/roles$/, 201);
  await page.getByRole('link', {name: 'Mở ma trận quyền của vai trò vừa tạo'}).click();
  await expect(page.getByRole('heading', {level: 1})).toHaveText(role.name);
  await page.getByRole('checkbox', {name: permission}).check();
  await expect(page.getByText('Thêm: ' + permission)).toBeVisible();
  await send(page, 'Lưu ma trận', 'PUT', /\/roles\/[^/]+\/permissions$/, 204);
  await expect(status(page)).toHaveText('Đã lưu ma trận quyền.');
  // Ma trận hiển thị là bản đọc lại từ máy chủ sau khi lưu.
  await expect(page.getByText('Chưa có thay đổi.')).toBeVisible();
  await expect(page.getByRole('checkbox', {name: permission})).toBeChecked();
  await expect(page.getByRole('checkbox', {checked: true})).toHaveCount(1);
}

async function renameBranch(page: Page, name: string) {
  await page.getByLabel('Tên mới').fill(name);
  await send(page, 'Lưu tên', 'POST', /\/branches\/[^/]+\/rename$/, 204);
  await expect(status(page)).toHaveText('Đã lưu tên chi nhánh.');
}

test('TC-010C-01a, 01c, 02a, 02b và R1 · quản trị người dùng, vai trò, phạm vi', async ({browser, baseURL, page: admin}) => {
  test.setTimeout(180000);
  const demo = env['ELMS_DEMO_PASSWORD'];
  if (!demo || !baseURL?.startsWith('http://127.0.0.1:')) throw Error('Yêu cầu môi trường demo cục bộ.');
  const secret = crypto.randomUUID() + 'aA1!';
  const local = await browser.newPage({baseURL});
  const member = await browser.newPage({baseURL, viewport: {width: 390, height: 844}});
  const ids: Record<string, string> = {};
  let oldName = '';
  let renamed = false;
  let userId = '';

  try {
    await test.step('Quản trị toàn cục tạo hai vai trò và đặt ma trận', async () => {
      await login(admin, 'demo.admin', demo);
      for (const code of ['DEMO-A', 'DEMO-B']) {
        const link = admin.getByRole('row').filter({hasText: code}).getByRole('link');
        ids[code] = (await link.getAttribute('href'))!.split('/').pop()!;
        if (code === 'DEMO-B') oldName = (await link.innerText()).replace('→', '').trim();
      }
      await createRole(admin, reader, 'Xem chi nhánh');
      await fits(admin);
      reader.name += ' mới';
      await admin.getByLabel('Tên hiển thị mới').fill(reader.name);
      await send(admin, 'Lưu tên', 'PUT', /\/roles\/[^/]+$/, 204);
      await expect(admin.getByRole('heading', {level: 1})).toHaveText(reader.name);
      await createRole(admin, editor, 'Sửa tên chi nhánh');

      await admin.getByRole('link', {name: 'Vai trò', exact: true}).click();
      await admin.getByLabel('Mã vai trò').fill(reader.code.toUpperCase());
      await admin.getByLabel('Tên hiển thị').fill('Trùng mã');
      await send(admin, 'Tạo vai trò', 'POST', /\/roles$/, 409);
      await expect(alert(admin)).toHaveText('Mã vai trò đã được dùng.');
      await admin.getByLabel('Mã chính xác').fill(reader.code);
      await admin.getByRole('button', {name: 'Tìm', exact: true}).click();
      await expect(admin.locator('tbody tr')).toHaveCount(1);
      await expect(admin.locator('tbody')).toContainText(reader.name);
      await fits(admin);
    });

    await test.step('Tạo người dùng, tìm và mở chi tiết', async () => {
      await admin.getByRole('link', {name: 'Người dùng', exact: true}).click();
      await admin.getByRole('link', {name: 'Tạo người dùng'}).click();
      await admin.getByLabel('Tên đăng nhập').fill(userName);
      await expect(admin.getByLabel('Chọn chi nhánh').locator('option')).toHaveCount(3);
      await admin.getByLabel('Chọn chi nhánh').selectOption(ids['DEMO-A']);
      await enter(admin.getByLabel('Mật khẩu ban đầu'), secret);
      await enter(admin.getByLabel('Xác nhận mật khẩu'), secret);
      await send(admin, 'Tạo người dùng', 'POST', /\/users$/, 201);
      await expect(status(admin)).toContainText(userName);
      expect(await admin.locator('input[type=password]').evaluateAll(
        fields => fields.every(x => !(x as HTMLInputElement).value))).toBe(true);
      await fits(admin);

      await admin.getByRole('link', {name: '← Danh sách người dùng'}).click();
      await admin.getByRole('searchbox', {name: 'Tìm kiếm'}).fill(userName.toUpperCase());
      await admin.getByRole('button', {name: 'Tìm', exact: true}).click();
      await expect(admin.locator('tbody tr')).toHaveCount(1);
      await expect(admin.locator('tbody')).toContainText('DEMO-A');
      await fits(admin);
      await admin.getByRole('link', {name: userName}).click();
      await expect(admin.getByRole('heading', {level: 1})).toHaveText(userName);
      userId = new URL(admin.url()).pathname.split('/').pop()!;
      await admin.getByRole('link', {name: 'Vai trò của người dùng'}).click();
      await expect(admin.getByText('Chưa có vai trò nào.')).toBeVisible();
    });

    await test.step('Quản trị chi nhánh A chỉ thấy và cấp trong phạm vi A', async () => {
      await login(local, 'demo.admin.a', demo);
      await expect(local.getByRole('link', {name: 'Người dùng', exact: true})).toBeVisible();
      await expect(local.getByRole('link', {name: 'Vai trò', exact: true})).toHaveCount(0);
      await open(local, '/admin/roles');
      await expect(alert(local)).toHaveText('Bạn không có quyền xem vai trò.');
      await local.getByRole('link', {name: 'Người dùng', exact: true}).click();
      await expect(local.locator('tbody')).toContainText(userName);
      await expect(local.locator('tbody')).not.toContainText('demo.global');
      await local.getByRole('link', {name: userName}).click();
      await local.getByRole('link', {name: 'Vai trò của người dùng'}).click();
      await addRole(local, editor, 'DEMO-A');
      await expect(row(local, editor).getByLabel('Phạm vi').locator('option'))
        .toHaveText(['— Chọn phạm vi —', 'Theo chi nhánh']);
      await expect(row(local, editor).getByRole('checkbox')).toHaveCount(1);
    });

    await test.step('R1 · hai trình duyệt cùng version, chỉ lượt lưu đầu thành công', async () => {
      await addRole(admin, reader, 'DEMO-A');
      await saveGrants(admin, 'Thêm', [/Xem chi nhánh · DEMO-A/]);
      await saveGrants(local, 'Thêm', [/Sửa tên chi nhánh · DEMO-A/], 409);
      await expect(alert(local)).toContainText('Dữ liệu đã được người khác thay đổi');
      await expect(row(local, editor)).toBeVisible();
      await expect(local.getByRole('button', {name: 'Lưu vai trò'})).toBeDisabled();
      await local.getByRole('button', {name: 'Tải bản mới'}).click();
      await expect(row(local, reader)).toBeVisible();
      await expect(row(local, editor)).toHaveCount(0);
    });

    await test.step('Cấp sửa B, quản trị chi nhánh A không còn được sửa người này', async () => {
      await addRole(admin, editor, 'DEMO-B');
      await saveGrants(admin, 'Thêm', [/Sửa tên chi nhánh · DEMO-B/]);
      await expect(row(admin, editor).getByRole('checkbox', {name: 'DEMO-B'})).toBeChecked();
      await fits(admin);
      await open(local, '/admin/users/' + userId);
      await local.getByRole('link', {name: 'Vai trò của người dùng'}).click();
      await expect(local.getByText('Người này có quyền ngoài phạm vi bạn quản lý.')).toBeVisible();
      await expect(local.getByText('vượt thẩm quyền của bạn')).toBeVisible();
      await expect(local.getByRole('button', {name: 'Xem trước'})).toHaveCount(0);
      await expect(local.locator('main')).not.toContainText(ids['DEMO-B']);
    });

    const list = member.getByRole('table').locator('tbody tr');
    const search = () => member.getByRole('button', {name: 'Tìm', exact: true}).click();

    await test.step('Người nhận đọc A, sửa B mà không đọc được B', async () => {
      await login(member, userName, secret);
      await expect(list).toHaveCount(1);
      await expect(list).toContainText('DEMO-A');
      await fits(member);
      await open(member, `/branches/${ids['DEMO-A']}/rename`);
      await expect(alert(member)).toHaveText('Không tìm thấy chi nhánh cần sửa.');
      await member.getByRole('link', {name: '← Danh sách chi nhánh'}).click();
      await member.getByRole('link', {name: 'Sửa tên chi nhánh ' + ids['DEMO-B']}).click();
      await expect(member.getByLabel('Tên mới')).toBeVisible();
      await expect(member.locator('main')).not.toContainText(oldName);
      await expect(member.locator('main')).not.toContainText('DEMO-B');
      renamed = true;
      await renameBranch(member, 'Tên thử ' + id);
      await fits(member);
      await open(member, '/branches/' + ids['DEMO-B']);
      await expect(alert(member)).toHaveText('Không tìm thấy chi nhánh.');
      await member.getByRole('link', {name: '← Danh sách chi nhánh'}).click();
      await expect(list).toHaveCount(1);
    });

    await test.step('Thêm rồi bỏ đọc B, gỡ vai trò đọc cuối ngay trên phiên cũ', async () => {
      const readB = row(admin, reader).getByRole('checkbox', {name: 'DEMO-B'});
      await readB.check();
      await saveGrants(admin, 'Thêm', [/Xem chi nhánh · DEMO-B/]);
      await search();
      await expect(list).toHaveCount(2);
      await expect(list.filter({hasText: 'DEMO-B'})).toContainText('Tên thử ' + id);

      await expect(readB).toBeChecked();
      await readB.uncheck();
      await saveGrants(admin, 'Bỏ', [/Xem chi nhánh · DEMO-B/]);
      await search();
      await expect(list).toHaveCount(1);
      await expect(list).toContainText('DEMO-A');

      await admin.getByRole('button', {name: 'Gỡ vai trò ' + reader.name}).click();
      await saveGrants(admin, 'Bỏ', [/Xem chi nhánh · DEMO-A/]);
      await search();
      await expect(alert(member)).toHaveText('Bạn không có quyền xem chi nhánh.');
      await expect(member.locator('tbody')).toHaveCount(0);
    });
  } finally {
    // Tệp E2E khác đọc cùng DB nên phải trả lại tên cũ kể cả khi ca này thất bại.
    try {
      if (renamed) {
        await open(admin, `/branches/${ids['DEMO-B']}/rename`);
        await renameBranch(admin, oldName);
        await expect(admin.locator('dd').first()).toHaveText(oldName);
      }
    } finally {
      await local.close();
      await member.close();
    }
  }
});
