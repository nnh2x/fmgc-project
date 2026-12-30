import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  OnInit,
  signal,
  TemplateRef,
  viewChild,
} from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzEmptyModule } from 'ng-zorro-antd/empty';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { forkJoin, of, startWith } from 'rxjs';
import { catchError, map } from 'rxjs/operators';

import {
  BaseButtonComponent,
  BaseDrawerComponent,
  BaseTableColumn,
  BaseTableComponent,
  BaseTagComponent,
  FilterApplyEvent,
  FilterFieldConfig,
  FilterResetEvent,
  PageContainerComponent,
  PageHeaderComponent,
  EntityDetailDrawerComponent,
} from '@shared/components';
import { USER_FILTER_FIELDS, UserStore } from '../../store/user.store';
import { AdminUser, UserAccess } from '../../models/user.model';
import { AuthStore } from '../../../../auth/store/auth.store';
import { RoleService } from '../../../role/services/role.service';
import { Role } from '../../../role/models/role.model';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

type DrawerMode = 'create' | 'edit' | 'roles';

@Component({
  selector: 'app-user-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    NzFormModule,
    NzInputModule,
    NzSelectModule,
    NzTagModule,
    NzSpinModule,
    NzEmptyModule,
    NzDividerModule,
    NzCheckboxModule,
    BaseTableComponent,
    BaseTagComponent,
    BaseButtonComponent,
    BaseDrawerComponent,
    PageContainerComponent,
    PageHeaderComponent,
    EntityDetailDrawerComponent,
  ],
  templateUrl: './user-list.component.html',
  styleUrl: './user-list.component.scss',
})
export class UserListComponent implements OnInit, AfterViewInit {
  private readonly userStore = inject(UserStore);
  private readonly authStore = inject(AuthStore);
  private readonly roleService = inject(RoleService);
  readonly rel = inject(RelationLookupService);

  readonly detailOpen = signal(false);
  readonly detailRow = signal<Record<string, unknown> | null>(null);
  detailTitle(): string {
    const r = this.detailRow();
    if (!r) return 'Chi tiết';
    const keys = ['orderNumber', 'fulfillmentNumber', 'shipmentNumber', 'returnNumber', 'claimNumber', 'documentNo', 'code', 'name', 'title', 'flagKey'];
    for (const k of keys) {
      if (r[k]) return `Chi tiết — ${r[k]}`;
    }
    return 'Chi tiết';
  }
  openDetail(row: unknown): void {
    void this.rel?.ensureLoaded?.();
    this.detailRow.set((row || {}) as Record<string, unknown>);
    this.detailOpen.set(true);
  }

  private readonly fb = inject(FormBuilder);
  private readonly message = inject(NzMessageService);

  private readonly statusTpl =
    viewChild.required<
      TemplateRef<{ $implicit: AdminUser; row: AdminUser; index: number; column: BaseTableColumn<AdminUser> }>
    >('statusTpl');
  private readonly rolesTpl =
    viewChild.required<
      TemplateRef<{ $implicit: AdminUser; row: AdminUser; index: number; column: BaseTableColumn<AdminUser> }>
    >('rolesTpl');
  private readonly actionTpl =
    viewChild.required<
      TemplateRef<{ $implicit: AdminUser; row: AdminUser; index: number; column: BaseTableColumn<AdminUser> }>
    >('actionTpl');

  readonly columns = signal<BaseTableColumn<AdminUser>[]>([]);
  readonly users = computed(() => this.userStore.users());
  readonly loading = computed(() => this.userStore.loading());
  readonly total = computed(() => this.userStore.total());
  readonly pageIndex = computed(() => this.userStore.page());
  readonly pageSize = computed(() => this.userStore.pageSize());
  readonly submitting = computed(() => this.userStore.submitting());
  readonly searchKeyword = computed(() => {
    const v = this.userStore.searchKeyword();
    return typeof v === 'string' ? v : '';
  });
  readonly filterFields: FilterFieldConfig[] = USER_FILTER_FIELDS;
  readonly filterValues = computed(() => this.userStore.filters());

  readonly drawerOpen = signal(false);
  readonly drawerMode = signal<DrawerMode>('create');
  readonly editingUser = signal<AdminUser | null>(null);
  readonly roles = signal<Role[]>([]);
  readonly rolesLoading = signal(false);
  readonly accessLoading = signal(false);
  readonly userAccess = signal<UserAccess | null>(null);

