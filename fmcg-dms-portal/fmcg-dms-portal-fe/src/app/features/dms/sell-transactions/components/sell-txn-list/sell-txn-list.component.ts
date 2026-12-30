import {
  AfterViewInit, ChangeDetectionStrategy, Component, OnInit,
  TemplateRef, inject, signal, viewChild,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import {
  BaseButtonComponent, BaseDrawerComponent, BaseTableColumn, BaseTableComponent,
  PageContainerComponent, PageHeaderComponent,
  BaseSelectComponent,
  EntityDetailDrawerComponent,
} from '@shared/components';
import { SellTxnStore } from '../../store/sell-txn.store';
import { SellTxn } from '../../models/sell-txn.model';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

@Component({
  selector: 'app-sell-txn-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule, NzFormModule, NzInputModule, NzInputNumberModule,
    BaseTableComponent, BaseButtonComponent, BaseDrawerComponent,
    PageContainerComponent, PageHeaderComponent,
    BaseSelectComponent,
    EntityDetailDrawerComponent,
  ],
  templateUrl: './sell-txn-list.component.html',
})
export class SellTxnListComponent implements OnInit, AfterViewInit {
  readonly store = inject(SellTxnStore);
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

  /** Cascade outlet dropdown by selected NPP */
  readonly selectedDistId = signal<string>('');
  outletSelectOptions() {
    return this.rel.outletOptionsFor(this.selectedDistId() || (this.form?.getRawValue() as any)?.distributorId);
  }
  onDistributorPicked(id: unknown): void {
    const v = id == null ? '' : String(id);
    this.selectedDistId.set(v);
    if ((this.form as any)?.controls?.outletId) {
      this.form.patchValue({ outletId: '' } as never);
    }
  }

  private readonly fb = inject(FormBuilder);
  readonly drawerOpen = signal(false);
  private readonly actionTpl = viewChild<TemplateRef<{ row: SellTxn }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<SellTxn>[]>([
    { key: 'direction', title: 'Hướng', dataIndex: 'direction', width: 100 },
    { key: 'documentNo', title: 'Chứng từ', dataIndex: 'documentNo', width: 140 },
    { key: 'sku', title: 'SKU', dataIndex: 'sku', width: 100 },
    { key: 'quantity', title: 'Qty', dataIndex: 'quantity', width: 80 },
    { key: 'productName', title: 'SP', dataIndex: 'productName', width: 160 },
    { key: 'distributorId', title: 'NPP', width: 200, render: (r: any) => this.rel.distributor(r.distributorId, r.distributorName) }
  ]);

  readonly form = this.fb.nonNullable.group({
    direction: ['SellOut', [Validators.required]],
    distributorId: ['', [Validators.required]],
    documentNo: ['', [Validators.required]],
    documentDateUtc: ['', [Validators.required]],
    sku: ['SKU-001', [Validators.required]],
    productName: ['Demo', [Validators.required]],
    quantity: [1, [Validators.required]],
    unitPrice: [10000],
    outletId: ['']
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
        key: 'actions', title: 'Thao tác', width: 240, align: 'center',
        hideable: false, fixed: 'right', cellTemplate: tpl as never,
      },
    ]);
  }

  openCreate(): void {
    this.selectedDistId.set('');

    this.form.reset();
    this.drawerOpen.set(true);
  }

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const v = this.form.getRawValue();
    this.store.create({
      direction: v.direction,
      distributorId: v.distributorId,
      documentNo: v.documentNo,
      documentDateUtc: v.documentDateUtc || new Date().toISOString(),
      sku: v.sku,
      productName: v.productName,
      quantity: Number(v.quantity),
      unitPrice: v.unitPrice != null ? Number(v.unitPrice) : null,
      outletId: v.outletId || null
    } as never);
    this.drawerOpen.set(false);
  }
}
