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
} from '@shared/components';
import { ClaimStore } from '../../store/claim.store';
import { Claim } from '../../models/claim.model';

@Component({
  selector: 'app-claim-list',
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
  templateUrl: './claim-list.component.html',
})
export class ClaimListComponent implements OnInit, AfterViewInit {
  readonly store = inject(ClaimStore);
  private readonly fb = inject(FormBuilder);
  readonly drawerOpen = signal(false);
  private readonly actionTpl = viewChild<TemplateRef<{ $implicit: Claim; row: Claim }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<Claim>[]>([
    { key: 'claimNumber', title: 'Claim #', dataIndex: 'claimNumber', width: 140 },
    { key: 'costType', title: 'Loại chi', dataIndex: 'costType', width: 120 },
    { key: 'amount', title: 'Số tiền', dataIndex: 'amount', width: 120 },
    { key: 'status', title: 'Status', dataIndex: 'status', width: 120 },
    { key: 'campaignId', title: 'Campaign', dataIndex: 'campaignId', width: 220 }
  ]);

  readonly form = this.fb.nonNullable.group({
    claimNumber: ['', [Validators.required]],
    costType: ['POSM', [Validators.required]],
    amount: [1000000, [Validators.required]],
    campaignId: [''],
    notes: ['']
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
        width: 280,
        align: 'center',
        hideable: false,
        fixed: 'right',
        cellTemplate: tpl as never,
      },
    ]);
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
      claimNumber: v.claimNumber,
      costType: v.costType,
      amount: Number(v.amount),
      campaignId: v.campaignId || null,
      notes: v.notes || null
    } as never);
    this.drawerOpen.set(false);
  }
}
