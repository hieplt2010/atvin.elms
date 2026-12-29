import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { ChangePassword } from './change-password';
import { api, Session } from './session';

describe('AC-010B-01', () => {
  const path = api + '/auth/change-password';
  const end = vi.fn();
  let requests: HttpTestingController;

  beforeEach(() => {
    end.mockClear();
    TestBed.configureTestingModule({providers:[
      provideHttpClient(), provideHttpClientTesting(), provideRouter([]),
      {provide: Session, useValue:{end}},
    ]});
    requests = TestBed.inject(HttpTestingController);
  });
  afterEach(() => requests.verify());

  function setup() {
    const fixture = TestBed.createComponent(ChangePassword);
    fixture.detectChanges();
    const el: HTMLElement = fixture.nativeElement;
    const inputs = Array.from(el.querySelectorAll('input'));
    const fill = (...values: string[]) => values.forEach((value, index) => {
      inputs[index].value = value;
      inputs[index].dispatchEvent(new Event('input'));
    });
    const submit = () => {
      fixture.componentInstance.submit();
      fixture.detectChanges();
    };
    return {fixture, el, inputs, fill, submit};
  }

  it('chặn thiếu, trùng mật khẩu cũ và xác nhận lệch', () => {
    const {el, fill, submit} = setup();
    const value = crypto.randomUUID();
    submit();
    expect(el.textContent).toContain('nhập đủ ba trường');
    fill(value, value, value);
    submit();
    expect(el.textContent).toContain('phải khác');
    fill(value, value, value + ' ');
    submit();
    expect(el.textContent).toContain('không khớp');
    requests.expectNone(path);
  });

  it('giữ nguyên khoảng trắng, không gửi lặp, xóa dữ liệu khi thành công', () => {
    const {el, inputs, fill, submit} = setup();
    const value = ' ' + crypto.randomUUID() + ' ';
    fill(crypto.randomUUID(), value, value);
    submit();
    submit();
    expect(el.querySelector('button')?.disabled).toBe(true);
    const req = requests.expectOne(path);
    expect(req.request.method).toBe('POST');
    expect(Object.keys(req.request.body).sort()).toEqual(['confirmPassword','currentPassword','newPassword']);
    expect(req.request.body.newPassword === value).toBe(true);
    req.flush(null, {status:204,statusText:'No Content'});
    expect(inputs.every(x => !x.value)).toBe(true);
    expect(end).toHaveBeenCalledWith(false, expect.stringContaining('Đã đổi'));
  });

  it('ẩn nội dung lỗi máy chủ, giới hạn thử và yêu cầu xác thực lại nếu mất mạng', () => {
    const {fixture, el, fill, submit} = setup();
    const value = crypto.randomUUID();
    fill(crypto.randomUUID(), value, value);
    submit();
    requests.expectOne(path).flush({code:'password_policy',detail:value}, {status:400,statusText:'Bad Request'});
    fixture.detectChanges();
    expect(el.querySelector('[role=alert]')?.textContent).toContain('6 đến');
    expect(el.textContent?.includes(value)).toBe(false);
    submit();
    requests.expectOne(path).flush(null, {status:429,statusText:'Too Many Requests'});
    fixture.detectChanges();
    expect(el.textContent).toContain('đợi 5 phút');
    expect(end).not.toHaveBeenCalled();
    submit();
    requests.expectOne(path).error(new ProgressEvent('error'));
    expect(end).toHaveBeenCalledWith(false, expect.stringContaining('Chưa xác nhận'));
  });

  it('BUG-005 không cắt mật khẩu dán quá dài, báo lỗi và không gửi', () => {
    const {el, inputs, fill, submit} = setup();
    const value = 'x'.repeat(1024);
    expect(inputs.map(x => x.maxLength)).toEqual([-1, -1, -1]);
    for (const values of [[value + 'y', 'a', 'a'], ['a', value + 'y', value + 'y'], ['a', value, value + 'y']]) {
      fill(...values);
      submit();
      expect(el.querySelector('[role=alert]')?.textContent).toBe('Mỗi trường tối đa 1.024 ký tự.');
      requests.expectNone(path);
    }
    fill('a', value, value);
    submit();
    expect(requests.expectOne(path).request.body.newPassword.length).toBe(1024);
  });

  it('BUG-005 báo riêng khi xung đột và yêu cầu đăng nhập lại', () => {
    const {inputs, fill, submit} = setup();
    const value = crypto.randomUUID();
    fill(crypto.randomUUID(), value, value);
    submit();
    requests.expectOne(path).flush({code:'password_conflict'}, {status:409,statusText:'Conflict'});
    expect(end).toHaveBeenCalledExactlyOnceWith(false, expect.stringContaining('Mật khẩu chưa được đổi'));
    expect(inputs.every(x => !x.value)).toBe(true);
  });
});
