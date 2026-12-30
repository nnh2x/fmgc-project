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
import { TradeBudgetStore } from '../../store/budget.store';
import { TradeBudget } from '../../models/budget.model';

@Component({
  selector: 'app-budget-list',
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
  templateUrl: './budget-list.component.html',
})
export class TradeBudgetListComponent implements OnInit {
  readonly store = inject(TradeBudgetStore);
  private readonly fb = inject(FormBuilder);

  readonly drawerOpen = signal(false);

  readonly columns = signal<BaseTableColumn<TradeBudget>[]>([
    { key: 'period', title: 'Period', dataIndex: 'period', width: 120 },
    { key: 'category', title: 'Category', dataIndex: 'category', width: 120 },
    { key: 'approvedBudget', title: 'Approved', dataIndex: 'approvedBudget', width: 140 },
    { key: 'committed', title: 'Committed', dataIndex: 'committed', width: 120 },
    { key: 'actual', title: 'Actual', dataIndex: 'actual', width: 120 },
    { key: 'available', title: 'Available', dataIndex: 'available', width: 120 }
  ]);

  readonly form = this.fb.nonNullable.group({
    period: ['2026-Q1', [Validators.required]],
    category: ['TRADE'],
    approvedBudget: [100000000, [Validators.required]]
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
    this.store.create({
      period: v.period,
      category: v.category || 'TRADE',
      approvedBudget: Number(v.approvedBudget),
    } as never);
    this.drawerOpen.set(false);
  }
}
