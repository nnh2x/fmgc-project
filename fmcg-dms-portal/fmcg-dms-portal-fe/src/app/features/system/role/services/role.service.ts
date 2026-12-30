import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse } from '../../../../core/models/api-response.model';
import {
  mapPermissionDto,
  mapRoleDto,
  Permission,
  PermissionApiDto,
  Role,
  RoleApiDto,
} from '../models/role.model';
import { AuthStore } from '../../../auth/store/auth.store';

@Injectable({ providedIn: 'root' })
export class RoleService {
  private readonly http = inject(HttpClient);
  private readonly authStore = inject(AuthStore);

  getRoles(): Observable<Role[]> {
    let params = new HttpParams();
    const tenantId = this.authStore.selectedTenantId() || this.authStore.user()?.tenantId;
    if (tenantId) {
      params = params.set('tenantId', tenantId);
    }

    return this.http
      .get<ApiResponse<RoleApiDto[]>>('/roles', { params, withCredentials: true })
      .pipe(
        map((res) => {
          if (!res.success) {
            throw new Error(res.message || 'Không tải được danh sách vai trò');
          }
          return (res.data ?? []).map(mapRoleDto);
        })
      );
  }

  getRole(id: string): Observable<Role> {
    return this.http
      .get<ApiResponse<RoleApiDto>>(`/roles/${id}`, { withCredentials: true })
      .pipe(
        map((res) => {
          if (!res.success || !res.data) {
            throw new Error(res.message || 'Không tải được chi tiết vai trò');
          }
          return mapRoleDto(res.data);
        })
      );
  }

  getPermissions(): Observable<Permission[]> {
    return this.http
      .get<ApiResponse<PermissionApiDto[]>>('/permissions', { withCredentials: true })
      .pipe(
        map((res) => {
          if (!res.success) {
            throw new Error(res.message || 'Không tải được permission catalog');
          }
          return (res.data ?? []).map(mapPermissionDto);
        })
      );
  }

  assignPermissions(roleId: string, permissionCodes: string[]): Observable<void> {
    return this.http
      .post<ApiResponse<unknown>>(
        `/roles/${roleId}/permissions`,
        { permissionCodes },
        { withCredentials: true }
      )
      .pipe(
        map((res) => {
          if (!res.success) {
            throw new Error(res.message || 'Gán permission thất bại');
          }
        })
      );
  }

  createRole(role: Partial<Role>): Observable<Role> {
    const tenantId =
      role.tenantId || this.authStore.selectedTenantId() || this.authStore.user()?.tenantId || null;

    return this.http
      .post<ApiResponse<RoleApiDto>>(
        '/roles',
        {
          name: role.name,
          description: role.description ?? null,
          tenantId,
        },
        { withCredentials: true }
      )
      .pipe(
        map((res) => {
          if (!res.success || !res.data) {
            throw new Error(res.message || 'Tạo vai trò thất bại');
          }
          return mapRoleDto(res.data);
        })
      );
  }

  updateRole(role: Role): Observable<Role> {
    return this.http
      .put<ApiResponse<RoleApiDto>>(
        `/roles/${role.id}`,
        {
          name: role.name,
          description: role.description ?? null,
        },
        { withCredentials: true }
      )
      .pipe(
        map((res) => {
          if (!res.success || !res.data) {
            throw new Error(res.message || 'Cập nhật vai trò thất bại');
          }
          return mapRoleDto(res.data);
        })
      );
  }

  deleteRole(id: string): Observable<string> {
    return this.http
      .delete<ApiResponse<unknown>>(`/roles/${id}`, { withCredentials: true })
      .pipe(
        map((res) => {
          if (!res.success) {
            throw new Error(res.message || 'Xóa vai trò thất bại');
          }
          return id;
        })
      );
  }
}
