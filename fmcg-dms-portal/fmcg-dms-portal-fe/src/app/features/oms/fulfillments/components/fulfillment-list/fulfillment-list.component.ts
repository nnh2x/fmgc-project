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
import { FulfillmentStore } from '../../store/fulfillment.store';
import { Fulfillment } from '../../models/fulfillment.model';

@Component({
  selector: 'app-fulfillment-list',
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
  templateUrl: './fulfillment-list.component.html',
})
export class FulfillmentListComponent implements OnInit, AfterViewInit {
  readonly store = inject(FulfillmentStore);
  private readonly fb = inject(FormBuilder);
  readonly drawerOpen = signal(false);
  private readonly actionTpl = viewChild<TemplateRef<{ $implicit: Fulfillment; row: Fulfillment }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<Fulfillment>[]>([
    { key: 'fulfillmentNumber', title: 'Số phiếu', dataIndex: 'fulfillmentNumber', width: 140 },
    { key: 'orderId', title: 'Order Id', dataIndex: 'orderId', width: 220 },
    { key: 'warehouseId', title: 'Kho', dataIndex: 'warehouseId', width: 220 },
    { key: 'status', title: 'Status', dataIndex: 'status', width: 120 }
  ]);

  readonly form = this.fb.nonNullable.group({
    orderId: ['', [Validators.required]],
    warehouseId: ['', [Validators.required]],
    fulfillmentNumber: ['', [Validators.required]]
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
      orderId: v.orderId,
      warehouseId: v.warehouseId,
      fulfillmentNumber: v.fulfillmentNumber
    } as never);
    this.drawerOpen.set(false);
  }
}
