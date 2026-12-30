import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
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
    BaseTableComponent,
    BaseButtonComponent,
    BaseDrawerComponent,
    PageContainerComponent,
    PageHeaderComponent,
  ],
  templateUrl: './sales-orders-list.component.html',
})
export class SalesOrdersListComponent implements OnInit {
  readonly store = inject(SalesOrderStore);
  private readonly fb = inject(FormBuilder);
  readonly drawerOpen = signal(false);

  readonly columns = signal<BaseTableColumn<SalesOrder>[]>([
    { key: 'orderNumber', title: 'Số ĐH', dataIndex: 'orderNumber', width: 140 },
    { key: 'distributorId', title: 'NPP', dataIndex: 'distributorId', width: 220 },
    { key: 'outletId', title: 'Outlet', dataIndex: 'outletId', width: 220 },
    { key: 'status', title: 'TT', dataIndex: 'status', width: 100 },
    { key: 'totalAmount', title: 'Tổng', dataIndex: 'totalAmount', width: 120 }
  ]);

  readonly form = this.fb.nonNullable.group({
    distributorId: ['', [Validators.required]],
    outletId: ['', [Validators.required]],
    orderNumber: ['', [Validators.required]],
    notes: ['']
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
    this.store.create(this.form.getRawValue() as any);
    this.drawerOpen.set(false);
  }
}
