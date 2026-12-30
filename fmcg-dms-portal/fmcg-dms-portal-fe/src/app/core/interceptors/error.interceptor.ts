import { HttpInterceptorFn } from '@angular/common/http';

/**
 * Kept for backward-compatible import chain.
 * API success/error toasts are handled by `apiNotifyInterceptor`.
 */
export const errorInterceptor: HttpInterceptorFn = (req, next) => next(req);
