import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { map } from 'rxjs';
import {
  BaseButtonComponent,
  BaseTableColumn,
  BaseTableComponent,
  PageContainerComponent,
  PageHeaderComponent,
  EntityDetailDrawerComponent,
} from '@shared/components';
import { ApiResponse, PagedResult } from '../../../core/models/api-response.model';
import { environment } from '../../../../environments/environment';
import { RelationLookupService } from '../../../core/services/relation-lookup.service';

interface TransportShipment {
  id: string;
  shipmentNumber: string;
  carrier: string;
  trackingNumber?: string | null;
  status: string;
  orderId: string;
}

@Component({
  selector: 'app-transport-shipment-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [BaseTableComponent, BaseButtonComponent, PageContainerComponent, PageHeaderComponent,
    EntityDetailDrawerComponent,
  ],
  template: `
    <app-page-container>
      <app-page-header
        title="TMS — Vận đơn"
        description="Transport Management (tách khỏi Trade Marketing)"
        [breadcrumbs]="[{ label: 'TMS (Vận tải)' }, { label: 'Vận đơn' }]"
      >
        <div actions>
          <app-base-button type="default" icon="reload" (click)="load()">Refresh</app-base-button>
        </div>
      </app-page-header>
      <app-base-table
        [columns]="columns()"
        [data]="items()"
        [loading]="loading()"
        [autoHeight]="true"
       (rowClick)="openDetail($event)" />
    </app-page-container>
    <app-entity-detail-drawer [open]="detailOpen()" (openChange)="detailOpen.set($event)" [title]="detailTitle()" [record]="detailRow()" />
  `,
})
export class TransportShipmentListComponent implements OnInit {
  private readonly http = inject(HttpClient);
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

  readonly items = signal<TransportShipment[]>([]);
  readonly loading = signal(false);
  readonly columns = signal<BaseTableColumn<TransportShipment>[]>([
    { key: 'shipmentNumber', title: 'Số vận đơn', dataIndex: 'shipmentNumber', width: 140 },
    { key: 'carrier', title: 'Carrier', dataIndex: 'carrier', width: 120 },
    { key: 'trackingNumber', title: 'Tracking', dataIndex: 'trackingNumber', width: 160 },
    { key: 'status', title: 'Status', dataIndex: 'status', width: 120 },
    { key: 'orderId', title: 'Đơn', width: 200, render: (r: any) => this.rel.order(r.orderId, r.orderNumber) },
  ]);

  ngOnInit(): void {
    void this.rel.ensureLoaded().then(() => this.columns.update((c) => c.map((x) => ({ ...x }))));
    this.load();
  }

  load(): void {
    this.loading.set(true);
    const params = new HttpParams().set('page', '1').set('pageSize', '50');
    this.http
      .get<ApiResponse<PagedResult<TransportShipment>>>(`${environment.apiBaseUrl}/transport/shipments`, { params })
      .pipe(map((r) => r.data!))
      .subscribe({
        next: (page) => {
          this.items.set(page.items ?? []);
          this.loading.set(false);
        },
        error: () => this.loading.set(false),
      });
  }
}
