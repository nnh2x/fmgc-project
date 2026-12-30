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
import {
  BaseButtonComponent,
  BaseDrawerComponent,
  BaseTableColumn,
  BaseTableComponent,
  PageContainerComponent,
  PageHeaderComponent,
} from '@shared/components';
import { ShipmentStore } from '../../store/shipment.store';
import { Shipment } from '../../models/shipment.model';

@Component({
  selector: 'app-shipment-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule,
    NzFormModule,
    NzInputModule,
    BaseTableComponent,
    BaseButtonComponent,
    BaseDrawerComponent,
    PageContainerComponent,
    PageHeaderComponent,
  ],
  templateUrl: './shipment-list.component.html',
})
export class ShipmentListComponent implements OnInit, AfterViewInit {
  readonly store = inject(ShipmentStore);
  private readonly fb = inject(FormBuilder);
  readonly drawerOpen = signal(false);
  readonly podOpen = signal(false);
  readonly podShipmentId = signal<string | null>(null);
  private readonly actionTpl = viewChild<TemplateRef<{ row: Shipment }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<Shipment>[]>([
    { key: 'shipmentNumber', title: 'Shipment #', dataIndex: 'shipmentNumber', width: 140 },
    { key: 'carrier', title: 'Carrier', dataIndex: 'carrier', width: 120 },
    { key: 'trackingNumber', title: 'Tracking', dataIndex: 'trackingNumber', width: 160 },
    { key: 'status', title: 'Status', dataIndex: 'status', width: 140 },
    { key: 'orderId', title: 'Order Id', dataIndex: 'orderId', width: 220 },
  ]);

  readonly form = this.fb.nonNullable.group({
    orderId: ['', [Validators.required]],
    shipmentNumber: ['', [Validators.required]],
    carrier: ['GHN', [Validators.required]],
    trackingNumber: [''],
  });

  readonly podForm = this.fb.nonNullable.group({
    podNote: ['Delivered OK', [Validators.required]],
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
        width: 360,
        align: 'center',
        hideable: false,
        fixed: 'right',
        cellTemplate: tpl as never,
      },
    ]);
  }

  openCreate(): void {
    this.form.reset({ orderId: '', shipmentNumber: '', carrier: 'GHN', trackingNumber: '' });
    this.drawerOpen.set(true);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.store.create(this.form.getRawValue() as never);
    this.drawerOpen.set(false);
  }

  setStatus(row: Shipment, status: string): void {
    if (status === 'Delivered') {
      this.podShipmentId.set(row.id);
      this.podForm.reset({ podNote: 'Delivered OK' });
      this.podOpen.set(true);
      return;
    }
    this.store.updateStatus({ id: row.id, status });
  }

  confirmPod(): void {
    if (!this.podShipmentId() || this.podForm.invalid) return;
    this.store.updateStatus({
      id: this.podShipmentId()!,
      status: 'Delivered',
      podNote: this.podForm.getRawValue().podNote,
    });
    this.podOpen.set(false);
  }
}
