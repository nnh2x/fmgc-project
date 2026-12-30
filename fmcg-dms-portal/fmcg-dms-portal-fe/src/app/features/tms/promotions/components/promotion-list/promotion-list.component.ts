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
import { PromotionStore } from '../../store/promotion.store';
import { Promotion } from '../../models/promotion.model';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

@Component({
  selector: 'app-promotion-list',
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
  templateUrl: './promotion-list.component.html',
})
export class PromotionListComponent implements OnInit, AfterViewInit {
  readonly store = inject(PromotionStore);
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
  private readonly actionTpl = viewChild<TemplateRef<{ row: Promotion }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<Promotion>[]>([
    { key: 'code', title: 'Code', dataIndex: 'code', width: 120 },
    { key: 'name', title: 'Name', dataIndex: 'name' },
    { key: 'mechanism', title: 'Mechanism', dataIndex: 'mechanism', width: 120 },
    { key: 'value', title: 'Value', dataIndex: 'value', width: 100 },
    { key: 'status', title: 'Status', dataIndex: 'status', width: 120 },
    { key: 'usageCount', title: 'Usage', dataIndex: 'usageCount', width: 80 },
  ]);

  readonly form = this.fb.nonNullable.group({
    code: ['', [Validators.required]],
    name: ['', [Validators.required]],
    mechanism: ['PERCENT', [Validators.required]],
    value: [10],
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
        key: 'actions',
        title: 'Thao tác',
        width: 140,
        align: 'center',
        hideable: false,
        fixed: 'right',
        cellTemplate: tpl as never,
      },
    ]);
  }

  openCreate(): void {
    this.form.reset({ code: '', name: '', mechanism: 'PERCENT', value: 10 });
    this.drawerOpen.set(true);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const v = this.form.getRawValue();
    this.store.create({
      code: v.code,
      name: v.name,
      mechanism: v.mechanism,
      value: Number(v.value),
      startDateUtc: new Date().toISOString(),
      endDateUtc: new Date(Date.now() + 30 * 86400000).toISOString(),
    } as never);
    this.drawerOpen.set(false);
  }
}
