import {
  AfterViewInit, ChangeDetectionStrategy, Component, OnInit,
  TemplateRef, inject, signal, viewChild,
} from '@angular/core';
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
import { SalesTargetStore } from '../../store/target.store';
import { SalesTarget } from '../../models/target.model';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

@Component({
  selector: 'app-target-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule, NzFormModule, NzInputModule, NzInputNumberModule,
    BaseTableComponent, BaseButtonComponent, BaseDrawerComponent,
    PageContainerComponent, PageHeaderComponent,
    BaseSelectComponent,
    EntityDetailDrawerComponent,
  ],
  templateUrl: './target-list.component.html',
})
export class SalesTargetListComponent implements OnInit, AfterViewInit {
  readonly store = inject(SalesTargetStore);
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
  private readonly actionTpl = viewChild<TemplateRef<{ row: SalesTarget }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<SalesTarget>[]>([
    { key: 'period', title: 'Kỳ', dataIndex: 'period', width: 100 },
    { key: 'metric', title: 'Metric', dataIndex: 'metric', width: 100 },
    { key: 'targetValue', title: 'Target', dataIndex: 'targetValue', width: 100 },
    { key: 'actualValue', title: 'Actual', dataIndex: 'actualValue', width: 100 },
    { key: 'achievementRate', title: '%', dataIndex: 'achievementRate', width: 80 },
    { key: 'distributorId', title: 'NPP', width: 200, render: (r: any) => this.rel.distributor(r.distributorId, r.distributorName) }
  ]);

  readonly form = this.fb.nonNullable.group({
    period: ['2026-01', [Validators.required]],
    targetValue: [100000000, [Validators.required]],
    metric: ['REVENUE'],
    distributorId: ['']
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
      {
        key: 'actions', title: 'Thao tác', width: 240, align: 'center',
        hideable: false, fixed: 'right', cellTemplate: tpl as never,
      },
    ]);
  }

  openCreate(): void {
    this.form.reset();
    this.drawerOpen.set(true);
  }

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const v = this.form.getRawValue();
    this.store.create({
      period: v.period,
      targetValue: Number(v.targetValue),
      metric: v.metric || null,
      distributorId: v.distributorId || null
    } as never);
    this.drawerOpen.set(false);
  }

  doActual(row: SalesTarget): void {
    const raw = prompt('Actual value:', String(row.actualValue ?? 0));
    if (raw == null) return;
    this.store.setActual({ id: row.id, body: { actualValue: Number(raw) } });
  }
}
