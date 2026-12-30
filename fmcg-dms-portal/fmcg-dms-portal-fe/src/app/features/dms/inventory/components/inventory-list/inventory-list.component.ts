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
} from '@shared/components';
import { InventoryItemStore } from '../../store/inventory-item.store';
import { InventoryItem } from '../../models/inventory-item.model';

@Component({
  selector: 'app-inventory-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule, NzFormModule, NzInputModule, NzInputNumberModule,
    BaseTableComponent, BaseButtonComponent, BaseDrawerComponent,
    PageContainerComponent, PageHeaderComponent,
  ],
  templateUrl: './inventory-list.component.html',
})
export class InventoryListComponent implements OnInit, AfterViewInit {
  readonly store = inject(InventoryItemStore);
  private readonly fb = inject(FormBuilder);
  readonly drawerOpen = signal(false);
  private readonly actionTpl = viewChild<TemplateRef<{ row: InventoryItem }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<InventoryItem>[]>([
    { key: 'sku', title: 'SKU', dataIndex: 'sku', width: 120 },
    { key: 'productName', title: 'SP', dataIndex: 'productName' },
    { key: 'onHandQty', title: 'On hand', dataIndex: 'onHandQty', width: 100 },
    { key: 'reservedQty', title: 'Reserved', dataIndex: 'reservedQty', width: 100 },
    { key: 'availableQty', title: 'Available', dataIndex: 'availableQty', width: 100 },
    { key: 'distributorId', title: 'NPP', dataIndex: 'distributorId', width: 220 },
  ]);

  readonly form = this.fb.nonNullable.group({
    distributorId: ['', Validators.required],
    sku: ['SKU-001', Validators.required],
    productName: ['Demo', Validators.required],
    onHandQty: [0, Validators.required],
    uom: ['EA'],
  });

  ngOnInit(): void { this.store.load(); }

  ngAfterViewInit(): void {
    const tpl = this.actionTpl();
    if (!tpl) return;
    this.columns.update((cols) => [
      ...cols.filter((c) => c.key !== 'actions'),
      { key: 'actions', title: 'Thao tác', width: 120, align: 'center', hideable: false, fixed: 'right', cellTemplate: tpl as never },
    ]);
  }

  openCreate(): void {
    this.form.reset({ distributorId: '', sku: 'SKU-001', productName: 'Demo', onHandQty: 0, uom: 'EA' });
    this.drawerOpen.set(true);
  }

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const v = this.form.getRawValue();
    this.store.create({
      distributorId: v.distributorId,
      sku: v.sku,
      productName: v.productName,
      onHandQty: Number(v.onHandQty),
      uom: v.uom || 'EA',
    } as never);
    this.drawerOpen.set(false);
  }

  adjust(row: InventoryItem): void {
    const raw = prompt('Delta (+/-):', '0');
    if (raw == null) return;
    const delta = Number(raw);
    if (!delta) return;
    this.store.adjust({ id: row.id, delta });
  }
}
