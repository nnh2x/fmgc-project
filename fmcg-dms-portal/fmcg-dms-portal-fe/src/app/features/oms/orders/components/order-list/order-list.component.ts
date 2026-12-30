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
} from '@shared/components';
import { OrderStore } from '../../store/order.store';
import { Order } from '../../models/order.model';

@Component({
  selector: 'app-order-list',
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
  ],
  templateUrl: './order-list.component.html',
})
export class OrderListComponent implements OnInit {
  readonly store = inject(OrderStore);
  private readonly fb = inject(FormBuilder);

  readonly drawerOpen = signal(false);

  readonly columns = signal<BaseTableColumn<Order>[]>([
    { key: 'orderNumber', title: 'Order #', dataIndex: 'orderNumber', width: 140 },
    { key: 'customerName', title: 'Customer', dataIndex: 'customerName' },
    { key: 'status', title: 'Status', dataIndex: 'status', width: 120 },
    { key: 'total', title: 'Total', dataIndex: 'total', width: 120 },
    { key: 'channel', title: 'Channel', dataIndex: 'channel', width: 100 }
  ]);

  readonly form = this.fb.nonNullable.group({
    orderNumber: ['', [Validators.required]],
    customerName: ['', [Validators.required]],
    channel: ['DMS'],
    shippingAddress: [''],
    sku: ['SKU-001', [Validators.required]],
    productName: ['Demo product', [Validators.required]],
    quantity: [1, [Validators.required]],
    unitPrice: [10000, [Validators.required]]
  });

  ngOnInit(): void {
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
      orderNumber: v.orderNumber,
      customerName: v.customerName,
      channel: v.channel || 'DMS',
      shippingAddress: v.shippingAddress || null,
      lines: [{ sku: v.sku, productName: v.productName, quantity: Number(v.quantity), unitPrice: Number(v.unitPrice) }],
    } as never);
    this.drawerOpen.set(false);
  }
}
