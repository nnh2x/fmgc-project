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
import { ExecutionStore } from '../../store/execution.store';
import { Execution } from '../../models/execution.model';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

@Component({
  selector: 'app-execution-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule, NzFormModule, NzInputModule, NzInputNumberModule,
    BaseTableComponent, BaseButtonComponent, BaseDrawerComponent,
    PageContainerComponent, PageHeaderComponent,
    BaseSelectComponent,
    EntityDetailDrawerComponent,
  ],
  templateUrl: './execution-list.component.html',
})
export class ExecutionListComponent implements OnInit, AfterViewInit {
  readonly store = inject(ExecutionStore);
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

  /** Cascade outlet dropdown by selected NPP */
  readonly selectedDistId = signal<string>('');
  outletSelectOptions() {
    return this.rel.outletOptions();
  }
  onDistributorPicked(id: unknown): void {
    const v = id == null ? '' : String(id);
    this.selectedDistId.set(v);
    if ((this.form as any)?.controls?.outletId) {
      this.form.patchValue({ outletId: '' } as never);
    }
  }

  private readonly fb = inject(FormBuilder);
  readonly drawerOpen = signal(false);
  private readonly actionTpl = viewChild<TemplateRef<{ row: Execution }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<Execution>[]>([
    { key: 'title', title: 'Title', dataIndex: 'title', width: 200 },
    { key: 'assigneeUserId', title: 'Assignee', width: 200, render: (r: any) => this.rel.user(r.assigneeUserId, r.assigneeName) },
    { key: 'status', title: 'Status', dataIndex: 'status', width: 120 },
    { key: 'complianceScore', title: 'Score', dataIndex: 'complianceScore', width: 80 },
    { key: 'campaignId', title: 'Campaign', width: 200, render: (r: any) => this.rel.campaign(r.campaignId, r.campaignName) }
  ]);

  readonly form = this.fb.nonNullable.group({
    title: ['', [Validators.required]],
    assigneeUserId: ['', [Validators.required]],
    campaignId: [''],
    outletId: [''],
    checklistJson: ['{}']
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
    this.selectedDistId.set('');

    this.form.reset();
    this.drawerOpen.set(true);
  }

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const v = this.form.getRawValue();
    this.store.create({
      title: v.title,
      assigneeUserId: v.assigneeUserId,
      campaignId: v.campaignId || null,
      outletId: v.outletId || null,
      checklistJson: v.checklistJson || null
    } as never);
    this.drawerOpen.set(false);
  }

  doSubmit(row: Execution): void {
    const raw = prompt('Actual value:', String(row.complianceScore ?? 0));
    if (raw == null) return;
    this.store.submit({ id: row.id, body: { complianceScore: Number(raw) } });
  }
}
