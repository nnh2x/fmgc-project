import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  OnInit,
  TemplateRef,
  inject,
  signal,
  viewChild,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import {
  BaseButtonComponent,
  BaseDrawerComponent,
  BaseSelectComponent,
  BaseTableColumn,
  BaseTableComponent,
  EntityDetailDrawerComponent,
  PageContainerComponent,
  PageHeaderComponent,
} from '@shared/components';
import { CreditLimitStore } from '../../store/credit.store';
import { CreditLimit } from '../../models/credit.model';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

@Component({
  selector: 'app-credit-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule,
    NzFormModule,
    NzInputNumberModule,
    BaseTableComponent,
    BaseButtonComponent,
    BaseDrawerComponent,
    BaseSelectComponent,
    PageContainerComponent,
    PageHeaderComponent,
    EntityDetailDrawerComponent,
  ],
  templateUrl: './credit-list.component.html',
  styleUrl: './credit-list.component.scss',
})
export class CreditLimitListComponent implements OnInit, AfterViewInit {
  readonly store = inject(CreditLimitStore);
  readonly rel = inject(RelationLookupService);
  private readonly fb = inject(FormBuilder);

  readonly detailOpen = signal(false);
  readonly detailRow = signal<Record<string, unknown> | null>(null);
  readonly drawerOpen = signal(false);
  private readonly actionTpl = viewChild<TemplateRef<{ row: CreditLimit }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<CreditLimit>[]>([]);

  readonly filterForm = this.fb.nonNullable.group({
    distributorId: [''],
  });

  readonly form = this.fb.nonNullable.group({
    distributorId: ['', Validators.required],
    limitAmount: [100_000_000, Validators.required],
    outstandingAmount: [0],
    currency: ['VND'],
  });

  ngOnInit(): void {
    void this.rel.ensureLoaded().then(() => this.buildColumns());
    this.store.load();
  }

  ngAfterViewInit(): void {
    this.buildColumns();
  }

  private buildColumns(): void {
    const tpl = this.actionTpl();
    this.columns.set([
      {
        key: 'distributorId',
        title: 'NPP',
        width: 240,
        render: (r: CreditLimit) =>
          this.rel.distributor((r as any).distributorId, (r as any).distributorName),
      },
      {
        key: 'limitAmount',
        title: 'Hạn mức',
        width: 140,
        align: 'right',
        render: (r) => this.money((r as any).limitAmount, (r as any).currency),
      },
      {
        key: 'outstandingAmount',
        title: 'Dư nợ',
        width: 140,
        align: 'right',
        render: (r) => this.money((r as any).outstandingAmount, (r as any).currency),
      },
      {
        key: 'available',
        title: 'Còn lại',
        width: 140,
        align: 'right',
        render: (r) => this.money((r as any).available, (r as any).currency),
      },
      { key: 'currency', title: 'Đơn vị', dataIndex: 'currency' as never, width: 90, align: 'center' },
      ...(tpl
        ? [
            {
              key: 'actions',
              title: 'Thao tác',
              width: 140,
              align: 'center' as const,
              hideable: false,
              fixed: 'right' as const,
              cellTemplate: tpl as never,
            },
          ]
        : []),
    ]);
  }

  money(v: unknown, ccy?: string): string {
    const n = Number(v ?? 0);
    try {
      return n.toLocaleString('vi-VN') + (ccy ? ` ${ccy}` : '');
    } catch {
      return String(v ?? 0);
    }
  }

  detailTitle(): string {
    const r = this.detailRow();
    if (!r) return 'Chi tiết hạn mức';
    const name = this.rel.distributor(r['distributorId'] as string, r['distributorName'] as string);
    return name && name !== '—' ? `Hạn mức — ${name}` : 'Chi tiết hạn mức';
  }

  openDetail(row: unknown): void {
    void this.rel.ensureLoaded();
    this.detailRow.set((row || {}) as Record<string, unknown>);
    this.detailOpen.set(true);
  }

  applyFilter(): void {
    const id = this.filterForm.getRawValue().distributorId || null;
    this.store.setFilter(id);
  }

  clearFilter(): void {
    this.filterForm.reset({ distributorId: '' });
    this.store.setFilter(null);
  }

  openCreate(row?: CreditLimit | null): void {
    const dist =
      (row as any)?.distributorId ||
      this.filterForm.getRawValue().distributorId ||
      this.rel.distributors()[0]?.id ||
      '';
    this.form.reset({
      distributorId: dist,
      limitAmount: (row as any)?.limitAmount ?? 100_000_000,
      outstandingAmount: (row as any)?.outstandingAmount ?? 0,
      currency: (row as any)?.currency || 'VND',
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
