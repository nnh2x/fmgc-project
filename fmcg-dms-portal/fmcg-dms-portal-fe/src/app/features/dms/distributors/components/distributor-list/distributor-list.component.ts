import {
  AfterViewInit, ChangeDetectionStrategy, Component, OnInit,
  TemplateRef, inject, signal, viewChild,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import {
  BaseButtonComponent, BaseDrawerComponent, BaseTableColumn, BaseTableComponent,
  PageContainerComponent, PageHeaderComponent,
  EntityDetailDrawerComponent,
} from '@shared/components';
import { DistributorStore } from '../../store/distributor.store';
import { Distributor } from '../../models/distributor.model';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

@Component({
  selector: 'app-distributor-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule, ReactiveFormsModule, NzFormModule, NzInputModule,
    BaseTableComponent, BaseButtonComponent, BaseDrawerComponent,
    PageContainerComponent, PageHeaderComponent,
    EntityDetailDrawerComponent,
  ],
  templateUrl: './distributor-list.component.html',
})
export class DistributorListComponent implements OnInit, AfterViewInit {
  readonly store = inject(DistributorStore);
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
  readonly editingId = signal<string | null>(null);
  private readonly actionTpl = viewChild<TemplateRef<{ row: Distributor }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<Distributor>[]>([
    { key: 'code', title: 'Mã', dataIndex: 'code', width: 120 },
    { key: 'name', title: 'Tên NPP', dataIndex: 'name' },
    { key: 'regionCode', title: 'Vùng', dataIndex: 'regionCode', width: 100 },
    { key: 'phone', title: 'SĐT', dataIndex: 'phone', width: 140 },
    { key: 'email', title: 'Email', dataIndex: 'email', width: 200 },
  ]);

  readonly form = this.fb.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(64)]],
    name: ['', [Validators.required, Validators.maxLength(256)]],
    phone: [''],
    email: [''],
    regionCode: [''],
    address: [''],
    taxCode: [''],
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
        key: 'actions', title: 'Thao tác', width: 100, align: 'center', hideable: false, fixed: 'right',
        cellTemplate: tpl as never,
      },
    ]);
  }

  openCreate(): void {
    this.editingId.set(null);
    this.form.reset({ code: '', name: '', phone: '', email: '', regionCode: '', address: '', taxCode: '' });
    this.form.controls.code.enable();
    this.drawerOpen.set(true);
  }

  openEdit(row: Distributor): void {
    this.editingId.set(row.id);
    this.form.reset({
      code: row.code,
      name: row.name,
      phone: row.phone || '',
      email: row.email || '',
      regionCode: row.regionCode || '',
      address: row.address || '',
      taxCode: row.taxCode || '',
    });
    this.form.controls.code.disable();
    this.drawerOpen.set(true);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const v = this.form.getRawValue();
    const id = this.editingId();
    if (id) {
      this.store.update({
        id,
        body: {
          name: v.name,
          phone: v.phone || null,
          email: v.email || null,
          regionCode: v.regionCode || null,
          address: v.address || null,
          taxCode: v.taxCode || null,
        },
      });
    } else {
      this.store.create({
        code: v.code,
        name: v.name,
        phone: v.phone || null,
        email: v.email || null,
        regionCode: v.regionCode || null,
        address: v.address || null,
        taxCode: v.taxCode || null,
      });
    }
    this.drawerOpen.set(false);
  }
}
