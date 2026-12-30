import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  OnInit,
  inject,
  signal,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  BaseTableColumn,
  BaseTableComponent,
  PageContainerComponent,
  PageHeaderComponent,
  EntityDetailDrawerComponent,
} from '@shared/components';
import { AuditLogItem, AuditService } from '../../services/audit.service';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

@Component({
  selector: 'app-audit-log-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, BaseTableComponent, PageContainerComponent, PageHeaderComponent,
    EntityDetailDrawerComponent,
  ],
  templateUrl: './audit-log-list.component.html',
})
export class AuditLogListComponent implements OnInit, AfterViewInit {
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

  private readonly auditService = inject(AuditService);

  readonly rows = signal<AuditLogItem[]>([]);
  readonly loading = signal(false);
  readonly total = signal(0);
  readonly page = signal(1);
  readonly pageSize = signal(20);
  readonly searchKeyword = signal('');
  readonly columns = signal<BaseTableColumn<AuditLogItem>[]>([]);

  readonly breadcrumbs = [
    { label: 'Trang chủ', link: '/home', icon: 'home' },
    { label: 'Hệ thống' },
    { label: 'Audit logs' },
  ];

  ngOnInit(): void {
    void this.rel.ensureLoaded().then(() => this.columns.update((c) => c.map((x) => ({ ...x }))));
    this.load();
  }

  ngAfterViewInit(): void {
    this.columns.set([
      {
        key: 'occurredAtUtc',
        title: 'Thời gian',
        width: 170,
        render: (r) => new Date(r.occurredAtUtc).toLocaleString('vi-VN'),
      },
      { key: 'action', title: 'Action', dataIndex: 'action', width: 180 },
      { key: 'entityType', title: 'Entity', dataIndex: 'entityType', width: 140 },
      { key: 'entityId', title: 'Entity ID', dataIndex: 'entityId', width: 160, ellipsis: true },
      { key: 'userId', title: 'User', render: (r: any) => this.rel.user(r.userId, r.userName), width: 160, ellipsis: true },
      { key: 'ipAddress', title: 'IP', dataIndex: 'ipAddress', width: 120 },
    ]);
  }

  load(): void {
    this.loading.set(true);
    this.auditService
      .list({
        page: this.page(),
        pageSize: this.pageSize(),
        action: this.searchKeyword() || null,
      })
      .subscribe({
        next: (res) => {
          this.rows.set(res.items ?? []);
          this.total.set(res.totalCount ?? 0);
          this.loading.set(false);
        },
        error: () => this.loading.set(false),
      });
  }

  onSearchChange(value: string): void {
    this.searchKeyword.set(typeof value === 'string' ? value.trim() : '');
    this.page.set(1);
    this.load();
  }

  onPageChange(e: { pageIndex: number; pageSize: number }): void {
    this.page.set(e.pageIndex);
    this.pageSize.set(e.pageSize);
    this.load();
  }
}
