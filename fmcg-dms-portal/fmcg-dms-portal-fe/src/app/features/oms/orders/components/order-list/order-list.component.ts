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
import { NzSelectModule } from 'ng-zorro-antd/select';
import {
  BaseButtonComponent,
  BaseDrawerComponent,
  BaseTableColumn,
  BaseTableComponent,
  PageContainerComponent,
  PageHeaderComponent,
  EntityDetailDrawerComponent,
} from '@shared/components';
import { OrderStore } from '../../store/order.store';
import { Order } from '../../models/order.model';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

@Component({
  selector: 'app-order-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule,
    NzFormModule,
    NzInputModule,
    NzInputNumberModule,
    NzSelectModule,
    BaseTableComponent,
    BaseButtonComponent,
    BaseDrawerComponent,
    PageContainerComponent,
    PageHeaderComponent,
    EntityDetailDrawerComponent,
  ],
  templateUrl: './order-list.component.html',
})
export class OrderListComponent implements OnInit, AfterViewInit {
  readonly store = inject(OrderStore);
  readonly rel = inject(RelationLookupService);
  private readonly fb = inject(FormBuilder);

  readonly drawerOpen = signal(false);
  readonly allocateOpen = signal(false);
  readonly detailOpen = signal(false);
  readonly recordDetailOpen = signal(false);
  readonly detailRow = signal<Record<string, unknown> | null>(null);
  detailTitle(): string {
    const r = this.detailRow();
    if (!r) return 'Chi tiết';
    return r['orderNumber'] ? `Chi tiết — ${r['orderNumber']}` : 'Chi tiết';
  }

  readonly allocateOrderId = signal<string | null>(null);
  private readonly actionTpl = viewChild<TemplateRef<{ $implicit: Order; row: Order }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<Order>[]>([
    { key: 'orderNumber', title: 'Order #', dataIndex: 'orderNumber', width: 140 },
    { key: 'customerName', title: 'Customer', dataIndex: 'customerName' },
    { key: 'status', title: 'Status', dataIndex: 'status', width: 130 },
    { key: 'total', title: 'Total', dataIndex: 'total', width: 120 },
    { key: 'channel', title: 'Channel', dataIndex: 'channel', width: 100 },
  ]);

  readonly form = this.fb.nonNullable.group({
    orderNumber: ['', [Validators.required]],
    customerName: ['', [Validators.required]],
    channel: ['DMS'],
    externalOrderId: [''],
    idempotencyKey: [''],
    shippingAddress: [''],
    sku: ['SKU-001', [Validators.required]],
    productName: ['Demo product', [Validators.required]],
    quantity: [1, [Validators.required]],
    unitPrice: [10000, [Validators.required]],
  });

  readonly allocateForm = this.fb.nonNullable.group({
    warehouseId: ['', [Validators.required]],
  });

  ngOnInit(): void {
    this.store.load();
    this.store.loadWarehouses();
  }

  ngAfterViewInit(): void {
    const tpl = this.actionTpl();
    if (!tpl) return;
    this.columns.update((cols) => [
      ...cols.filter((c) => c.key !== 'actions'),
      {
        key: 'actions',
        title: 'Thao tác',
        width: 380,
        align: 'center',
        hideable: false,
        fixed: 'right',
        cellTemplate: tpl as never,
      },
    ]);
  }

  openCreate(): void {
    this.form.reset({
      orderNumber: '',
      customerName: '',
      channel: 'DMS',
      shippingAddress: '',
      sku: 'SKU-001',
      productName: 'Demo product',
      quantity: 1,
      unitPrice: 10000,
    });
    this.drawerOpen.set(true);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const v = this.form.getRawValue();
    this.store.create({
      orderNumber: v.orderNumber,
      customerName: v.customerName,
      channel: v.channel || 'DMS',
      externalOrderId: v.externalOrderId || null,
      idempotencyKey: v.idempotencyKey || null,
      shippingAddress: v.shippingAddress || null,
      lines: [
        {
          sku: v.sku,
          productName: v.productName,
          quantity: Number(v.quantity),
          unitPrice: Number(v.unitPrice),
        },
      ],
    });
    this.drawerOpen.set(false);
  }

  openAllocate(row: Order): void {
    this.allocateOrderId.set(row.id);
    this.allocateForm.reset({ warehouseId: this.store.warehouses()[0]?.id ?? '' });
    this.allocateOpen.set(true);
  }

  hold(row: Order): void {
    const reason = prompt('Lý do hold:', 'Thiếu hàng');
    if (!reason) return;
    this.store.hold({ id: row.id, reason });
  }

  promo(row: Order): void {
    const code = prompt('Promotion code:', '');
    if (!code) return;
    this.store.applyPromo({ id: row.id, promotionCode: code });
  }

  openRecordDetail(row: unknown): void {
    this.detailRow.set((row || {}) as Record<string, unknown>);
    this.recordDetailOpen.set(true);
  }

  openDetail(row: Order): void {
    this.store.loadDetail(row.id);
    this.detailOpen.set(true);
  }

  confirmAllocate(): void {
    if (this.allocateForm.invalid || !this.allocateOrderId()) {
      this.allocateForm.markAllAsTouched();
      return;
    }
    this.store.allocate({
      id: this.allocateOrderId()!,
      warehouseId: this.allocateForm.getRawValue().warehouseId,
    });
    this.allocateOpen.set(false);
  }
}
