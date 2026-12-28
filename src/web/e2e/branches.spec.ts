import { expect, Page, test } from '@playwright/test';

async function login(page: Page, user: string) {
  const password = process.env['ELMS_DEMO_PASSWORD'];
  if (!password) throw Error('Thiếu biến ELMS_DEMO_PASSWORD');
  await page.goto('/login');
  await page.locator('#account').fill(user);
  const field = page.locator('#password');
  await expect(field).toBeVisible();
  try {
    await field.fill(password);
  } catch {
    throw Error('Không thể nhập mật khẩu thử.');
  }
  await page.getByRole('button', {name: 'Đăng nhập'}).click();
}

test('AC-M1-07 không truy cập trực tiếp, kiểm tra trường bắt buộc', async ({page}) => {
  await page.goto('/branches/123');
  await expect(page).toHaveURL(/\/login$/);
  await page.getByRole('button', {name:'Đăng nhập'}).click();
  await expect(page.getByText('Vui lòng nhập mật khẩu.')).toBeVisible();
});

test('AC-M1-08,09,10 lọc, phân trang, chi tiết, thoát và đổi phạm vi', async ({page}) => {
  await login(page, 'demo.global');
  const table = page.getByRole('table');
  const submit = page.getByRole('button', {name: 'Tìm'});
  await expect(table.getByRole('row')).toHaveCount(3);
  const b = table.getByRole('row').filter({hasText:'DEMO-B'}).getByRole('link');
  const href = await b.getAttribute('href');
  if (!href) throw Error('Thiếu liên kết chi nhánh');
  await page.getByLabel('Số dòng').selectOption({label: '1'});
  await page.getByLabel('Sắp xếp').selectOption('-code');
  await submit.click();
  await expect(table.getByRole('row')).toHaveCount(2);
  await expect(table).toContainText('DEMO-B');
  await page.getByRole('button', {name:'Sau'}).click();
  await expect(table).toContainText('DEMO-A');
  await page.getByLabel('Mã chính xác').fill('DEMO-B');
  await submit.click();
  await b.click();
  await expect(page.locator('dd').first()).toHaveText('DEMO-B');
  await page.getByRole('button', {name:'Đăng xuất'}).click();
  await expect(page).toHaveURL(/\/login$/);
  await page.goBack();
  await expect(page.locator('dd')).toHaveCount(0);
  await login(page,'demo.a');
  await expect(table).toContainText('DEMO-A');
  await expect(table).not.toContainText('DEMO-B');
  await page.getByRole('searchbox').fill('DEMO-B');
  await submit.click();
  await expect(page.getByText('Không có chi nhánh phù hợp.')).toBeVisible();
  // Điều hướng nội bộ tới ID ngoài phạm vi, giữ nguyên phiên đang kiểm tra.
  await page.evaluate(path => {
    history.pushState(null, '', path);
    window.dispatchEvent(new PopStateEvent('popstate'));
  }, href);
  await expect(page.getByRole('alert')).toHaveText('Không tìm thấy chi nhánh.');
  await expect(page.locator('dd')).toHaveCount(0);
});

test('AC-M1-03 phạm vi hợp hai vai trò trên thiết bị nhỏ', async ({page}) => {
  await page.setViewportSize({width:360,height:780});
  await login(page,'demo.ab');
  await expect(page.locator('tbody tr')).toHaveCount(2);
  expect(await page.evaluate(() => document.body.scrollWidth <= innerWidth)).toBe(true);
  await page.reload();
  await expect(page).toHaveURL(/\/login$/);
});

test('AC-M1-09 tập rỗng', async ({page}) => {
  await login(page,'demo.empty');
  await expect(page.getByText('Không có chi nhánh phù hợp.')).toBeVisible();
});

for (const user of ['demo.assigned', 'demo.customer']) {
  test('AC-M1-09 từ chối ' + user, async ({page}) => {
    await login(page,user);
    await expect(page.getByRole('alert')).toHaveText('Bạn không có quyền xem chi nhánh.');
    await expect(page.locator('tbody')).toHaveCount(0);
  });
}

for (const user of ['demo.locked', 'demo.inactive']) {
  test('AC-M1-07 từ chối ' + user, async ({page}) => {
    await login(page,user);
    await expect(page.getByRole('alert')).toHaveText('Không thể đăng nhập. Vui lòng kiểm tra lại thông tin.');
  });
}
