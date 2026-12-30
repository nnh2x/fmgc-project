import { inject } from '@angular/core';
import { signalStore, withState, withMethods, patchState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { Observable, pipe, switchMap, tap, catchError, of } from 'rxjs';
import { map } from 'rxjs/operators';

import { RoleService } from '../services/role.service';
import { Role } from '../models/role.model';
import {
  FilterFieldConfig,
  FilterValues,
  emptyFilterValues,
} from '@shared/components';

export const ROLE_FILTER_FIELDS: FilterFieldConfig[] = [
  {
    key: 'scope',
    label: 'Phạm vi',
    type: 'select',
    placeholder: 'Tất cả',
    options: [
      { label: 'System', value: 'System' },
      { label: 'Tenant', value: 'Tenant' },
    ],
  },
  {
    key: 'isSystem',
    label: 'Loại',
    type: 'select',
    placeholder: 'Tất cả',
    options: [
      { label: 'Hệ thống', value: 'true' },
      { label: 'Tuỳ chỉnh', value: 'false' },
    ],
  },
];

interface RoleState {
  roles: Role[];
  /** Full list from API — source for client filter until BE supports query */
  allRoles: Role[];
  selectedRole: Role | null;
  searchKeyword: string;
  filters: FilterValues;
  loading: boolean;
  submitting: boolean;
  error: string | null;
}

const initialFilters = emptyFilterValues(ROLE_FILTER_FIELDS);

const initialState: RoleState = {
  roles: [],
  allRoles: [],
  selectedRole: null,
  searchKeyword: '',
  filters: initialFilters,
  loading: false,
  submitting: false,
  error: null,
};

function applyLocalFilters(
  roles: Role[],
  search: string,
  filters: FilterValues
): Role[] {
  const q = search.trim().toLowerCase();
  const scope = (filters['scope'] as string | null) || null;
  const isSystemRaw = filters['isSystem'];
  const isSystem =
    isSystemRaw === true || isSystemRaw === 'true'
      ? true
      : isSystemRaw === false || isSystemRaw === 'false'
        ? false
        : null;

  return roles.filter((r) => {
    if (q) {
      const hay = `${r.name} ${r.code} ${r.description ?? ''} ${r.scope ?? ''}`.toLowerCase();
      if (!hay.includes(q)) return false;
    }
    if (scope && (r.scope ?? '') !== scope) return false;
    if (isSystem === true && !r.isSystem) return false;
    if (isSystem === false && r.isSystem) return false;
    return true;
  });
}

export const RoleStore = signalStore(
  { providedIn: 'root' },
  withState<RoleState>(initialState),
  withMethods((store, roleService = inject(RoleService)) => ({
    loadRoles: rxMethod<void>(
      pipe(
        tap(() => patchState(store, { loading: true, error: null })),
        switchMap(() =>
          roleService.getRoles().pipe(
            tap((roles) => {
              const filtered = applyLocalFilters(
                roles,
                store.searchKeyword(),
                store.filters()
              );
              patchState(store, {
                allRoles: roles,
                roles: filtered,
                loading: false,
                error: null,
              });
            }),
            catchError((err: Error) => {
              patchState(store, {
                loading: false,
                error: err?.message || 'Tải danh sách vai trò thất bại',
              });
              return of([]);
            }),
            map(() => void 0)
          )
        )
      )
    ),

    /** Search — re-filter from cached API list + optional reload */
    searchRoles: rxMethod<string>(
      pipe(
        tap((value) => {
          const keyword = typeof value === 'string' ? value.trim() : '';
          const filtered = applyLocalFilters(
            store.allRoles(),
            keyword,
            store.filters()
          );
          patchState(store, {
            searchKeyword: keyword,
            roles: filtered,
          });
        }),
        map(() => void 0)
      )
    ),

    applyFilters: rxMethod<FilterValues>(
      pipe(
        tap((filters) => {
          const filtered = applyLocalFilters(
            store.allRoles(),
            store.searchKeyword(),
            filters
          );
          patchState(store, {
            filters: { ...filters },
            roles: filtered,
          });
        }),
        map(() => void 0)
      )
    ),

    /** Create role then optionally sync permissions. Returns created role or null. */
    createRole(input: {
      name: string;
      description?: string | null;
      permissionCodes?: string[];
    }): Observable<Role | null> {
      patchState(store, { submitting: true, error: null });
      return roleService.createRole({ name: input.name, description: input.description ?? undefined }).pipe(
        switchMap((created) => {
          const codes = input.permissionCodes ?? [];
          const afterPerms$ = codes.length
            ? roleService.assignPermissions(created.id, codes).pipe(map(() => created))
            : of(created);
          return afterPerms$.pipe(
            switchMap((role) =>
              roleService.getRole(role.id).pipe(
                catchError(() => of(role))
              )
            ),
            tap((finalRole) => {
              const all = [...store.allRoles(), finalRole];
              patchState(store, {
                allRoles: all,
                roles: applyLocalFilters(all, store.searchKeyword(), store.filters()),
                submitting: false,
                error: null,
              });
            })
          );
        }),
        catchError((err: Error) => {
          patchState(store, {
            submitting: false,
            error: err?.message || 'Tạo vai trò thất bại',
          });
          return of(null);
        })
      );
    },

    /** Update name/description + replace permission set. */
    updateRole(input: {
      id: string;
      name: string;
      description?: string | null;
      permissionCodes?: string[];
      /** Keep list fields when API getRole fails */
      previous?: Role;
    }): Observable<Role | null> {
      patchState(store, { submitting: true, error: null });
      const base: Role = {
        ...(input.previous ?? {
          id: input.id,
          name: input.name,
          code: input.name,
          createdAt: new Date().toISOString(),
          updatedAt: new Date().toISOString(),
          status: 'active' as const,
        }),
        id: input.id,
        name: input.name,
        description: input.description ?? undefined,
      };

      return roleService.updateRole(base).pipe(
        switchMap((updated) => {
          const codes = input.permissionCodes;
          if (codes === undefined) return of(updated);
          return roleService.assignPermissions(updated.id, codes).pipe(
            switchMap(() =>
              roleService.getRole(updated.id).pipe(catchError(() => of({ ...updated, permissions: codes })))
            )
          );
        }),
        tap((finalRole) => {
          const all = store.allRoles().map((r) => (r.id === finalRole.id ? finalRole : r));
          patchState(store, {
            allRoles: all,
            roles: applyLocalFilters(all, store.searchKeyword(), store.filters()),
            selectedRole: finalRole,
            submitting: false,
            error: null,
          });
        }),
        catchError((err: Error) => {
          patchState(store, {
            submitting: false,
            error: err?.message || 'Cập nhật vai trò thất bại',
          });
          return of(null);
        })
      );
    },

    deleteRole: rxMethod<string>(
      pipe(
        tap(() => patchState(store, { submitting: true, error: null })),
        switchMap((id) =>
          roleService.deleteRole(id).pipe(
            tap(() => {
              const all = store.allRoles().filter((r) => r.id !== id);
              patchState(store, {
                allRoles: all,
                roles: applyLocalFilters(all, store.searchKeyword(), store.filters()),
                submitting: false,
              });
            }),
            catchError((err: Error) => {
              patchState(store, {
                submitting: false,
                error: err?.message || 'Xóa vai trò thất bại',
              });
              return of(null);
            }),
            map(() => void 0)
          )
        )
      )
    ),

    selectRole(role: Role | null): void {
      patchState(store, { selectedRole: role });
    },

    clearError(): void {
      patchState(store, { error: null });
    },
  }))
);

export type RoleStoreInstance = InstanceType<typeof RoleStore>;
