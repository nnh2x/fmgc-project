import { AfterViewInit, ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import {
  BaseButtonComponent,
  BaseTableColumn,
  BaseTableComponent,
  PageContainerComponent,
  PageHeaderComponent,
  EntityDetailDrawerComponent,
} from '@shared/components';
import { StockMovementStore } from '../../store/stock-movement.store';
import { StockMovement } from '../../models/stock-movement.model';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

@Component({
  selector: 'app-stock-movement-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [BaseTableComponent, BaseButtonComponent, PageContainerComponent, PageHeaderComponent,
    EntityDetailDrawerComponent,
  ],
  templateUrl: './stock-movement-list.component.html',
})
export class StockMovementListComponent implements OnInit, AfterViewInit {
  readonly store = inject(StockMovementStore);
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

  readonly columns = signal<BaseTableColumn<StockMovement>[]>([]);

  ngOnInit(): void {
    void this.rel.ensureLoaded().then(() => this.columns.update((c) => c.map((x) => ({ ...x }))));
    this.store.load();
  }

  ngAfterViewInit(): void {
    this.columns.set([
      { key: 'movementType', title: 'Type', dataIndex: 'movementType', width: 120 },
      { key: 'sku', title: 'SKU', dataIndex: 'sku', width: 100 },
      { key: 'quantity', title: 'Qty', dataIndex: 'quantity', width: 80 },
      { key: 'reference', title: 'Ref', dataIndex: 'reference', width: 140 },
      { key: 'reason', title: 'Reason', dataIndex: 'reason', width: 160 },
      { key: 'warehouseId', title: 'Kho', width: 200, render: (r: any) => this.rel.warehouse(r.warehouseId, r.warehouseName) },
      { key: 'createdAtUtc', title: 'At', dataIndex: 'createdAtUtc', width: 180 },
    ]);
  }
}
