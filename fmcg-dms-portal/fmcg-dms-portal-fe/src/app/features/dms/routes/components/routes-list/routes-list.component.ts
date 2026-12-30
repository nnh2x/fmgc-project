import {
  AfterViewInit, ChangeDetectionStrategy, Component, OnInit,
  TemplateRef, inject, signal, viewChild,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import {
  BaseButtonComponent, BaseDrawerComponent, BaseTableColumn, BaseTableComponent,
  PageContainerComponent, PageHeaderComponent,
  BaseSelectComponent,
  EntityDetailDrawerComponent,
} from '@shared/components';
import { RouteStore } from '../../store/route.store';
import { Route } from '../../models/route.model';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

@Component({
  selector: 'app-routes-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule, NzFormModule, NzInputModule,
    BaseTableComponent, BaseButtonComponent, BaseDrawerComponent,
    PageContainerComponent, PageHeaderComponent,
    BaseSelectComponent,
    EntityDetailDrawerComponent,
  ],
  templateUrl: './routes-list.component.html',
})
export class RoutesListComponent implements OnInit, AfterViewInit {
  readonly store = inject(RouteStore);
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
  private readonly actionTpl = viewChild<TemplateRef<{ row: Route }>>('actionTpl');

  readonly selectedDistId = signal<string>('');

  readonly columns = signal<BaseTableColumn<Route>[]>([
    { key: 'code', title: 'Mã', dataIndex: 'code', width: 120 },
    { key: 'name', title: 'Tên tuyến', dataIndex: 'name' },
    { key: 'distributorId', title: 'NPP', width: 200, render: (r: any) => this.rel.distributor(r.distributorId, r.distributorName) },
    { key: 'regionCode', title: 'Vùng', dataIndex: 'regionCode', width: 100 },
    {
      key: 'outletIds',
      title: 'Outlets',
      width: 220,
      ellipsis: true,
      render: (r) => this.formatOutletCodes(r.outletIds),
    },
  ]);

  readonly form = this.fb.nonNullable.group({
    distributorId: ['', Validators.required],
    code: ['', Validators.required],
    name: ['', Validators.required],
    regionCode: [''],
    assignedSalesRepUserId: [''],
    outletIds: [[] as string[]],
  });

  /** Outlets filtered by selected NPP — label = code — name */
  outletSelectOptions() {
    return this.rel.outletOptionsFor(this.selectedDistId() || this.form.getRawValue().distributorId);
  }

  onDistributorPicked(id: unknown): void {
    const v = id == null ? '' : String(id);
    this.selectedDistId.set(v);
    this.form.patchValue({ outletIds: [] });
  }

  formatOutletCodes(ids?: string[] | null): string {
    if (!ids?.length) return '—';
    const labels = ids.map((id) => {
      const opt = this.rel.outlets().find((o) => o.id === id);
      return opt?.code || opt?.label || this.rel.outlet(id);
    });
    const head = labels.slice(0, 3).join(', ');
    return labels.length > 3 ? `${head} (+${labels.length - 3})` : head;
  }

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
    this.selectedDistId.set('');
    this.form.reset({
      distributorId: '',
      code: '',
      name: '',
      regionCode: '',
      assignedSalesRepUserId: '',
      outletIds: [],
    });
    this.form.controls.code.enable();
    this.form.controls.distributorId.enable();
    this.drawerOpen.set(true);
  }

  openEdit(row: Route): void {
    this.editingId.set(row.id);
    this.selectedDistId.set(row.distributorId || '');
    this.form.reset({
      distributorId: row.distributorId || '',
      code: row.code || '',
      name: row.name || '',
      regionCode: row.regionCode || '',
      assignedSalesRepUserId: row.assignedSalesRepUserId || '',
      outletIds: [...(row.outletIds || [])],
    });
    this.form.controls.code.disable();
    this.form.controls.distributorId.disable();
    this.drawerOpen.set(true);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const v = this.form.getRawValue();
    const outletIds = Array.isArray(v.outletIds) ? v.outletIds.filter(Boolean) : [];
    const id = this.editingId();
    if (id) {
      this.store.update({
        id,
        body: {
          name: v.name,
          regionCode: v.regionCode || null,
          assignedSalesRepUserId: v.assignedSalesRepUserId || null,
          outletIds,
        },
      });
    } else {
      this.store.create({
        distributorId: v.distributorId,
        code: v.code,
        name: v.name,
        regionCode: v.regionCode || null,
        assignedSalesRepUserId: v.assignedSalesRepUserId || null,
        outletIds: outletIds.length ? outletIds : null,
      });
    }
    this.drawerOpen.set(false);
  }
}
