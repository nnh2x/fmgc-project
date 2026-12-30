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
import { InventoryItemStore } from '../../store/inventory-item.store';
import { InventoryItem } from '../../models/inventory-item.model';

@Component({
  selector: 'app-inventory-list',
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
  templateUrl: './inventory-list.component.html',
})
export class InventoryListComponent implements OnInit {
  readonly store = inject(InventoryItemStore);
  private readonly fb = inject(FormBuilder);
  readonly drawerOpen = signal(false);

  readonly columns = signal<BaseTableColumn<InventoryItem>[]>([
    { key: 'sku', title: 'SKU', dataIndex: 'sku', width: 120 },
    { key: 'productName', title: 'SP', dataIndex: 'productName' },
    { key: 'distributorId', title: 'NPP', dataIndex: 'distributorId', width: 220 },
    { key: 'onHandQty', title: 'Tồn', dataIndex: 'onHandQty', width: 100 },
    { key: 'availableQty', title: 'KH', dataIndex: 'availableQty', width: 100 }
  ]);

  readonly form = this.fb.nonNullable.group({
    distributorId: ['', [Validators.required]],
    sku: ['', [Validators.required]],
    productName: ['', [Validators.required]],
    onHandQty: ['0', [Validators.required]],
    uom: ['EA']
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
