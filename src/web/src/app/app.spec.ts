import {TestBed} from '@angular/core/testing';
import {provideHttpClient, HttpClient, withInterceptors} from '@angular/common/http';
import {provideHttpClientTesting, HttpTestingController} from '@angular/common/http/testing';
import {provideRouter} from '@angular/router';
import {RouterTestingHarness} from '@angular/router/testing';
import {Session, api, sessionInterceptor} from './session';
import {Login} from './login';
import {Branches, problem} from './branches';
import {routes} from './routes';

describe('ELMS-010A', () => {
  let http: HttpTestingController;
  beforeEach(() => {
    TestBed.configureTestingModule({providers: [
      provideRouter(routes), provideHttpClient(withInterceptors([sessionInterceptor])),
      provideHttpClientTesting(),
    ]});
    http = TestBed.inject(HttpTestingController);
  });
  afterEach(() => http.verify());

  it('từ chối vào thẳng chi tiết khi chưa xác thực', async () => {
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl('/branches/123', Login);
    expect(harness.routeNativeElement?.querySelector('h2')?.textContent).toBe('Đăng nhập');
  });

  it('không gửi biểu mẫu trống', () => {
    const fixture = TestBed.createComponent(Login);
    fixture.detectChanges();
    fixture.componentInstance.submit();
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('Vui lòng nhập tên đăng nhập.');
    expect(fixture.nativeElement.textContent).toContain('Vui lòng nhập mật khẩu.');
  });

  it('không đính kèm xác thực cho địa chỉ ngoài API', () => {
    const session = TestBed.inject(Session);
    vi.spyOn(session, 'token').mockImplementation(() => crypto.randomUUID());
    TestBed.inject(HttpClient).get('https://example.invalid/api/v1').subscribe();
    const req = http.expectOne('https://example.invalid/api/v1');
    expect(req.request.headers.has('Authorization')).toBe(false);
    req.flush({});
  });

  it('lọc bằng API, dọn dữ liệu cũ, xử lý rỗng, lỗi mạng và từ chối', () => {
    const fixture = TestBed.createComponent(Branches);
    const el: HTMLElement = fixture.nativeElement;
    fixture.detectChanges();
    const first = http.expectOne(r => r.url === api + '/branches');
    expect(first.request.params.get('page')).toBe('1');
    first.flush({totalCount:1, totalPages:1, items:[{id:'123',name:'Văn phòng',code:'T'}], page:1});
    fixture.detectChanges();
    expect(el.querySelector('tbody')?.textContent).toContain('Văn phòng');
    const input = el.querySelector('input')!;
    input.value = '  t  ';
    input.dispatchEvent(new Event('input'));
    fixture.componentInstance.search();
    fixture.detectChanges();
    expect(el.textContent).not.toContain('Văn phòng');
    http.expectOne(r => r.params.get('search') === 't').flush({items:[],totalCount:0});
    fixture.detectChanges();
    expect(el.textContent).toContain('Không có chi nhánh phù hợp.');
    fixture.componentInstance.retry();
    http.expectOne(r => r.url === api + '/branches').error(new ProgressEvent('error'));
    fixture.detectChanges();
    expect(el.textContent).toContain('Thử lại');
    fixture.componentInstance.retry();
    http.expectOne(r => r.url === api + '/branches').flush({}, {status:403, statusText:'Forbidden'});
    fixture.detectChanges();
    expect(el.textContent).toContain(problem(403).error);
    expect(el.textContent).not.toContain('Văn phòng');
  });
});
