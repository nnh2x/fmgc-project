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
import { CampaignStore } from '../../store/campaign.store';
import { Campaign } from '../../models/campaign.model';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

@Component({
  selector: 'app-campaign-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule, NzFormModule, NzInputModule, NzInputNumberModule,
    BaseTableComponent, BaseButtonComponent, BaseDrawerComponent,
    PageContainerComponent, PageHeaderComponent,
    EntityDetailDrawerComponent,
  ],
  templateUrl: './campaign-list.component.html',
})
export class CampaignListComponent implements OnInit, AfterViewInit {
  readonly store = inject(CampaignStore);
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
  private readonly actionTpl = viewChild.required<TemplateRef<{ row: Campaign }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<Campaign>[]>([]);

  readonly form = this.fb.nonNullable.group({
    code: ['', Validators.required],
    name: ['', Validators.required],
    brand: [''],
    budget: [10000000, Validators.required],
    objective: [''],
  });

  ngOnInit(): void { this.store.load(); }

  ngAfterViewInit(): void {
    this.columns.set([
      { key: 'code', title: 'Mã', dataIndex: 'code', width: 120 },
      { key: 'name', title: 'Tên chiến dịch', dataIndex: 'name' },
      { key: 'brand', title: 'Brand', dataIndex: 'brand', width: 120 },
      { key: 'status', title: 'Trạng thái', dataIndex: 'status', width: 130 },
      { key: 'budget', title: 'Budget', dataIndex: 'budget', width: 120 },
      { key: 'spent', title: 'Spent', dataIndex: 'spent', width: 120 },
      {
        key: 'actions', title: 'Thao tác', width: 280, align: 'center', hideable: false, fixed: 'right',
        cellTemplate: this.actionTpl() as never,
      },
    ]);
  }

  openCreate(): void {
    this.form.reset({ code: '', name: '', brand: '', budget: 10000000, objective: '' });
    this.drawerOpen.set(true);
  }

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const v = this.form.getRawValue();
    this.store.create({
      code: v.code,
      name: v.name,
      brand: v.brand || null,
      objective: v.objective || null,
      budget: Number(v.budget),
      startDateUtc: new Date().toISOString(),
      endDateUtc: new Date(Date.now() + 30 * 86400000).toISOString(),
    } as never);
    this.drawerOpen.set(false);
  }
}
