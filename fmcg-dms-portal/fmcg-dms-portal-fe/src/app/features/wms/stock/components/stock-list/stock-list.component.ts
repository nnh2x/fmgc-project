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
import { StockStore } from '../../store/stock.store';
import { Stock } from '../../models/stock.model';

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
  ],
  templateUrl: './stock-list.component.html',
})
export class StockListComponent implements OnInit {
  readonly store = inject(StockStore);
  private readonly fb = inject(FormBuilder);

  readonly drawerOpen = signal(false);

  readonly columns = signal<BaseTableColumn<Stock>[]>([
    { key: 'sku', title: 'SKU', dataIndex: 'sku', width: 120 },
    { key: 'productName', title: 'Product', dataIndex: 'productName' },
    { key: 'onHand', title: 'On hand', dataIndex: 'onHand', width: 100 },
    { key: 'reserved', title: 'Reserved', dataIndex: 'reserved', width: 100 },
    { key: 'available', title: 'Available', dataIndex: 'available', width: 100 },
    { key: 'warehouseId', title: 'Warehouse', dataIndex: 'warehouseId', width: 220 }
  ]);

  readonly form = this.fb.nonNullable.group({
    warehouseId: ['', [Validators.required]],
    sku: ['', [Validators.required]],
    productName: ['', [Validators.required]],
    onHand: [0, [Validators.required]],
    lot: ['']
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
      warehouseId: v.warehouseId,
      sku: v.sku,
      productName: v.productName,
      onHand: Number(v.onHand),
      lot: v.lot || null,
    } as never);
    this.drawerOpen.set(false);
  }
}
