import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse } from '../../../core/models/api-response.model';
import {
  LoginApiData,
  LoginRequest,
  mapUserMe,
  TenantSummary,
  User,
} from '../models/auth.model';

export interface LoginResult {
  user: User;
  token: string;
  tenants: TenantSummary[];
  selectedTenantId: string | null;
  requiresMfa: boolean;
  mfaToken: string | null;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);

  login(payload: LoginRequest): Observable<LoginResult> {
    return this.http
      .post<ApiResponse<LoginApiData>>(
        '/auth/login',
        {
          email: payload.username.trim(),
          password: payload.password,
          tenantId: payload.tenantId ?? null,
        },
        { withCredentials: true }
      )
      .pipe(map((res) => this.toLoginResult(res)));
  }

  me(): Observable<User> {
    return this.http
      .get<ApiResponse<NonNullable<LoginApiData['user']>>>('/auth/me', {
        withCredentials: true,
      })
      .pipe(
        map((res) => {
          if (!res.success || !res.data) {
            throw new Error(res.message || 'Không lấy được thông tin người dùng');
          }
          return mapUserMe(res.data);
        })
      );
  }

  logout(): Observable<void> {
    return this.http
      .post<ApiResponse<unknown>>('/auth/logout', {}, { withCredentials: true })
      .pipe(map(() => void 0));
  }

  getTenants(): Observable<TenantSummary[]> {
    return this.http
      .get<ApiResponse<TenantSummary[]>>('/auth/tenants', { withCredentials: true })
      .pipe(map((res) => res.data ?? []));
  }

  switchTenant(tenantId: string): Observable<string> {
    return this.http
      .post<ApiResponse<{ accessToken: string }>>(
        '/auth/switch-tenant',
        { tenantId },
        { withCredentials: true }
      )
      .pipe(
        map((res) => {
          if (!res.success || !res.data?.accessToken) {
            throw new Error(res.message || 'Chuyển tenant thất bại');
          }
          return res.data.accessToken;
        })
      );
  }

  verifyMfa(mfaToken: string, code: string, rememberDevice = false): Observable<LoginResult> {
    return this.http
      .post<ApiResponse<LoginApiData>>(
        '/auth/mfa/verify',
        { mfaToken, code, rememberDevice },
        { withCredentials: true }
      )
      .pipe(map((res) => this.toLoginResult(res)));
  }

  forgotPassword(email: string): Observable<void> {
    return this.http
      .post<ApiResponse<unknown>>(
        '/auth/forgot-password',
        { email },
        { withCredentials: true }
      )
      .pipe(map(() => void 0));
  }

  private toLoginResult(res: ApiResponse<LoginApiData>): LoginResult {
    if (!res.success || !res.data) {
      throw new Error(res.message || 'Đăng nhập thất bại');
    }

    const data = res.data;
    if (data.requiresMfa) {
      return {
        user: {
          id: '',
          username: '',
          email: '',
          roles: [],
        },
        token: '',
        tenants: data.tenants ?? [],
        selectedTenantId: data.selectedTenantId ?? null,
        requiresMfa: true,
        mfaToken: data.mfaToken ?? null,
      };
    }

    if (!data.tokens?.accessToken || !data.user) {
      throw new Error(res.message || 'Phản hồi đăng nhập không hợp lệ');
    }

    return {
      user: mapUserMe(data.user),
      token: data.tokens.accessToken,
      tenants: data.tenants ?? [],
      selectedTenantId: data.selectedTenantId ?? data.user.tenantId ?? null,
      requiresMfa: false,
      mfaToken: null,
    };
  }
}
