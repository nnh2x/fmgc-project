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
  BaseSelectComponent,
  EntityDetailDrawerComponent,
} from '@shared/components';
import { OutletStore } from '../../store/outlet.store';
import { Outlet } from '../../models/outlet.model';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

@Component({
  selector: 'app-outlets-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule, ReactiveFormsModule, NzFormModule, NzInputModule,
    BaseTableComponent, BaseButtonComponent, BaseDrawerComponent,
    PageContainerComponent, PageHeaderComponent,
    BaseSelectComponent,
    EntityDetailDrawerComponent,
  ],
  templateUrl: './outlets-list.component.html',
})
export class OutletsListComponent implements OnInit, AfterViewInit {
  readonly store = inject(OutletStore);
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
  private readonly actionTpl = viewChild<TemplateRef<{ row: Outlet }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<Outlet>[]>([
    { key: 'code', title: 'Mã', dataIndex: 'code', width: 120 },
    { key: 'name', title: 'Tên', dataIndex: 'name' },
    { key: 'distributorId', title: 'NPP', width: 200, render: (r: any) => this.rel.distributor(r.distributorId, r.distributorName) },
    { key: 'regionCode', title: 'Vùng', dataIndex: 'regionCode', width: 100 },
    { key: 'phone', title: 'SĐT', dataIndex: 'phone', width: 140 },
  ]);

  readonly form = this.fb.nonNullable.group({
    distributorId: ['', [Validators.required]],
    code: ['', [Validators.required]],
    name: ['', [Validators.required]],
    regionCode: [''],
    areaCode: [''],
    phone: [''],
    address: [''],
  });

  ngOnInit(): void {
    void this.rel.ensureLoaded().then(() => this.columns.update((c) => c.map((x) => ({ ...x }))));
    this.store.load();
  }

  ngAfterViewInit(): void {
    const tpl = this.actionTpl();
    if (!tpl) return;
    this.columns.update((cols) => [
      ...cols.filter((c) => c.key !== 'actions'),
      { key: 'actions', title: 'Thao tác', width: 100, align: 'center', hideable: false, fixed: 'right', cellTemplate: tpl as never },
    ]);
  }

  openCreate(): void {
    this.editingId.set(null);
    this.form.reset({ distributorId: '', code: '', name: '', regionCode: '', areaCode: '', phone: '', address: '' });
    this.form.controls.code.enable();
    this.form.controls.distributorId.enable();
    this.drawerOpen.set(true);
  }

  openEdit(row: Outlet): void {
    this.editingId.set(row.id);
    this.form.reset({
      distributorId: (row as any).distributorId || '',
      code: (row as any).code || '',
      name: (row as any).name || '',
      regionCode: (row as any).regionCode || '',
      areaCode: (row as any).areaCode || '',
      phone: (row as any).phone || '',
      address: (row as any).address || '',
    });
    this.form.controls.code.disable();
    this.form.controls.distributorId.disable();
    this.drawerOpen.set(true);
  }

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const v = this.form.getRawValue();
    const id = this.editingId();
    if (id) {
      this.store.update({
        id,
        body: {
          name: v.name,
          phone: v.phone || null,
          address: v.address || null,
          regionCode: v.regionCode || null,
          areaCode: v.areaCode || null,
        },
      });
    } else {
      this.store.create(v as never);
    }
    this.drawerOpen.set(false);
  }
}
