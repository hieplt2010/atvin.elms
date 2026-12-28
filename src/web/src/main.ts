import { Component } from '@angular/core';
import { bootstrapApplication } from '@angular/platform-browser';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideRouter, RouterOutlet } from '@angular/router';
import { sessionInterceptor } from './app/session';
import { routes } from './app/routes';

@Component({
  selector: 'elms-root',
  imports: [RouterOutlet],
  template: '<router-outlet/>',
})
class App {}

bootstrapApplication(App, {
  providers: [provideHttpClient(withInterceptors([sessionInterceptor])), provideRouter(routes)],
});
