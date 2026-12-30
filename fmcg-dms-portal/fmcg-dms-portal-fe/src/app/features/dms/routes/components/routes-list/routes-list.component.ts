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
} from '@shared/components';
import { RouteStore } from '../../store/route.store';
import { Route } from '../../models/route.model';

@Component({
  selector: 'app-routes-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule, NzFormModule, NzInputModule,
    BaseTableComponent, BaseButtonComponent, BaseDrawerComponent,
    PageContainerComponent, PageHeaderComponent,
  ],
  templateUrl: './routes-list.component.html',
})
export class RoutesListComponent implements OnInit, AfterViewInit {
  readonly store = inject(RouteStore);
  private readonly fb = inject(FormBuilder);
  readonly drawerOpen = signal(false);
  readonly editingId = signal<string | null>(null);
  private readonly actionTpl = viewChild<TemplateRef<{ row: Route }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<Route>[]>([
    { key: 'code', title: 'Mã', dataIndex: 'code', width: 120 },
    { key: 'name', title: 'Tên tuyến', dataIndex: 'name' },
    { key: 'distributorId', title: 'NPP', dataIndex: 'distributorId', width: 220 },
    { key: 'regionCode', title: 'Vùng', dataIndex: 'regionCode', width: 100 },
    { key: 'outletIds', title: 'Outlets', width: 80, render: (r) => String(r.outletIds?.length ?? 0) },
  ]);

  readonly form = this.fb.nonNullable.group({
    distributorId: ['', Validators.required],
    code: ['', Validators.required],
    name: ['', Validators.required],
    regionCode: [''],
    assignedSalesRepUserId: [''],
    outletIdsText: [''],
  });

  ngOnInit(): void { this.store.load(); }

  ngAfterViewInit(): void {
    const tpl = this.actionTpl();
    if (!tpl) return;
    this.columns.update((cols) => [
      ...cols.filter((c) => c.key !== 'actions'),
      { key: 'actions', title: 'Thao tác', width: 100, align: 'center', hideable: false, fixed: 'right', cellTemplate: tpl as never },
    ]);
  }

  private parseOutlets(text: string): string[] {
    return text.split(/[\s,;]+/).map((s) => s.trim()).filter(Boolean);
  }

  openCreate(): void {
    this.editingId.set(null);
    this.form.reset({ distributorId: '', code: '', name: '', regionCode: '', assignedSalesRepUserId: '', outletIdsText: '' });
    this.form.controls.code.enable();
    this.form.controls.distributorId.enable();
    this.drawerOpen.set(true);
  }

  openEdit(row: Route): void {
    this.editingId.set(row.id);
    this.form.reset({
      distributorId: row.distributorId || '',
      code: row.code || '',
      name: row.name || '',
      regionCode: row.regionCode || '',
      assignedSalesRepUserId: row.assignedSalesRepUserId || '',
      outletIdsText: (row.outletIds || []).join(', '),
    });
    this.form.controls.code.disable();
    this.form.controls.distributorId.disable();
    this.drawerOpen.set(true);
  }

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const v = this.form.getRawValue();
    const outletIds = this.parseOutlets(v.outletIdsText || '');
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
