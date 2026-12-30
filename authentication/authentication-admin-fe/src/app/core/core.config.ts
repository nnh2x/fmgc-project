import { EnvironmentProviders, makeEnvironmentProviders } from '@angular/core';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { authInterceptor } from './interceptors/auth.interceptor';
import { errorInterceptor } from './interceptors/error.interceptor';
import { apiBaseInterceptor } from './interceptors/api-base.interceptor';

/**
 * Core providers: HTTP + interceptors.
 * Import via provideCore() in app.config.ts
 */
export function provideCore(): EnvironmentProviders {
  return makeEnvironmentProviders([
    provideHttpClient(
      withInterceptors([apiBaseInterceptor, authInterceptor, errorInterceptor])
    ),
  ]);
}
