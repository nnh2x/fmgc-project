import {
  AfterViewInit,
  Component,
  ChangeDetectionStrategy,
  computed,
  inject,
  OnInit,
  signal,
  TemplateRef,
  viewChild,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzEmptyModule } from 'ng-zorro-antd/empty';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { NzAlertModule } from 'ng-zorro-antd/alert';
import { NzDescriptionsModule } from 'ng-zorro-antd/descriptions';

import {
  BaseButtonComponent,
  BaseDrawerComponent,
  BasePopconfirmComponent,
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
import { ROLE_FILTER_FIELDS, RoleStore } from '../../store/role.store';
import { Permission, Role } from '../../models/role.model';
import { RoleService } from '../../services/role.service';
import { AuthStore } from '../../../../auth/store/auth.store';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

type DrawerMode = 'create' | 'edit' | 'view';

@Component({
  selector: 'app-role-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    NzFormModule,
    NzInputModule,
    NzSelectModule,
    NzTagModule,
    NzSpinModule,
    NzEmptyModule,
    NzDividerModule,
    NzAlertModule,
    NzDescriptionsModule,
    BaseTableComponent,
    BaseTagComponent,
    BaseButtonComponent,
    BasePopconfirmComponent,
    BaseDrawerComponent,
    PageContainerComponent,
    PageHeaderComponent,
    EntityDetailDrawerComponent,
  ],
  templateUrl: './role-list.component.html',
  styleUrl: './role-list.component.scss',
})
export class RoleListComponent implements OnInit, AfterViewInit {
  private readonly roleStore = inject(RoleStore);
  private readonly roleService = inject(RoleService);
  private readonly authStore = inject(AuthStore);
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
      TemplateRef<{ $implicit: Role; row: Role; index: number; column: BaseTableColumn<Role> }>
    >('statusTpl');
  private readonly permissionsTpl =
    viewChild.required<
      TemplateRef<{ $implicit: Role; row: Role; index: number; column: BaseTableColumn<Role> }>
    >('permissionsTpl');
  private readonly actionTpl =
    viewChild.required<
      TemplateRef<{ $implicit: Role; row: Role; index: number; column: BaseTableColumn<Role> }>
    >('actionTpl');

  readonly columns = signal<BaseTableColumn<Role>[]>([]);
  readonly roles = computed((): Role[] => this.roleStore.roles());
  readonly loading = computed((): boolean => this.roleStore.loading());
  readonly submitting = computed((): boolean => this.roleStore.submitting());
  readonly total = computed((): number => this.roles().length);
  readonly searchKeyword = computed(() => {
    const v = this.roleStore.searchKeyword();
    return typeof v === 'string' ? v : '';
  });
  readonly filterFields: FilterFieldConfig[] = ROLE_FILTER_FIELDS;
  readonly filterValues = computed(() => this.roleStore.filters());
  readonly storeError = computed(() => this.roleStore.error());

  readonly drawerOpen = signal(false);
  readonly drawerMode = signal<DrawerMode>('create');
  readonly editingRole = signal<Role | null>(null);
  readonly detailLoading = signal(false);

  readonly catalog = signal<Permission[]>([]);
  readonly catalogLoading = signal(false);

  readonly drawerTitle = computed(() => {
    switch (this.drawerMode()) {
      case 'create':
        return 'Thêm vai trò';
      case 'view':
        return 'Chi tiết vai trò';
      default:
        return 'Cập nhật vai trò';
    }
  });

  readonly drawerWidth = computed(() => (this.drawerMode() === 'view' ? 560 : 640));

  readonly isReadOnly = computed(() => this.drawerMode() === 'view');
  readonly isSystemRole = computed(() => !!this.editingRole()?.isSystem);

  /** Permission options grouped label: MODULE · code */
  readonly permissionOptions = computed(() =>
    this.catalog()
      .filter((p) => p.isActive)
      .map((p) => ({
        label: `${p.code} — ${p.name}`,
        value: p.code,
        module: p.module,
        group: p.module || 'Khác',
      }))
      .sort((a, b) => a.value.localeCompare(b.value))
  );

  readonly permissionGroups = computed(() => {
    const map = new Map<string, { label: string; value: string }[]>();
    for (const opt of this.permissionOptions()) {
      const list = map.get(opt.group) ?? [];
      list.push({ label: opt.label, value: opt.value });
      map.set(opt.group, list);
    }
    return Array.from(map.entries())
      .sort(([a], [b]) => a.localeCompare(b))
      .map(([group, options]) => ({ group, options }));
  });

  readonly selectedPermissionCount = computed(() => {
    const codes = this.form.controls.permissionCodes.value ?? [];
    return Array.isArray(codes) ? codes.length : 0;
  });

