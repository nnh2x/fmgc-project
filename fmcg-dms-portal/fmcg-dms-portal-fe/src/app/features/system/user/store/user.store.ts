import { inject } from '@angular/core';
import { signalStore, withState, withMethods, patchState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { pipe, switchMap, tap, catchError, of, Observable, exhaustMap } from 'rxjs';
import { map } from 'rxjs/operators';
import { HttpErrorResponse } from '@angular/common/http';
import { UserService } from '../services/user.service';
import {
  AdminUser,
  CreateAdminUserRequest,
  SetUserRolesRequest,
  UpdateAdminUserRequest,
  UserAccess,
} from '../models/user.model';
import {
  FilterFieldConfig,
  FilterValues,
  emptyFilterValues,
} from '@shared/components';

export const USER_FILTER_FIELDS: FilterFieldConfig[] = [
  {
    key: 'status',
    label: 'Trạng thái',
    type: 'status',
    placeholder: 'Tất cả trạng thái',
    options: [
      { label: 'Active', value: 'Active' },
      { label: 'Suspended', value: 'Suspended' },
      { label: 'Inactive', value: 'Inactive' },
      { label: 'Locked', value: 'Locked' },
      { label: 'Pending', value: 'Pending' },
    ],
  },
  {
    key: 'emailConfirmed',
    label: 'Email xác thực',
    type: 'select',
    placeholder: 'Tất cả',
    options: [
      { label: 'Đã xác thực', value: 'true' },
      { label: 'Chưa xác thực', value: 'false' },
    ],
  },
];

interface UserState {
  users: AdminUser[];
  total: number;
  page: number;
  pageSize: number;
  searchKeyword: string;
  filters: FilterValues;
  loading: boolean;
  submitting: boolean;
  error: string | null;
  lastSuccessAt: number | null;
}

const initialFilters = emptyFilterValues(USER_FILTER_FIELDS);

const initialState: UserState = {
  users: [],
  total: 0,
  page: 1,
  pageSize: 20,
  searchKeyword: '',
  filters: initialFilters,
  loading: false,
  submitting: false,
  error: null,
  lastSuccessAt: null,
};

function errMsg(err: unknown, fallback: string): string {
  if (err instanceof HttpErrorResponse) {
    return (err.error as { message?: string })?.message || err.message || fallback;
  }
  if (err instanceof Error) return err.message;
  return fallback;
}

function parseEmailConfirmed(value: unknown): boolean | null {
  if (value === true || value === 'true') return true;
  if (value === false || value === 'false') return false;
  return null;
}

export const UserStore = signalStore(
  { providedIn: 'root' },
  withState(initialState),
  withMethods((store, userService = inject(UserService)) => {
    const buildQuery = () => {
      const filters = store.filters();
      const status = (filters['status'] as string | null) || null;
      return {
        page: store.page(),
        pageSize: store.pageSize(),
        search: store.searchKeyword() || null,
        status,
        emailConfirmed: parseEmailConfirmed(filters['emailConfirmed']),
      };
    };

    const fetchUsers = (): Observable<void> => {
      patchState(store, { loading: true, error: null });
      return userService.list(buildQuery()).pipe(
        tap((result) =>
          patchState(store, {
            users: result.items,
            total: result.totalCount,
            page: result.page || store.page(),
            pageSize: result.pageSize || store.pageSize(),
            loading: false,
            error: null,
          })
        ),
        catchError((err: unknown) => {
          patchState(store, {
            loading: false,
            error: errMsg(err, 'Tải danh sách tài khoản thất bại'),
          });
          return of(null);
        }),
        map(() => void 0)
      );
    };

    return {
      clearError(): void {
        patchState(store, { error: null });
      },

      /** Primary loader — always hits API with current search/filter/page */
      loadUsers: rxMethod<void>(
        pipe(
          exhaustMap(() => fetchUsers())
        )
      ),

      /** Toolbar search → API */
      searchUsers: rxMethod<string>(
        pipe(
          tap((value) =>
            patchState(store, {
              searchKeyword: typeof value === 'string' ? value.trim() : '',
              page: 1,
            })
          ),
          switchMap(() => fetchUsers())
        )
      ),

      /** Filter apply/reset → API */
      applyFilters: rxMethod<FilterValues>(
        pipe(
          tap((filters) => patchState(store, { filters: { ...filters }, page: 1 })),
          switchMap(() => fetchUsers())
        )
      ),

      /** Pagination → API */
      changePage: rxMethod<{ pageIndex: number; pageSize: number }>(
        pipe(
          tap(({ pageIndex, pageSize }) =>
            patchState(store, { page: pageIndex, pageSize })
          ),
          switchMap(() => fetchUsers())
        )
      ),

      createUser(payload: CreateAdminUserRequest): Observable<AdminUser | null> {
        patchState(store, { submitting: true, error: null });
        return userService.create(payload).pipe(
          switchMap((created) =>
            fetchUsers().pipe(
              tap(() =>
                patchState(store, {
                  submitting: false,
                  lastSuccessAt: Date.now(),
                })
              ),
              map(() => created)
            )
          ),
          catchError((err: unknown) => {
            patchState(store, {
              submitting: false,
              error: errMsg(err, 'Tạo tài khoản thất bại'),
            });
            return of(null);
          })
        );
      },

      updateUser(id: string, payload: UpdateAdminUserRequest): Observable<AdminUser | null> {
        patchState(store, { submitting: true, error: null });
        return userService.update(id, payload).pipe(
          switchMap((updated) =>
            fetchUsers().pipe(
              tap(() =>
                patchState(store, {
                  submitting: false,
                  lastSuccessAt: Date.now(),
                })
              ),
              map(() => updated)
            )
          ),
          catchError((err: unknown) => {
            patchState(store, {
              submitting: false,
              error: errMsg(err, 'Cập nhật tài khoản thất bại'),
            });
            return of(null);
          })
        );
      },

      /** Gán / thay thế vai trò (RBAC) trong tenant */
      setUserRoles(
        id: string,
        payload: SetUserRolesRequest
      ): Observable<UserAccess | null> {
        patchState(store, { submitting: true, error: null });
        return userService.setRoles(id, payload).pipe(
          switchMap((access) =>
            fetchUsers().pipe(
              tap(() =>
                patchState(store, {
                  submitting: false,
                  lastSuccessAt: Date.now(),
                })
              ),
              map(() => access)
            )
          ),
          catchError((err: unknown) => {
            patchState(store, {
              submitting: false,
              error: errMsg(err, 'Cập nhật phân quyền thất bại'),
            });
            return of(null);
          })
        );
      },

      getUserAccess(id: string, tenantId?: string | null): Observable<UserAccess | null> {
        return userService.getAccess(id, tenantId).pipe(
          catchError((err: unknown) => {
            patchState(store, {
              error: errMsg(err, 'Không tải được phân quyền'),
            });
            return of(null);
          })
        );
      },

      updateStatus: rxMethod<{ id: string; status: string }>(
        pipe(
          tap(() => patchState(store, { submitting: true, error: null })),
          switchMap(({ id, status }) =>
            userService.updateStatus(id, status).pipe(
              switchMap(() =>
                fetchUsers().pipe(
                  tap(() =>
                    patchState(store, {
                      submitting: false,
                      lastSuccessAt: Date.now(),
                    })
                  )
                )
              ),
              catchError((err: unknown) => {
                patchState(store, {
                  submitting: false,
                  error: errMsg(err, 'Cập nhật trạng thái thất bại'),
                });
                return of(null);
              }),
              map(() => void 0)
            )
          )
        )
      ),
    };
  })
);

export type UserStoreInstance = InstanceType<typeof UserStore>;
