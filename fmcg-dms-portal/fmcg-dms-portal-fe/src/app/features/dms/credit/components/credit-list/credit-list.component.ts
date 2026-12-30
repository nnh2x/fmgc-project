import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import {
  BaseButtonComponent, BaseDrawerComponent, BaseTableColumn, BaseTableComponent,
  PageContainerComponent, PageHeaderComponent,
} from '@shared/components';
import { CreditLimitStore } from '../../store/credit.store';
import { CreditLimit } from '../../models/credit.model';

@Component({
  selector: 'app-credit-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule, NzFormModule, NzInputModule, NzInputNumberModule,
    BaseTableComponent, BaseButtonComponent, BaseDrawerComponent,
    PageContainerComponent, PageHeaderComponent,
  ],
  templateUrl: './credit-list.component.html',
})
export class CreditLimitListComponent implements OnInit {
  readonly store = inject(CreditLimitStore);
  private readonly fb = inject(FormBuilder);
  readonly drawerOpen = signal(false);

  readonly columns = signal<BaseTableColumn<CreditLimit>[]>([
    { key: 'distributorId', title: 'NPP', dataIndex: 'distributorId', width: 220 },
    { key: 'limitAmount', title: 'Limit', dataIndex: 'limitAmount', width: 120 },
    { key: 'outstandingAmount', title: 'Outstanding', dataIndex: 'outstandingAmount', width: 120 },
    { key: 'available', title: 'Available', dataIndex: 'available', width: 120 },
    { key: 'currency', title: 'CCY', dataIndex: 'currency', width: 80 },
  ]);

  readonly lookupForm = this.fb.nonNullable.group({
    distributorId: ['', Validators.required],
  });

  readonly form = this.fb.nonNullable.group({
    distributorId: ['', Validators.required],
    limitAmount: [100000000, Validators.required],
    outstandingAmount: [0],
    currency: ['VND'],
  });

  ngOnInit(): void {}

  lookup(): void {
    if (this.lookupForm.invalid) return;
    this.store.setLookup(this.lookupForm.getRawValue().distributorId);
  }

  openCreate(): void {
    this.form.reset({
      distributorId: this.lookupForm.getRawValue().distributorId || '',
      limitAmount: 100000000,
      outstandingAmount: 0,
      currency: 'VND',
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
