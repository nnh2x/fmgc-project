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
  EntityDetailDrawerComponent,
} from '@shared/components';
import { WmsWarehouseStore } from '../../store/warehouse.store';
import { WmsWarehouse } from '../../models/warehouse.model';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

@Component({
  selector: 'app-warehouse-list',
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
    EntityDetailDrawerComponent,
  ],
  templateUrl: './warehouse-list.component.html',
})
export class WmsWarehouseListComponent implements OnInit {
  readonly store = inject(WmsWarehouseStore);
  readonly rel = inject(RelationLookupService);

  readonly detailOpen = signal(false);
  readonly detailRow = signal<Record<string, unknown> | null>(null);
  detailTitle(): string {
    const r = this.detailRow();
    if (!r) return 'Chi tiết';
    const keys = ['orderNumber', 'fulfillmentNumber', 'shipmentNumber', 'returnNumber', 'claimNumber', 'documentNo', 'code', 'name', 'title', 'flagKey'];
    for (const k of keys) {
      if (r[k]) return `Chi tiết — ${r[k]}`;
    }
    return 'Chi tiết';
  }
  openDetail(row: unknown): void {
    void this.rel?.ensureLoaded?.();
    this.detailRow.set((row || {}) as Record<string, unknown>);
    this.detailOpen.set(true);
  }

  private readonly fb = inject(FormBuilder);

  readonly drawerOpen = signal(false);

  readonly columns = signal<BaseTableColumn<WmsWarehouse>[]>([
    { key: 'code', title: 'Code', dataIndex: 'code', width: 120 },
    { key: 'name', title: 'Name', dataIndex: 'name' },
    { key: 'address', title: 'Address', dataIndex: 'address' }
  ]);

  readonly form = this.fb.nonNullable.group({
    code: ['', [Validators.required]],
    name: ['', [Validators.required]],
    address: ['']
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
