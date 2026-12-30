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
} from '@shared/components';
import { TransferStore } from '../../store/transfer.store';
import { Transfer } from '../../models/transfer.model';

@Component({
  selector: 'app-transfer-list',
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
  templateUrl: './transfer-list.component.html',
})
export class TransferListComponent implements OnInit, AfterViewInit {
  readonly store = inject(TransferStore);
  private readonly fb = inject(FormBuilder);
  readonly drawerOpen = signal(false);
  private readonly actionTpl = viewChild<TemplateRef<{ $implicit: Transfer; row: Transfer }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<Transfer>[]>([
    { key: 'documentNo', title: 'Chứng từ', dataIndex: 'documentNo', width: 140 },
    { key: 'fromWarehouseId', title: 'Từ kho', dataIndex: 'fromWarehouseId', width: 200 },
    { key: 'toWarehouseId', title: 'Đến kho', dataIndex: 'toWarehouseId', width: 200 },
    { key: 'sku', title: 'SKU', dataIndex: 'sku', width: 100 },
    { key: 'quantity', title: 'Qty', dataIndex: 'quantity', width: 80 },
    { key: 'status', title: 'Status', dataIndex: 'status', width: 120 }
  ]);

  readonly form = this.fb.nonNullable.group({
    fromWarehouseId: ['', [Validators.required]],
    toWarehouseId: ['', [Validators.required]],
    documentNo: ['', [Validators.required]],
    sku: ['SKU-001', [Validators.required]],
    quantity: [5, [Validators.required]]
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
      fromWarehouseId: v.fromWarehouseId,
      toWarehouseId: v.toWarehouseId,
      documentNo: v.documentNo,
      sku: v.sku,
      quantity: Number(v.quantity)
    } as never);
    this.drawerOpen.set(false);
  }
}
