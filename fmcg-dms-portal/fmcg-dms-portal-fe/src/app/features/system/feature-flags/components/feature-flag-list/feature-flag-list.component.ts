import { AfterViewInit, ChangeDetectionStrategy, Component, OnInit, TemplateRef, inject, signal, viewChild } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { BaseButtonComponent, BaseDrawerComponent, BaseTableColumn, BaseTableComponent, PageContainerComponent, PageHeaderComponent,
  EntityDetailDrawerComponent,
} from '@shared/components';
import { FeatureFlagStore } from '../../store/feature-flag.store';
import { FeatureFlag } from '../../models/feature-flag.model';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

@Component({
  selector: 'app-feature-flag-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [ReactiveFormsModule, NzFormModule, NzInputModule, NzInputNumberModule, BaseTableComponent, BaseButtonComponent, BaseDrawerComponent, PageContainerComponent, PageHeaderComponent,
    EntityDetailDrawerComponent,
  ],
  templateUrl: './feature-flag-list.component.html',
})
export class FeatureFlagListComponent implements OnInit, AfterViewInit {
  readonly store = inject(FeatureFlagStore);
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
  private readonly actionTpl = viewChild.required<TemplateRef<{ row: FeatureFlag }>>('actionTpl');
  readonly columns = signal<BaseTableColumn<FeatureFlag>[]>([]);
  readonly form = this.fb.nonNullable.group({
    flagKey: ['AUTO_DMS_OMS', Validators.required],
    enabled: [1, Validators.required],
    description: ['']
  });
  ngOnInit(): void { this.store.load(); }
  ngAfterViewInit(): void {
    this.columns.set([
      { key: 'flagKey', title: 'Key', dataIndex: 'flagKey', width: 160 },
      { key: 'enabled', title: 'Enabled', dataIndex: 'enabled', width: 90 },
      { key: 'description', title: 'Mô tả', dataIndex: 'description', width: 200 },
      { key: 'actions', title: 'Thao tác', width: 220, align: 'center', hideable: false, fixed: 'right', cellTemplate: this.actionTpl() as never },
    ]);
  }
  openCreate(): void { this.form.reset(); this.drawerOpen.set(true); }
  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const v = this.form.getRawValue();
    this.store.create({
      flagKey: v.flagKey,
      enabled: Number(v.enabled) === 1,
      description: v.description || null
    } as never);
    this.drawerOpen.set(false);
  }
}