  readonly drawerTitle = computed(() => {
    switch (this.drawerMode()) {
      case 'create':
        return 'Thêm tài khoản';
      case 'roles':
        return 'Phân quyền tài khoản';
      default:
        return 'Cập nhật tài khoản';
    }
  });

  readonly drawerWidth = computed(() => (this.drawerMode() === 'roles' ? 560 : 480));

  readonly roleOptions = computed(() =>
    this.roles().map((r) => ({
      label: r.isSystem ? `${r.name} (hệ thống)` : r.name,
      value: r.id,
      permissions: r.permissions ?? [],
      description: r.description ?? '',
    }))
  );

  /** Quyền hiệu lực theo role đang chọn trong form */
  readonly selectedPermissionPreview = computed(() => {
    const selected = new Set(this.selectedRoleIds());
    const codes = new Set<string>();
    for (const r of this.roles()) {
      if (selected.has(r.id)) {
        for (const p of r.permissions ?? []) codes.add(p);
      }
    }
    // Fallback: permissions returned from access API for current assignment
    const access = this.userAccess();
    if (!codes.size && access?.permissions?.length) {
      return [...access.permissions].sort((a, b) => a.localeCompare(b));
    }
    return Array.from(codes).sort((a, b) => a.localeCompare(b));
  });

  readonly breadcrumbs = [
    { label: 'Trang chủ', link: '/home', icon: 'home' },
    { label: 'Hệ thống' },
    { label: 'Tài khoản' },
  ];

  readonly statusOptions = [
    { label: 'Active', value: 'Active' },
    { label: 'Suspended', value: 'Suspended' },
    { label: 'Inactive', value: 'Inactive' },
  ];

  readonly accountTypeOptions = [
    { label: 'Internal', value: 'Internal' },
    { label: 'Admin', value: 'Admin' },
    { label: 'Distributor', value: 'Distributor' },
    { label: 'Retailer', value: 'Retailer' },
    { label: 'Store', value: 'Store' },
    { label: 'Sales', value: 'Sales' },
    { label: 'Warehouse', value: 'Warehouse' },
    { label: 'Customer', value: 'Customer' },
    { label: 'Service', value: 'Service' },
  ];

