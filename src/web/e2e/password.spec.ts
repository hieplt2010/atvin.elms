import {expect, test, type Locator, type Page} from '@playwright/test';

const endpoint = '/api/v1/auth/change-password';

async function enter(field: Locator, value: string) {
  await expect(field).toBeVisible();
  try {
    await field.fill(value);
  } catch {
    throw Error('Không thể điền trường mật khẩu thử.');
  }
}

async function login(page: Page, value: string, expected = 200) {
  await page.goto('/login');
  await page.locator('#account').fill('demo.customer');
  await enter(page.locator('#password'), value);
  const auth = page.waitForResponse('**/api/v1/auth/login');
  await page.getByRole('button', {name:'Đăng nhập'}).click();
  expect((await auth).status()).toBe(expected);
  if (expected === 200) {
    await expect(page.getByRole('alert')).toHaveText('Bạn không có quyền xem chi nhánh.');
  }
}

async function change(page: Page, oldValue: string, newValue: string, expected: number) {
  await enter(page.locator('[formControlName=currentPassword]'), oldValue);
  await enter(page.locator('[formControlName=newPassword]'), newValue);
  await enter(page.locator('[formControlName=confirmPassword]'), newValue);
  const response = page.waitForResponse('**' + endpoint);
  await page.getByRole('button', {name:'Lưu mật khẩu'}).click();
  expect((await response).status()).toBe(expected);
}

test('TC-010B-01 tự đổi, thu hồi hai phiên, kiểm tra mật khẩu cũ và mới', async ({browser, baseURL, page}) => {
  test.setTimeout(60000);
  const env = (globalThis as typeof globalThis & {process:{env:Record<string, string | undefined>}}).process.env;
  const initial = env['ELMS_DEMO_PASSWORD'];
  if (!initial || baseURL !== 'http://127.0.0.1:45271') throw Error('Yêu cầu môi trường demo cục bộ.');
  const next = ' ' + crypto.randomUUID() + 'aA1! ';
  const other = await browser.newPage({baseURL});
  let changed = false;

  try {
    await login(page, initial);
    await login(other, initial);
    await page.getByRole('link', {name:'Đổi mật khẩu'}).click();
    await expect(page).toHaveURL(/\/account\/change-password$/);
    await expect(page.locator('input[type=password]')).toHaveCount(3);
    await change(page, crypto.randomUUID(), next, 400);
    await expect(page.getByRole('alert')).toBeVisible();
    await change(page, initial, crypto.randomUUID().slice(0,3), 400);
    await expect(page.getByRole('alert')).toContainText('6 đến');
    await change(page, initial, next, 204);
    changed = true;
    await expect(page).toHaveURL(/\/login$/);
    await expect(page.getByRole('status')).toContainText('Đã đổi mật khẩu');
    await expect(page.locator('#password')).toHaveValue('');
    const denied = other.waitForResponse(r => new URL(r.url()).pathname === '/api/v1/branches');
    await other.getByRole('button', {name:'Tìm',exact:true}).click();
    expect((await denied).status()).toBe(401);
    await expect(other).toHaveURL(/\/login$/);
    await login(page, initial, 401);
    await login(page, next);
  } finally {
    await other.close();
    if (changed) {
      await login(page, next);
      await page.getByRole('link', {name:'Đổi mật khẩu'}).click();
      await change(page, next, initial, 204);
      await expect(page).toHaveURL(/\/login$/);
      await login(page, initial);
      await page.getByRole('button', {name:'Đăng xuất'}).click();
      await expect(page).toHaveURL(/\/login$/);
    }
  }
});
