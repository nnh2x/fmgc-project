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
import { CommonModule } from '@angular/common';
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
import { SalesOrderStore } from '../../store/sales-order.store';
import { SalesOrder } from '../../models/sales-order.model';

@Component({
  selector: 'app-sales-orders-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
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
  templateUrl: './sales-orders-list.component.html',
})
export class SalesOrdersListComponent implements OnInit, AfterViewInit {
  readonly store = inject(SalesOrderStore);
  private readonly fb = inject(FormBuilder);
  readonly drawerOpen = signal(false);
  private readonly actionTpl = viewChild<TemplateRef<{ row: SalesOrder }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<SalesOrder>[]>([
    { key: 'orderNumber', title: 'Số đơn', dataIndex: 'orderNumber', width: 140 },
    { key: 'distributorId', title: 'NPP', dataIndex: 'distributorId', width: 220 },
    { key: 'outletId', title: 'Outlet', dataIndex: 'outletId', width: 220 },
    { key: 'status', title: 'TT', dataIndex: 'status', width: 120 },
    { key: 'totalAmount', title: 'Tổng', dataIndex: 'totalAmount', width: 120 },
  ]);

  readonly form = this.fb.nonNullable.group({
    orderNumber: ['', [Validators.required]],
    distributorId: ['', [Validators.required]],
    outletId: ['', [Validators.required]],
    sku: ['SKU-DEMO', [Validators.required]],
    productName: ['Demo product', [Validators.required]],
    quantity: [1, [Validators.required]],
    unitPrice: [10000, [Validators.required]],
  });

  ngOnInit(): void {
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
        width: 260,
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
      distributorId: '',
      outletId: '',
      sku: 'SKU-DEMO',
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
      distributorId: v.distributorId,
      outletId: v.outletId,
      lines: [
        {
          sku: v.sku,
          productName: v.productName,
          quantity: Number(v.quantity),
          unitPrice: Number(v.unitPrice),
        },
      ],
    } as never);
    this.drawerOpen.set(false);
  }

  isDraft(row: SalesOrder): boolean {
    const s = String(row.status);
    return s === 'Draft' || s === '0';
  }

  isSubmitted(row: SalesOrder): boolean {
    const s = String(row.status);
    return s === 'Submitted' || s === '1';
  }

  canCancel(row: SalesOrder): boolean {
    const s = String(row.status);
    return s !== 'Cancelled' && s !== 'Approved' && s !== '3' && s !== '2';
  }
}