  readonly breadcrumbs = [
    { label: 'Trang chủ', link: '/home', icon: 'home' },
    { label: 'Hệ thống' },
    { label: 'Vai trò' },
  ];

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    description: ['', [Validators.maxLength(500)]],
    permissionCodes: [[] as string[]],
  });

  ngOnInit(): void {
    this.roleStore.loadRoles();
    this.loadPermissionCatalog();
  }

  ngAfterViewInit(): void {
    this.columns.set([
      { key: 'name', title: 'Tên vai trò', dataIndex: 'name', sortable: true, width: 200 },
      {
        key: 'scope',
        title: 'Phạm vi',
        width: 110,
        render: (row) => row.scope || '—',
      },
      {
        key: 'status',
        title: 'Loại',
        width: 120,
        cellTemplate: this.statusTpl(),
      },
      {
        key: 'permissions',
        title: 'Quyền',
        width: 220,
        cellTemplate: this.permissionsTpl(),
      },
      {
        key: 'description',
        title: 'Mô tả',
        width: 220,
        ellipsis: true,
        render: (row) => row.description || '—',
      },
      {
        key: 'actions',
        title: 'Hành động',
        width: 148,
        align: 'center',
        hideable: false,
        fixed: 'right',
        cellTemplate: this.actionTpl(),
      },
    ]);
  }

  private tenantId(): string | null {
    return this.authStore.selectedTenantId() || this.authStore.user()?.tenantId || null;
  }

  private loadPermissionCatalog(): void {
    this.catalogLoading.set(true);
    this.roleService.getPermissions().subscribe({
      next: (list) => {
        this.catalog.set(list);
        this.catalogLoading.set(false);
      },
      error: () => {
        this.catalogLoading.set(false);
        this.message.warning('Không tải được catalog permission');
      },
    });
  }

  openCreate(): void {
    this.roleStore.clearError();
    this.drawerMode.set('create');
    this.editingRole.set(null);
    this.form.reset({ name: '', description: '', permissionCodes: [] });
    this.form.enable();
    if (!this.catalog().length) this.loadPermissionCatalog();
    this.drawerOpen.set(true);
  }

  openView(row: Role): void {
    this.roleStore.clearError();
    this.drawerMode.set('view');
    this.editingRole.set(row);
    this.patchFormFromRole(row);
    this.form.disable();
    this.loadRoleDetail(row.id);
    this.drawerOpen.set(true);
  }

  openEdit(row: Role): void {
    if (row.isSystem) {
      this.message.warning('Vai trò hệ thống không thể chỉnh sửa');
      this.openView(row);
      return;
    }

    this.roleStore.clearError();
    this.drawerMode.set('edit');
    this.editingRole.set(row);
    this.patchFormFromRole(row);
    this.form.enable();
    if (!this.catalog().length) this.loadPermissionCatalog();
    this.loadRoleDetail(row.id);
    this.drawerOpen.set(true);
  }

  private patchFormFromRole(row: Role): void {
    this.form.reset({
      name: row.name,
      description: row.description ?? '',
      permissionCodes: [...(row.permissions ?? [])],
    });
  }

  private loadRoleDetail(id: string): void {
    this.detailLoading.set(true);
    this.roleService.getRole(id).subscribe({
      next: (role) => {
        this.editingRole.set(role);
        // Keep current mode; only refresh permissions / description from server
        this.form.patchValue({
          name: role.name,
          description: role.description ?? '',
          permissionCodes: [...(role.permissions ?? [])],
        });
        this.detailLoading.set(false);
      },
      error: () => {
        this.detailLoading.set(false);
      },
    });
  }

  closeDrawer(): void {
    this.drawerOpen.set(false);
    this.editingRole.set(null);
    this.form.reset({ name: '', description: '', permissionCodes: [] });
    this.form.enable();
  }

  submitDrawer(): void {
    if (this.drawerMode() === 'view') {
      this.closeDrawer();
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
    const name = value.name.trim();
    const description = value.description?.trim() || null;
    const permissionCodes = (value.permissionCodes ?? []).filter(Boolean);

    if (this.drawerMode() === 'create') {
      if (!this.tenantId()) {
        this.message.error('Không xác định được tenant hiện tại. Vui lòng đăng nhập lại.');
        return;
      }

      this.roleStore
        .createRole({ name, description, permissionCodes })
        .subscribe((created) => {
          if (created) {
            this.message.success('Đã tạo vai trò');
            this.closeDrawer();
          } else if (this.storeError()) {
            this.message.error(this.storeError()!);
          }
        });
      return;
    }

    const current = this.editingRole();
    if (!current) return;

    this.roleStore
      .updateRole({
        id: current.id,
        name,
        description,
        permissionCodes,
        previous: current,
      })
      .subscribe((updated) => {
        if (updated) {
          this.message.success('Đã cập nhật vai trò');
          this.closeDrawer();
        } else if (this.storeError()) {
          this.message.error(this.storeError()!);
        }
      });
  }

  onDelete(row: Role): void {
    if (row.isSystem) {
      this.message.warning('Không thể xóa vai trò hệ thống');
      return;
    }
    this.roleStore.deleteRole(row.id);
  }

  onRefresh(): void {
    this.roleStore.loadRoles();
  }

  onSearchChange(value: string): void {
    this.roleStore.searchRoles(typeof value === 'string' ? value : '');
  }

  onFilterApply(event: FilterApplyEvent): void {
    this.roleStore.applyFilters(event.values);
  }

  onFilterReset(event: FilterResetEvent): void {
    this.roleStore.applyFilters(event.values);
  }

  permissionPreview(codes: string[] | null | undefined): string[] {
    return [...(codes ?? [])].sort((a, b) => a.localeCompare(b));
  }
}
