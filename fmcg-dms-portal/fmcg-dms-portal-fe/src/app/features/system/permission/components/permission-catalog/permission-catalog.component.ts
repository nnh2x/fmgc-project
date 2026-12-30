import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  OnInit,
  computed,
  inject,
  signal,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  BaseTableColumn,
  BaseTableComponent,
  BaseTagComponent,
  EntityDetailDrawerComponent,
  FilterApplyEvent,
  FilterFieldConfig,
  FilterResetEvent,
  FilterValues,
  PageContainerComponent,
  PageHeaderComponent,
  emptyFilterValues,
} from '@shared/components';
import { RoleService } from '../../../role/services/role.service';
import { Permission } from '../../../role/models/role.model';

const FILTER_FIELDS: FilterFieldConfig[] = [
  {
    key: 'module',
    label: 'Module',
    type: 'select',
    placeholder: 'Tất cả module',
    options: [],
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

@Component({
  selector: 'app-permission-catalog',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    BaseTableComponent,
    PageContainerComponent,
    PageHeaderComponent,
    EntityDetailDrawerComponent,
  ],
  templateUrl: './permission-catalog.component.html',
  styleUrl: './permission-catalog.component.scss',
})
export class PermissionCatalogComponent implements OnInit, AfterViewInit {
  private readonly roleService = inject(RoleService);

  readonly detailOpen = signal(false);
  readonly detailRow = signal<Record<string, unknown> | null>(null);
  detailTitle(): string {
    const r = this.detailRow();
    return r?.['code'] ? `Chi tiết — ${r['code']}` : 'Chi tiết permission';
  }
  openDetail(row: unknown): void {
    this.detailRow.set((row || {}) as Record<string, unknown>);
    this.detailOpen.set(true);
  }

  readonly all = signal<Permission[]>([]);
  readonly loading = signal(false);
  readonly searchKeyword = signal('');
  readonly filters = signal<FilterValues>(emptyFilterValues(FILTER_FIELDS));
  readonly filterFields = signal<FilterFieldConfig[]>(FILTER_FIELDS);
  readonly columns = signal<BaseTableColumn<Permission>[]>([]);

  readonly rows = computed(() => {
    const q = this.searchKeyword().trim().toLowerCase();
    const f = this.filters();
    const module = (f['module'] as string | null) || null;
    const isSystemRaw = f['isSystem'];
    const isSystem =
      isSystemRaw === true || isSystemRaw === 'true'
        ? true
        : isSystemRaw === false || isSystemRaw === 'false'
          ? false
          : null;

    return this.all().filter((p) => {
      if (q) {
        const hay = `${p.code} ${p.name} ${p.module} ${p.resource} ${p.action} ${p.description ?? ''}`.toLowerCase();
        if (!hay.includes(q)) return false;
      }
      if (module && p.module !== module) return false;
      if (isSystem === true && !p.isSystem) return false;
      if (isSystem === false && p.isSystem) return false;
      return true;
    });
  });

  readonly breadcrumbs = [
    { label: 'Trang chủ', link: '/home', icon: 'home' },
    { label: 'Hệ thống' },
    { label: 'Permission catalog' },
  ];

  ngOnInit(): void {
    this.load();
  }

  ngAfterViewInit(): void {
    this.columns.set([
      { key: 'code', title: 'Code', dataIndex: 'code', width: 240, ellipsis: true, sortable: true },
      { key: 'module', title: 'Module', dataIndex: 'module', width: 120 },
      { key: 'resource', title: 'Resource', dataIndex: 'resource', width: 140 },
      { key: 'action', title: 'Action', dataIndex: 'action', width: 120 },
      { key: 'name', title: 'Tên', dataIndex: 'name', width: 200, ellipsis: true },
      {
        key: 'isSystem',
        title: 'Loại',
        width: 110,
        render: (r) => (r.isSystem ? 'System' : 'Custom'),
      },
      {
        key: 'isActive',
        title: 'TT',
        width: 90,
        render: (r) => (r.isActive ? 'Active' : 'Inactive'),
      },
    ]);
  }

  load(): void {
    this.loading.set(true);
    this.roleService.getPermissions().subscribe({
      next: (items) => {
        this.all.set(items);
        const modules = [...new Set(items.map((i) => i.module))].sort();
        this.filterFields.set([
          {
            key: 'module',
            label: 'Module',
            type: 'select',
            placeholder: 'Tất cả module',
            options: modules.map((m) => ({ label: m, value: m })),
          },
          FILTER_FIELDS[1],
        ]);
        this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
  }

  onSearchChange(value: string): void {
    this.searchKeyword.set(typeof value === 'string' ? value : '');
  }

  onFilterApply(e: FilterApplyEvent): void {
    this.filters.set({ ...e.values });
  }

  onFilterReset(e: FilterResetEvent): void {
    this.filters.set({ ...e.values });
  }
}
