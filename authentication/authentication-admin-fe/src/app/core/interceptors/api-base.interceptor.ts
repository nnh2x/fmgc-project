import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { APP_CONFIG } from '../tokens/app-config.token';

export const apiBaseInterceptor: HttpInterceptorFn = (req, next) => {
  const config = inject(APP_CONFIG);

  if (/^https?:\/\//i.test(req.url)) {
    return next(req);
  }

  const base = config.apiBaseUrl.replace(/\/$/, '');
  const path = req.url.startsWith('/') ? req.url : `/${req.url}`;

  if (path.startsWith(`${base}/`) || path === base) {
    return next(req);
  }

  return next(
    req.clone({
      url: `${base}${path}`,
    })
  );
};
