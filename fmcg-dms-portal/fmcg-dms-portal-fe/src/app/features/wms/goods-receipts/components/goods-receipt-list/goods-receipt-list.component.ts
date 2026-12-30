import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  OnInit,
  TemplateRef,
  inject,
  signal,
  viewChild,
} from '@angular/core';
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
import { GoodsReceiptStore } from '../../store/goods-receipt.store';
import { GoodsReceipt } from '../../models/goods-receipt.model';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

@Component({
  selector: 'app-goods-receipt-list',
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
  templateUrl: './goods-receipt-list.component.html',
})
export class GoodsReceiptListComponent implements OnInit, AfterViewInit {
  readonly store = inject(GoodsReceiptStore);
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
  private readonly actionTpl = viewChild<TemplateRef<{ $implicit: GoodsReceipt; row: GoodsReceipt }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<GoodsReceipt>[]>([
    { key: 'documentNo', title: 'Chứng từ', dataIndex: 'documentNo', width: 140 },
    { key: 'warehouseId', title: 'Kho', width: 200, render: (r: any) => this.rel.warehouse(r.warehouseId, r.warehouseName) },
    { key: 'sku', title: 'SKU', dataIndex: 'sku', width: 100 },
    { key: 'quantity', title: 'Qty', dataIndex: 'quantity', width: 80 },
    { key: 'status', title: 'Status', dataIndex: 'status', width: 120 }
  ]);

  readonly form = this.fb.nonNullable.group({
    warehouseId: ['', [Validators.required]],
    documentNo: ['', [Validators.required]],
    sku: ['SKU-001', [Validators.required]],
    quantity: [10, [Validators.required]],
    lot: [''],
    productName: ['']
  });

  ngOnInit(): void {
    void this.rel.ensureLoaded().then(() => this.columns.update((c) => c.map((x) => ({ ...x }))));
    this.store.load();
  }

  ngAfterViewInit(): void {
    const tpl = this.actionTpl();
    if (!tpl) return;
    this.columns.update((cols) => [
      ...cols.filter((c) => c.key !== 'actions'),
      {
        key: 'actions',
        title: 'Thao tác',
        width: 280,
        align: 'center',
        hideable: false,
        fixed: 'right',
        cellTemplate: tpl as never,
      },
    ]);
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
      documentNo: v.documentNo,
      sku: v.sku,
      quantity: Number(v.quantity),
      lot: v.lot || null,
      productName: v.productName || null
    } as never);
    this.drawerOpen.set(false);
  }
}
