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
} from '@shared/components';
import { ExecutionStore } from '../../store/execution.store';
import { Execution } from '../../models/execution.model';

@Component({
  selector: 'app-execution-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule, NzFormModule, NzInputModule, NzInputNumberModule,
    BaseTableComponent, BaseButtonComponent, BaseDrawerComponent,
    PageContainerComponent, PageHeaderComponent,
  ],
  templateUrl: './execution-list.component.html',
})
export class ExecutionListComponent implements OnInit, AfterViewInit {
  readonly store = inject(ExecutionStore);
  private readonly fb = inject(FormBuilder);
  readonly drawerOpen = signal(false);
  private readonly actionTpl = viewChild<TemplateRef<{ row: Execution }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<Execution>[]>([
    { key: 'title', title: 'Title', dataIndex: 'title', width: 200 },
    { key: 'assigneeUserId', title: 'Assignee', dataIndex: 'assigneeUserId', width: 220 },
    { key: 'status', title: 'Status', dataIndex: 'status', width: 120 },
    { key: 'complianceScore', title: 'Score', dataIndex: 'complianceScore', width: 80 },
    { key: 'campaignId', title: 'Campaign', dataIndex: 'campaignId', width: 200 }
  ]);

  readonly form = this.fb.nonNullable.group({
    title: ['', [Validators.required]],
    assigneeUserId: ['', [Validators.required]],
    campaignId: [''],
    outletId: [''],
    checklistJson: ['{}']
  });

  ngOnInit(): void { this.store.load(); }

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
