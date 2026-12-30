import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import {
  BaseButtonComponent, BaseDrawerComponent, BaseTableColumn, BaseTableComponent,
  PageContainerComponent, PageHeaderComponent,
  BaseSelectComponent,
  EntityDetailDrawerComponent,
} from '@shared/components';
import { CreditLimitStore } from '../../store/credit.store';
import { CreditLimit } from '../../models/credit.model';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

@Component({
  selector: 'app-credit-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule, NzFormModule, NzInputModule, NzInputNumberModule,
    BaseTableComponent, BaseButtonComponent, BaseDrawerComponent,
    PageContainerComponent, PageHeaderComponent,
    BaseSelectComponent,
    EntityDetailDrawerComponent,
  ],
  templateUrl: './credit-list.component.html',
})
export class CreditLimitListComponent implements OnInit {
  readonly store = inject(CreditLimitStore);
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

  readonly columns = signal<BaseTableColumn<CreditLimit>[]>([
    { key: 'distributorId', title: 'NPP', width: 200, render: (r: any) => this.rel.distributor(r.distributorId, r.distributorName) },
    { key: 'limitAmount', title: 'Limit', dataIndex: 'limitAmount', width: 120 },
    { key: 'outstandingAmount', title: 'Outstanding', dataIndex: 'outstandingAmount', width: 120 },
    { key: 'available', title: 'Available', dataIndex: 'available', width: 120 },
    { key: 'currency', title: 'CCY', dataIndex: 'currency', width: 80 },
  ]);

  readonly lookupForm = this.fb.nonNullable.group({
    distributorId: ['', Validators.required],
  });

  readonly form = this.fb.nonNullable.group({
    distributorId: ['', Validators.required],
    limitAmount: [100000000, Validators.required],
    outstandingAmount: [0],
    currency: ['VND'],
  });

  ngOnInit(): void {
    void this.rel.ensureLoaded().then(() => this.columns.update((c) => c.map((x) => ({ ...x }))));}

  lookup(): void {
    if (this.lookupForm.invalid) return;
    this.store.setLookup(this.lookupForm.getRawValue().distributorId);
  }

  openCreate(): void {
    this.form.reset({
      distributorId: this.lookupForm.getRawValue().distributorId || '',
      limitAmount: 100000000,
      outstandingAmount: 0,
      currency: 'VND',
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
      distributorId: v.distributorId,
      limitAmount: Number(v.limitAmount),
      outstandingAmount: Number(v.outstandingAmount ?? 0),
      currency: v.currency || 'VND',
    } as never);
    this.drawerOpen.set(false);
  }
}
