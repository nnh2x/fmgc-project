import {
  AfterViewInit, ChangeDetectionStrategy, Component, TemplateRef, inject, signal, viewChild,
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
import { UserScopeStore } from '../../store/scope.store';
import { UserScope } from '../../models/scope.model';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

@Component({
  selector: 'app-scope-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule, NzFormModule, NzInputModule, NzInputNumberModule,
    BaseTableComponent, BaseButtonComponent, BaseDrawerComponent,
    PageContainerComponent, PageHeaderComponent,
    BaseSelectComponent,
    EntityDetailDrawerComponent,
  ],
  templateUrl: './scope-list.component.html',
})
export class UserScopeListComponent implements AfterViewInit {
  readonly store = inject(UserScopeStore);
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
  private readonly actionTpl = viewChild<TemplateRef<{ row: UserScope }>>('actionTpl');

  constructor() {
    void this.rel.ensureLoaded().then(() => this.columns.update((c) => c.map((x) => ({ ...x }))));
  }

  readonly columns = signal<BaseTableColumn<UserScope>[]>([
    { key: 'scopeType', title: 'Type', dataIndex: 'scopeType', width: 100 },
    { key: 'scopeKey', title: 'Key', dataIndex: 'scopeKey', width: 140 },
    { key: 'scopeEntityId', title: 'Entity', width: 200, render: (r: any) => this.rel.distributor(r.scopeEntityId, r.scopeEntityName) },
    { key: 'isActive', title: 'Active', dataIndex: 'isActive', width: 90 },
    { key: 'userId', title: 'User', width: 200, render: (r: any) => this.rel.user(r.userId, r.userName) },
  ]);

  readonly lookupForm = this.fb.nonNullable.group({ userId: ['', Validators.required] });
  readonly form = this.fb.nonNullable.group({
    userId: ['', Validators.required],
    scopeType: [1, Validators.required],
    scopeKey: [''],
    scopeEntityId: [''],
  });

  ngAfterViewInit(): void {
    const tpl = this.actionTpl();
    if (!tpl) return;
    this.columns.update((cols) => [
      ...cols.filter((c) => c.key !== 'actions'),
      {
        key: 'actions', title: 'Thao tác', width: 140, align: 'center', hideable: false, fixed: 'right',
        cellTemplate: tpl as never,
      },
    ]);
  }

  lookup(): void {
    if (this.lookupForm.invalid) return;
    this.store.setUser(this.lookupForm.getRawValue().userId);
  }

  openCreate(): void {
    this.form.reset({
      userId: this.lookupForm.getRawValue().userId || '',
      scopeType: 1,
      scopeKey: '',
      scopeEntityId: '',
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
      userId: v.userId,
      scopeType: Number(v.scopeType),
      scopeKey: v.scopeKey || null,
      scopeEntityId: v.scopeEntityId || null,
    } as never);
    this.drawerOpen.set(false);
  }
}
