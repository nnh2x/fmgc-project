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
    NzInputNumberModule,
    BaseTableComponent,
    BaseButtonComponent,
    BaseDrawerComponent,
    PageContainerComponent,
    PageHeaderComponent,
  ],
  templateUrl: './shipment-list.component.html',
})
export class ShipmentListComponent implements OnInit {
  readonly store = inject(ShipmentStore);
  private readonly fb = inject(FormBuilder);

  readonly drawerOpen = signal(false);

  readonly columns = signal<BaseTableColumn<Shipment>[]>([
    { key: 'shipmentNumber', title: 'Shipment #', dataIndex: 'shipmentNumber', width: 140 },
    { key: 'carrier', title: 'Carrier', dataIndex: 'carrier', width: 120 },
    { key: 'trackingNumber', title: 'Tracking', dataIndex: 'trackingNumber', width: 160 },
    { key: 'status', title: 'Status', dataIndex: 'status', width: 120 },
    { key: 'orderId', title: 'Order Id', dataIndex: 'orderId', width: 220 }
  ]);

  readonly form = this.fb.nonNullable.group({
    orderId: ['', [Validators.required]],
    shipmentNumber: ['', [Validators.required]],
    carrier: ['GHN', [Validators.required]],
    trackingNumber: ['']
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
    this.store.create(v as never);
    this.drawerOpen.set(false);
  }
}
