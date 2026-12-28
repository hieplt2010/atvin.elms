import {expect, test, type Page} from '@playwright/test';

type Branch = {id: string; code: string; name: string};
const api = '/api/v1/branches';
let branches: Branch[];

async function authenticate(page: Page, user: string, wrong = false) {
  const env = (globalThis as typeof globalThis & {process: {env: Record<string, string | undefined>}}).process.env;
  const secret = env['ELMS_DEMO_PASSWORD'];
  if (!secret) throw Error('Thiếu cấu hình môi trường thử');
  await page.goto('/login');
  await page.locator('#account').fill(user);
  await expect(page.locator('#password')).toBeVisible();
  try {
    await page.locator('#password').fill(wrong ? crypto.randomUUID() : secret);
  } catch {
    throw Error('Không thể điền thông tin thử');
  }
  const response = page.waitForResponse(r => new URL(r.url()).pathname === '/api/v1/auth/login');
  await page.getByRole('button', {name:'Đăng nhập'}).click();
  expect((await response).status()).toBe(wrong ? 401 : 200);
}

function request(page: Page, path: string) {
  return page.waitForResponse(r => new URL(r.url()).pathname === path);
}

async function logout(page: Page) {
  const response = request(page, '/api/v1/auth/logout');
  await page.getByRole('button', {name:'Đăng xuất'}).click();
  expect((await response).status()).toBe(204);
  await expect(page).toHaveURL(/\/login$/);
  await expect(page.locator('dd, tbody')).toHaveCount(0);
}

test.beforeAll(async ({browser, baseURL}) => {
  const page = await browser.newPage({baseURL});
  try {
    const list = request(page, api);
    await authenticate(page, 'demo.global');
    const resp = await list;
    expect(resp.status()).toBe(200);
    branches = (await resp.json()).items;
    expect(branches.map(x => x.code)).toEqual(['DEMO-A', 'DEMO-B']);
    await logout(page);
  } finally {
    await page.close();
  }
});

test('AC-M1-03/09 chưa xác thực · danh sách và hai ID thật', async ({page}) => {
  for (const suffix of ['', ...branches.map(x => '/' + x.id)]) {
    expect((await page.request.get(api + suffix)).status()).toBe(401);
    await page.goto('/branches' + suffix);
    await expect(page).toHaveURL(/\/login$/);
    await expect(page.locator('dd, tbody')).toHaveCount(0);
    for (const branch of branches) {
      await expect(page.locator('body')).not.toContainText(branch.name);
      await expect(page.locator('body')).not.toContainText(branch.code);
    }
  }
});

const cases = [
  ['demo.global', 200, 200, 200],
  ['demo.a', 200, 200, 404],
  ['demo.ab', 200, 200, 200],
  ['demo.empty', 200, 404, 404],
  ['demo.assigned', 403, 403, 403],
  ['demo.customer', 403, 403, 403],
] as const;

for (const [user, listStatus, a, b] of cases) {
  test('AC-M1-03/09/10 ' + user + ' · danh sách ' + listStatus + ', A ' + a + ', B ' + b, async ({page}) => {
    const list = request(page, api);
    await authenticate(page, user);
    const result = await list;
    expect(result.status()).toBe(listStatus);
    const allowed = branches.filter((_, i) => [a,b][i] === 200);
    if (listStatus === 403) {
      await expect(page.getByRole('alert')).toHaveText('Bạn không có quyền xem chi nhánh.');
    } else {
      const body = await result.json();
      expect(body.totalCount).toBe(allowed.length);
      expect(body.items).toEqual(allowed);
      if (!allowed.length) await expect(page.getByText('Không có chi nhánh phù hợp.')).toBeVisible();
    }
    await expect(page.locator('tbody tr')).toHaveCount(allowed.length);
    for (const branch of allowed) {
      const row = page.locator('tbody tr').filter({hasText:branch.code});
      await expect(row).toContainText(branch.name);
    }
    for (const [i, branch] of branches.entries()) {
      const expected = [a,b][i];
      if (expected !== 200) {
        await expect(page.locator('body')).not.toContainText(branch.code);
        await expect(page.locator('body')).not.toContainText(branch.name);
      }
      const response = request(page, api + '/' + branch.id);
      await page.evaluate(id => {
        history.pushState(null, '', '/branches/' + id);
        window.dispatchEvent(new PopStateEvent('popstate'));
      }, branch.id);
      expect((await response).status()).toBe(expected);
      if (expected === 200) {
        await expect(page.locator('h1')).toHaveText(branch.name);
        await expect(page.locator('dd')).toHaveText([branch.code, branch.id]);
      } else {
        await expect(page.getByRole('alert')).toHaveText(expected === 403
          ? 'Bạn không có quyền xem chi nhánh.' : 'Không tìm thấy chi nhánh.');
        await expect(page.locator('dd, tbody')).toHaveCount(0);
        for (const x of branches) {
          await expect(page.locator('body')).not.toContainText(x.name);
          await expect(page.locator('body')).not.toContainText(x.code);
        }
      }
    }
    await logout(page);
  });
}

test('AC-M1-07 sai mật khẩu, AC-M1-08 mất kết nối và thử lại', async ({page}) => {
  await authenticate(page, 'demo.a', true);
  await expect(page.getByRole('alert')).toHaveText('Không thể đăng nhập. Vui lòng kiểm tra lại thông tin.');
  await page.route('**/api/v1/branches?*', route => route.abort('connectionfailed'), {times:1});
  await authenticate(page, 'demo.a');
  await expect(page.getByRole('alert')).toContainText('Không thể tải dữ liệu.');
  const response = request(page, api);
  await page.getByRole('button', {name:'Thử lại'}).click();
  expect((await response).status()).toBe(200);
  await expect(page.locator('tbody tr')).toHaveCount(1);
  await expect(page.locator('tbody')).toContainText('DEMO-A');
  await logout(page);
});
