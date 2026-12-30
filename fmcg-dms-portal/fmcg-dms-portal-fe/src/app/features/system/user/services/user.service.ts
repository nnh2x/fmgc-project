import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { AuthStore } from '../../../auth/store/auth.store';
import {
  AdminUser,
  CreateAdminUserRequest,
  mapUserAccessDto,
  mapUserDto,
  SetUserRolesRequest,
  UpdateAdminUserRequest,
  UserAccess,
  UserAccessApiDto,
  UserApiDto,
} from '../models/user.model';

export interface UserListQuery {
  page?: number;
  pageSize?: number;
  search?: string | null;
  status?: string | null;
  emailConfirmed?: boolean | null;
  tenantId?: string | null;
}

@Injectable({ providedIn: 'root' })
export class UserService {
  private readonly http = inject(HttpClient);
  private readonly authStore = inject(AuthStore);

  private currentTenantId(): string | null {
    return this.authStore.selectedTenantId() || this.authStore.user()?.tenantId || null;
  }

  list(query: UserListQuery = {}): Observable<PagedResult<AdminUser>> {
    let params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));

    const search = query.search?.trim();
    if (search) {
      params = params.set('search', search);
    }
    if (query.status?.trim()) {
      params = params.set('status', query.status.trim());
    }
    if (query.emailConfirmed === true || query.emailConfirmed === false) {
      params = params.set('emailConfirmed', String(query.emailConfirmed));
    }

    const tenantId = query.tenantId ?? this.currentTenantId();
    if (tenantId) {
      params = params.set('tenantId', tenantId);
    }

    return this.http
      .get<ApiResponse<PagedResult<UserApiDto>>>('/users', {
        params,
        withCredentials: true,
      })
      .pipe(
        map((res) => {
          if (!res.success || !res.data) {
            throw new Error(res.message || 'Không tải được danh sách tài khoản');
          }
          return {
            ...res.data,
            items: (res.data.items ?? []).map(mapUserDto),
          };
        })
      );
  }

  getAccess(userId: string, tenantId?: string | null): Observable<UserAccess> {
    let params = new HttpParams();
    const tid = tenantId ?? this.currentTenantId();
    if (tid) {
      params = params.set('tenantId', tid);
    }

    return this.http
      .get<ApiResponse<UserAccessApiDto>>(`/users/${userId}/access`, {
        params,
        withCredentials: true,
      })
      .pipe(
        map((res) => {
          if (!res.success || !res.data) {
            throw new Error(res.message || 'Không tải được phân quyền');
          }
          return mapUserAccessDto(res.data);
        })
      );
  }

  create(payload: CreateAdminUserRequest): Observable<AdminUser> {
    return this.http
      .post<ApiResponse<UserApiDto>>('/users', payload, { withCredentials: true })
      .pipe(
        map((res) => {
          if (!res.success || !res.data) {
            throw new Error(res.message || 'Tạo tài khoản thất bại');
          }
          return mapUserDto(res.data);
        })
      );
  }

  update(id: string, payload: UpdateAdminUserRequest): Observable<AdminUser> {
    return this.http
      .put<ApiResponse<UserApiDto>>(`/users/${id}`, payload, { withCredentials: true })
      .pipe(
        map((res) => {
          if (!res.success || !res.data) {
            throw new Error(res.message || 'Cập nhật tài khoản thất bại');
          }
          return mapUserDto(res.data);
        })
      );
  }

  setRoles(id: string, payload: SetUserRolesRequest): Observable<UserAccess> {
    return this.http
      .put<ApiResponse<UserAccessApiDto>>(`/users/${id}/roles`, payload, {
        withCredentials: true,
      })
      .pipe(
        map((res) => {
          if (!res.success || !res.data) {
            throw new Error(res.message || 'Cập nhật phân quyền thất bại');
          }
          return mapUserAccessDto(res.data);
        })
      );
  }

  updateStatus(id: string, status: string): Observable<AdminUser> {
    return this.http
      .patch<ApiResponse<UserApiDto>>(
        `/users/${id}/status`,
        { status },
        { withCredentials: true }
      )
      .pipe(
        map((res) => {
          if (!res.success || !res.data) {
            throw new Error(res.message || 'Cập nhật trạng thái thất bại');
          }
          return mapUserDto(res.data);
        })
      );
  }
}
