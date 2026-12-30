import {
  HttpErrorResponse,
  HttpInterceptorFn,
  HttpResponse,
} from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, tap, throwError } from 'rxjs';
import { NotifyService } from '../services/notify.service';

/** Skip auto notify: headers.set('X-Skip-Notify', 'true') */
export const SKIP_NOTIFY_HEADER = 'X-Skip-Notify';
/** Custom success message: headers.set('X-Success-Message', '...') */
export const SUCCESS_MESSAGE_HEADER = 'X-Success-Message';
/** Force success toast even for GET */
export const FORCE_SUCCESS_NOTIFY_HEADER = 'X-Notify-Success';

const MUTE_SUCCESS_URLS = [
  /\/auth\/me$/i,
  /\/auth\/refresh$/i,
  /\/auth\/tenants$/i,
  /\/health$/i,
  /\/openapi/i,
];

function shouldMuteSuccess(url: string, method: string): boolean {
  if (method === 'GET' || method === 'HEAD' || method === 'OPTIONS') return true;
  return MUTE_SUCCESS_URLS.some((re) => re.test(url));
}

function defaultSuccessMessage(method: string, url: string): string {
  const path = url.replace(/^https?:\/\/[^/]+/i, '').split('?')[0];

  if (/\/auth\/login/i.test(path)) return 'Đăng nhập thành công';
  if (/\/auth\/logout/i.test(path)) return 'Đã đăng xuất';
  if (/\/auth\/forgot-password/i.test(path)) {
    return 'Nếu email tồn tại, hệ thống đã gửi hướng dẫn đặt lại mật khẩu';
  }

  if (/\/users/i.test(path)) {
    if (method === 'POST') return 'Tạo tài khoản thành công';
    if (method === 'PUT' || method === 'PATCH') return 'Cập nhật tài khoản thành công';
    if (method === 'DELETE') return 'Xóa tài khoản thành công';
  }

  if (/\/roles/i.test(path)) {
    if (method === 'POST') return 'Tạo vai trò thành công';
    if (method === 'PUT' || method === 'PATCH') return 'Cập nhật vai trò thành công';
    if (method === 'DELETE') return 'Xóa vai trò thành công';
  }

  if (/\/tenants/i.test(path)) {
    if (method === 'POST') return 'Tạo tenant thành công';
    if (method === 'PUT' || method === 'PATCH') return 'Cập nhật tenant thành công';
    if (method === 'DELETE') return 'Xóa tenant thành công';
  }

  switch (method) {
    case 'POST':
      return 'Tạo mới thành công';
    case 'PUT':
    case 'PATCH':
      return 'Cập nhật thành công';
    case 'DELETE':
      return 'Xóa thành công';
    default:
      return 'Thao tác thành công';
  }
}

function extractErrorMessage(error: HttpErrorResponse): string {
  const body = error.error as
    | { message?: string; errors?: Array<{ message?: string }> | Record<string, string[]> }
    | string
    | null;

  if (typeof body === 'string' && body.trim()) return body.trim();

  if (body && typeof body === 'object') {
    if (body.message?.trim()) return body.message.trim();

    if (Array.isArray(body.errors) && body.errors.length) {
      const first = body.errors.find((e) => e?.message)?.message;
      if (first) return first;
    }

    if (body.errors && !Array.isArray(body.errors)) {
      const vals = Object.values(body.errors).flat().filter(Boolean);
      if (vals.length) return String(vals[0]);
    }
  }

  switch (error.status) {
    case 0:
      return 'Không kết nối được máy chủ. Kiểm tra mạng hoặc API.';
    case 400:
      return 'Yêu cầu không hợp lệ';
    case 401:
      return 'Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.';
    case 403:
      return 'Bạn không có quyền thực hiện thao tác này';
    case 404:
      return 'Không tìm thấy dữ liệu';
    case 409:
      return 'Dữ liệu bị trùng hoặc xung đột';
    case 422:
      return 'Dữ liệu không hợp lệ';
    case 429:
      return 'Quá nhiều yêu cầu. Vui lòng thử lại sau.';
    case 500:
    case 502:
    case 503:
      return 'Lỗi máy chủ. Vui lòng thử lại sau.';
    default:
      return error.message || 'Đã xảy ra lỗi';
  }
}

/**
 * Global API notifications:
 * - Error → luôn toast (trừ X-Skip-Notify)
 * - Success → toast cho POST/PUT/PATCH/DELETE (và GET nếu X-Notify-Success)
 */
export const apiNotifyInterceptor: HttpInterceptorFn = (req, next) => {
  const notify = inject(NotifyService);
  const skip = req.headers.get(SKIP_NOTIFY_HEADER) === 'true';
  const customSuccess = req.headers.get(SUCCESS_MESSAGE_HEADER);
  const forceSuccess = req.headers.get(FORCE_SUCCESS_NOTIFY_HEADER) === 'true';

  // Strip custom headers before sending to API
  let cleanReq = req;
  if (req.headers.has(SKIP_NOTIFY_HEADER) || req.headers.has(SUCCESS_MESSAGE_HEADER) || req.headers.has(FORCE_SUCCESS_NOTIFY_HEADER)) {
    cleanReq = req.clone({
      headers: req.headers
        .delete(SKIP_NOTIFY_HEADER)
        .delete(SUCCESS_MESSAGE_HEADER)
        .delete(FORCE_SUCCESS_NOTIFY_HEADER),
    });
  }

  return next(cleanReq).pipe(
    tap((event) => {
      if (skip) return;
      if (!(event instanceof HttpResponse)) return;
      if (event.status < 200 || event.status >= 300) return;

      const method = cleanReq.method.toUpperCase();
      const url = cleanReq.url;

      if (!forceSuccess && shouldMuteSuccess(url, method)) return;

      const body = event.body as { success?: boolean; message?: string | null } | null;
      // Respect API envelope failure without HTTP error status
      if (body && body.success === false) {
        notify.error(body.message?.trim() || 'Thao tác thất bại');
        return;
      }

      const msg =
        customSuccess?.trim() ||
        body?.message?.trim() ||
        defaultSuccessMessage(method, url);

      notify.success(msg);
    }),
    catchError((error: unknown) => {
      if (!skip && error instanceof HttpErrorResponse) {
        notify.error(extractErrorMessage(error));
      }
      return throwError(() => error);
    })
  );
};