  readonly form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: [''],
    firstName: [''],
    lastName: [''],
    displayName: [''],
    phoneNumber: [''],
    accountType: ['Internal'],
    sendInvitation: [false],
    forcePasswordChange: [true],
    status: ['Active'],
    newPassword: [''],
    roleIds: [[] as string[]],
  });

  /** Track role multi-select for permission preview */
  private readonly selectedRoleIds = toSignal(
    this.form.controls.roleIds.valueChanges.pipe(
      startWith(this.form.controls.roleIds.value),
      map((v) => (Array.isArray(v) ? v.filter(Boolean) : []))
    ),
    { initialValue: [] as string[] }
  );

  ngOnInit(): void {
    this.userStore.loadUsers();
    this.loadRoles();
  }

  private tenantId(): string | null {
    return this.authStore.selectedTenantId() || this.authStore.user()?.tenantId || null;
  }

  private loadRoles(): void {
    this.rolesLoading.set(true);
    this.roleService.getRoles().subscribe({
      next: (roles) => {
        this.roles.set(roles);
        this.rolesLoading.set(false);
      },
      error: () => {
        this.rolesLoading.set(false);
        this.message.warning('Không tải được danh sách vai trò');
      },
    });
  }

  private defaultRoleIds(): string[] {
    const list = this.roles();
    const preferred =
      list.find((r) => r.name.toLowerCase() === 'employee') ||
      list.find((r) => r.isDefault) ||
      list.find((r) => r.name.toLowerCase() === 'viewer') ||
      list[0];
    return preferred ? [preferred.id] : [];
  }

  ngAfterViewInit(): void {
    this.columns.set([
      {
        key: 'email',
        title: 'Email',
        dataIndex: 'email',
        sortable: true,
        width: 220,
        ellipsis: true,
      },
      {
        key: 'displayName',
        title: 'Họ tên',
        width: 150,
        ellipsis: true,
        render: (row) =>
          row.displayName || `${row.firstName ?? ''} ${row.lastName ?? ''}`.trim() || '—',
      },
      {
        key: 'roles',
        title: 'Vai trò',
        width: 200,
        cellTemplate: this.rolesTpl(),
      },
      {
        key: 'status',
        title: 'Trạng thái',
        width: 110,
        cellTemplate: this.statusTpl(),
      },
      {
        key: 'membershipCount',
        title: 'Tenant',
        dataIndex: 'membershipCount',
        width: 80,
        align: 'center',
      },
      {
        key: 'lastLoginAtUtc',
        title: 'Đăng nhập cuối',
        width: 160,
        render: (row) =>
          row.lastLoginAtUtc ? new Date(row.lastLoginAtUtc).toLocaleString('vi-VN') : '—',
      },
      {
        key: 'createdAtUtc',
        title: 'Ngày tạo',
        width: 160,
        render: (row) => new Date(row.createdAtUtc).toLocaleString('vi-VN'),
      },
      {
        key: 'actions',
        title: 'Hành động',
        width: 132,
        align: 'center',
        fixed: 'right',
        hideable: false,
        reorderable: false,
        cellTemplate: this.actionTpl(),
      },
    ]);
  }

  onRefresh(): void {
    this.userStore.loadUsers();
  }

  onSearchChange(value: string): void {
    this.userStore.searchUsers(typeof value === 'string' ? value : '');
  }

  onFilterApply(event: FilterApplyEvent): void {
    this.userStore.applyFilters(event.values);
  }

  onFilterReset(event: FilterResetEvent): void {
    this.userStore.applyFilters(event.values);
  }

  onPageChange(event: { pageIndex: number; pageSize: number }): void {
    this.userStore.changePage(event);
  }

  onPageSizeChange(pageSize: number): void {
    this.userStore.changePage({ pageIndex: 1, pageSize });
  }

  openCreate(): void {
    this.userStore.clearError();
    this.drawerMode.set('create');
    this.editingUser.set(null);
    this.userAccess.set(null);
    if (!this.roles().length) this.loadRoles();

    this.form.reset({
      email: '',
      password: '',
      firstName: '',
      lastName: '',
      displayName: '',
      phoneNumber: '',
      accountType: 'Internal',
      sendInvitation: false,
      forcePasswordChange: true,
      status: 'Active',
      newPassword: '',
      roleIds: this.defaultRoleIds(),
    });
    this.form.controls.email.enable();
    this.form.controls.password.setValidators([Validators.minLength(12)]);
    this.form.controls.password.updateValueAndValidity();
    this.form.controls.roleIds.setValidators([Validators.required]);
    this.form.controls.roleIds.updateValueAndValidity();
    this.form.controls.newPassword.clearValidators();
    this.form.controls.newPassword.updateValueAndValidity();
    this.drawerOpen.set(true);
  }

  openEdit(row: AdminUser): void {
    this.userStore.clearError();
    this.drawerMode.set('edit');
    this.editingUser.set(row);
    this.userAccess.set(null);
    if (!this.roles().length) this.loadRoles();

    const roleIds = (row.roles ?? []).map((r) => r.id);
    this.form.reset({
      email: row.email,
      password: '',
      firstName: row.firstName ?? '',
      lastName: row.lastName ?? '',
      displayName: row.displayName ?? '',
      phoneNumber: row.phoneNumber ?? '',
      status: row.status || 'Active',
      newPassword: '',
      roleIds,
    });
    this.form.controls.email.disable();
    this.form.controls.password.clearValidators();
    this.form.controls.password.updateValueAndValidity();
    this.form.controls.roleIds.setValidators([Validators.required]);
    this.form.controls.roleIds.updateValueAndValidity();
    this.form.controls.newPassword.clearValidators();
    this.form.controls.newPassword.updateValueAndValidity();

    // Load full access (roles + permissions) if list roles empty
    this.loadAccessFor(row.id, (access) => {
      if (access?.roles?.length) {
        this.form.controls.roleIds.setValue(access.roles.map((r) => r.id));
      }
    });

    this.drawerOpen.set(true);
  }

  openRoles(row: AdminUser): void {
    this.userStore.clearError();
    this.drawerMode.set('roles');
    this.editingUser.set(row);
    if (!this.roles().length) this.loadRoles();

    this.form.reset({
      email: row.email,
      password: '',
      firstName: '',
      lastName: '',
      displayName: '',
      phoneNumber: '',
      status: row.status || 'Active',
      newPassword: '',
      roleIds: (row.roles ?? []).map((r) => r.id),
    });
    this.form.controls.roleIds.setValidators([Validators.required]);
    this.form.controls.roleIds.updateValueAndValidity();

    this.loadAccessFor(row.id, (access) => {
      if (access?.roles) {
        this.form.controls.roleIds.setValue(access.roles.map((r) => r.id));
      }
    });

    this.drawerOpen.set(true);
  }

  private loadAccessFor(userId: string, onDone?: (access: UserAccess | null) => void): void {
    const tenantId = this.tenantId();
    if (!tenantId) {
      onDone?.(null);
      return;
    }
    this.accessLoading.set(true);
    this.userStore.getUserAccess(userId, tenantId).subscribe((access) => {
      this.userAccess.set(access);
      this.accessLoading.set(false);
      onDone?.(access);
    });
  }

  closeDrawer(): void {
    this.drawerOpen.set(false);
    this.editingUser.set(null);
    this.userAccess.set(null);
  }

  submitDrawer(): void {
    if (this.drawerMode() === 'roles') {
      this.submitRolesOnly();
      return;
    }

    if (this.form.invalid) {
      Object.values(this.form.controls).forEach((c) => {
        c.markAsDirty();
        c.updateValueAndValidity({ onlySelf: true });
      });
      return;
    }

    const value = this.form.getRawValue();
    const tenantId = this.tenantId();
    const roleIds = (value.roleIds ?? []).filter(Boolean);

    if (this.drawerMode() === 'create') {
      if (!tenantId) {
        this.message.error('Không xác định được tenant hiện tại. Vui lòng đăng nhập lại.');
        return;
      }
      if (!roleIds.length) {
        this.message.warning('Vui lòng chọn ít nhất một vai trò');
        this.form.controls.roleIds.markAsDirty();
        return;
      }

      const sendInvitation = !!value.sendInvitation;
      if (!sendInvitation && (!value.password || value.password.length < 12)) {
        this.message.warning('Nhập mật khẩu (≥12) hoặc bật Gửi invitation');
        this.form.controls.password.markAsDirty();
        return;
      }

      this.userStore
        .createUser({
          email: value.email.trim(),
          password: sendInvitation ? undefined : value.password,
          firstName: value.firstName?.trim() || undefined,
          lastName: value.lastName?.trim() || undefined,
          phoneNumber: value.phoneNumber?.trim() || undefined,
          accountType: value.accountType || 'Internal',
          tenantId,
          roleIds,
          roleId: roleIds[0],
          sendInvitation,
          forcePasswordChange: !!value.forcePasswordChange,
        })
        .subscribe((created) => {
          if (created) this.closeDrawer();
        });
      return;
    }

    const current = this.editingUser();
    if (!current) return;

    if (!tenantId) {
      this.message.error('Không xác định được tenant hiện tại.');
      return;
    }
    if (!roleIds.length) {
      this.message.warning('Vui lòng chọn ít nhất một vai trò');
      return;
    }

    // Profile + roles in parallel-ish sequence
    forkJoin({
      profile: this.userStore.updateUser(current.id, {
        firstName: value.firstName?.trim() || null,
        lastName: value.lastName?.trim() || null,
        displayName: value.displayName?.trim() || null,
        phoneNumber: value.phoneNumber?.trim() || null,
        status: value.status || null,
        newPassword: value.newPassword?.trim() || null,
      }),
      roles: this.userStore.setUserRoles(current.id, { tenantId, roleIds }).pipe(
        catchError(() => of(null))
      ),
    }).subscribe(({ profile, roles }) => {
      if (profile || roles) this.closeDrawer();
    });
  }

  private submitRolesOnly(): void {
    const current = this.editingUser();
    const tenantId = this.tenantId();
    const roleIds = (this.form.controls.roleIds.value ?? []).filter(Boolean);

    if (!current) return;
    if (!tenantId) {
      this.message.error('Không xác định được tenant hiện tại.');
      return;
    }
    if (!roleIds.length) {
      this.message.warning('Vui lòng chọn ít nhất một vai trò');
      this.form.controls.roleIds.markAsDirty();
      this.form.controls.roleIds.updateValueAndValidity();
      return;
    }

    this.userStore.setUserRoles(current.id, { tenantId, roleIds }).subscribe((access) => {
      if (access) {
        this.userAccess.set(access);
        this.closeDrawer();
      }
    });
  }

  setStatus(row: AdminUser, status: string): void {
    this.userStore.updateStatus({ id: row.id, status });
  }

  statusColor(status: string): string {
    switch (status?.toLowerCase()) {
      case 'active':
        return 'success';
      case 'suspended':
        return 'warning';
      case 'locked':
        return 'error';
      default:
        return 'default';
    }
  }
}
