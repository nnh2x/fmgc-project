import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { map } from 'rxjs';
import {
  BaseButtonComponent,
  BaseTableColumn,
  BaseTableComponent,
  PageContainerComponent,
  PageHeaderComponent,
  EntityDetailDrawerComponent,
} from '@shared/components';
import { ApiResponse } from '../../../core/models/api-response.model';
import { environment } from '../../../../environments/environment';
import { RelationLookupService } from '../../../core/services/relation-lookup.service';

interface Carrier {
  code: string;
  name: string;
  active: boolean;
}

@Component({
  selector: 'app-carrier-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [BaseTableComponent, BaseButtonComponent, PageContainerComponent, PageHeaderComponent,
    EntityDetailDrawerComponent,
  ],
  template: `
    <app-page-container>
      <app-page-header
        title="Hãng vận chuyển"
        description="Danh mục carrier — TMS Transport"
        [breadcrumbs]="[{ label: 'TMS (Vận tải)' }, { label: 'Carriers' }]"
      >
        <div actions>
          <app-base-button type="default" icon="reload" (click)="load()">Refresh</app-base-button>
        </div>
      </app-page-header>
      <app-base-table [columns]="columns()" [data]="items()" [loading]="loading()" [autoHeight]="true"  (rowClick)="openDetail($event)" />
    </app-page-container>
    <app-entity-detail-drawer [open]="detailOpen()" (openChange)="detailOpen.set($event)" [title]="detailTitle()" [record]="detailRow()" />
  `,
})
export class CarrierListComponent implements OnInit {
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

  readonly items = signal<Carrier[]>([]);
  readonly loading = signal(false);
  readonly columns = signal<BaseTableColumn<Carrier>[]>([
    { key: 'code', title: 'Code', dataIndex: 'code', width: 100 },
    { key: 'name', title: 'Tên', dataIndex: 'name' },
    { key: 'active', title: 'Active', width: 90, render: (r) => (r.active ? 'Yes' : 'No') },
  ]);

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.http
      .get<ApiResponse<Carrier[]>>(`${environment.apiBaseUrl}/transport/carriers`)
      .pipe(map((r) => r.data ?? []))
      .subscribe({
        next: (list) => {
          this.items.set(list);
          this.loading.set(false);
        },
        error: () => this.loading.set(false),
      });
  }
}
