import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import {
  BaseButtonComponent,
  BaseDrawerComponent,
  BaseTableColumn,
  BaseTableComponent,
  PageContainerComponent,
  PageHeaderComponent,
  BaseSelectComponent,
  EntityDetailDrawerComponent,
} from '@shared/components';
import { StockStore } from '../../store/stock.store';
import { Stock } from '../../models/stock.model';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

@Component({
  selector: 'app-stock-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule,
    NzFormModule,
    NzInputModule,
    NzInputNumberModule,
    BaseTableComponent,
    BaseButtonComponent,
    BaseDrawerComponent,
    PageContainerComponent,
    PageHeaderComponent,
    BaseSelectComponent,
    EntityDetailDrawerComponent,
  ],
  templateUrl: './stock-list.component.html',
})
export class StockListComponent implements OnInit {
  readonly store = inject(StockStore);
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

  readonly drawerOpen = signal(false);

  readonly columns = signal<BaseTableColumn<Stock>[]>([
    { key: 'sku', title: 'SKU', dataIndex: 'sku', width: 120 },
    { key: 'productName', title: 'Product', dataIndex: 'productName' },
    { key: 'onHand', title: 'On hand', dataIndex: 'onHand', width: 100 },
    { key: 'reserved', title: 'Reserved', dataIndex: 'reserved', width: 100 },
    { key: 'available', title: 'Available', dataIndex: 'available', width: 100 },
    { key: 'warehouseId', title: 'Kho', width: 200, render: (r: any) => this.rel.warehouse(r.warehouseId, r.warehouseName) }
  ]);

  readonly form = this.fb.nonNullable.group({
    warehouseId: ['', [Validators.required]],
    sku: ['', [Validators.required]],
    productName: ['', [Validators.required]],
    onHand: [0, [Validators.required]],
    lot: ['']
  });

  ngOnInit(): void {
    void this.rel.ensureLoaded().then(() => this.columns.update((c) => c.map((x) => ({ ...x }))));
    this.store.load();
  }

  openCreate(): void {
    this.form.reset();
    this.drawerOpen.set(true);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const v = this.form.getRawValue();
    this.store.create({
      warehouseId: v.warehouseId,
      sku: v.sku,
      productName: v.productName,
      onHand: Number(v.onHand),
      lot: v.lot || null,
    } as never);
    this.drawerOpen.set(false);
  }
}
