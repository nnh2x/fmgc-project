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
import { OmsReturnStore } from '../../store/oms-return.store';
import { OmsReturn } from '../../models/oms-return.model';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

@Component({
  selector: 'app-oms-return-list',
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
  templateUrl: './oms-return-list.component.html',
})
export class OmsReturnListComponent implements OnInit, AfterViewInit {
  readonly store = inject(OmsReturnStore);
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
  private readonly actionTpl = viewChild<TemplateRef<{ $implicit: OmsReturn; row: OmsReturn }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<OmsReturn>[]>([
    { key: 'returnNumber', title: 'Return #', dataIndex: 'returnNumber', width: 140 },
    { key: 'orderId', title: 'Đơn', width: 200, render: (r: any) => this.rel.order(r.orderId, r.orderNumber) },
    { key: 'sku', title: 'SKU', dataIndex: 'sku', width: 100 },
    { key: 'quantity', title: 'Qty', dataIndex: 'quantity', width: 80 },
    { key: 'reason', title: 'Lý do', dataIndex: 'reason', width: 160 },
    { key: 'status', title: 'Status', dataIndex: 'status', width: 120 },
    { key: 'refundAmount', title: 'Hoàn tiền', dataIndex: 'refundAmount', width: 100 }
  ]);

  readonly form = this.fb.nonNullable.group({
    orderId: ['', [Validators.required]],
    returnNumber: ['', [Validators.required]],
    reason: ['', [Validators.required]],
    sku: ['SKU-001', [Validators.required]],
    quantity: [1, [Validators.required]]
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
      orderId: v.orderId,
      returnNumber: v.returnNumber,
      reason: v.reason,
      sku: v.sku,
      quantity: Number(v.quantity)
    } as never);
    this.drawerOpen.set(false);
  }

  doRefund(row: OmsReturn): void {
    const amount = Number(prompt('Số tiền hoàn (VND):', '0') || '0');
    if (!amount || amount <= 0) return;
    this.store.refund({ id: row.id, body: { amount } });
  }
}
