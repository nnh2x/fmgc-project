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
  EntityDetailDrawerComponent,
} from '@shared/components';
import { TradeBudgetStore } from '../../store/budget.store';
import { TradeBudget } from '../../models/budget.model';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

@Component({
  selector: 'app-budget-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule, NzFormModule, NzInputModule, NzInputNumberModule,
    BaseTableComponent, BaseButtonComponent, BaseDrawerComponent,
    PageContainerComponent, PageHeaderComponent,
    EntityDetailDrawerComponent,
  ],
  templateUrl: './budget-list.component.html',
})
export class TradeBudgetListComponent implements OnInit, AfterViewInit {
  readonly store = inject(TradeBudgetStore);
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
  private readonly actionTpl = viewChild.required<TemplateRef<{ row: TradeBudget }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<TradeBudget>[]>([]);

  readonly form = this.fb.nonNullable.group({
    period: ['2026-Q1', Validators.required],
    category: ['TRADE'],
    approvedBudget: [100000000, Validators.required],
  });

  ngOnInit(): void { this.store.load(); }

  ngAfterViewInit(): void {
    this.columns.set([
      { key: 'period', title: 'Kỳ', dataIndex: 'period', width: 120 },
      { key: 'category', title: 'Hạng mục', dataIndex: 'category', width: 120 },
      { key: 'approvedBudget', title: 'Approved', dataIndex: 'approvedBudget', width: 130 },
      { key: 'committed', title: 'Committed', dataIndex: 'committed', width: 120 },
      { key: 'actual', title: 'Actual', dataIndex: 'actual', width: 120 },
      { key: 'available', title: 'Available', dataIndex: 'available', width: 120 },
      {
        key: 'actions', title: 'Thao tác', width: 220, align: 'center', hideable: false, fixed: 'right',
        cellTemplate: this.actionTpl() as never,
      },
    ]);
  }

  openCreate(): void {
    this.form.reset({ period: '2026-Q1', category: 'TRADE', approvedBudget: 100000000 });
    this.drawerOpen.set(true);
  }

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const v = this.form.getRawValue();
    this.store.create({
      period: v.period,
      category: v.category || 'TRADE',
      approvedBudget: Number(v.approvedBudget),
    } as never);
    this.drawerOpen.set(false);
  }

  commit(row: TradeBudget): void {
    const raw = prompt('Số tiền commit:', '0');
    if (raw == null) return;
    const amount = Number(raw);
    if (amount <= 0) return;
    this.store.commit({ id: row.id, amount });
  }

  actual(row: TradeBudget): void {
    const raw = prompt('Số tiền actual (chi thật):', '0');
    if (raw == null) return;
    const amount = Number(raw);
    if (amount <= 0) return;
    this.store.postActual({ id: row.id, amount });
  }
}
