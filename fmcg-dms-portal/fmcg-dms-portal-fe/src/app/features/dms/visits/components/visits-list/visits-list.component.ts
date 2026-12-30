import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import {
  BaseButtonComponent,
  BaseDrawerComponent,
  BaseTableColumn,
  BaseTableComponent,
  PageContainerComponent,
  PageHeaderComponent,
} from '@shared/components';
import { VisitStore } from '../../store/visit.store';
import { Visit } from '../../models/visit.model';

@Component({
  selector: 'app-visits-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    NzFormModule,
    NzInputModule,
    BaseTableComponent,
    BaseButtonComponent,
    BaseDrawerComponent,
    PageContainerComponent,
    PageHeaderComponent,
  ],
  templateUrl: './visits-list.component.html',
})
export class VisitsListComponent implements OnInit {
  readonly store = inject(VisitStore);
  private readonly fb = inject(FormBuilder);
  readonly drawerOpen = signal(false);

  readonly columns = signal<BaseTableColumn<Visit>[]>([
    { key: 'outletId', title: 'Outlet', dataIndex: 'outletId', width: 220 },
    { key: 'distributorId', title: 'NPP', dataIndex: 'distributorId', width: 220 },
    { key: 'salesRepUserId', title: 'Sales Rep', dataIndex: 'salesRepUserId', width: 220 },
    { key: 'status', title: 'TT', dataIndex: 'status', width: 100 },
    { key: 'plannedAtUtc', title: 'Kế hoạch', dataIndex: 'plannedAtUtc', width: 180 }
  ]);

  readonly form = this.fb.nonNullable.group({
    distributorId: ['', [Validators.required]],
    outletId: ['', [Validators.required]],
    salesRepUserId: ['', [Validators.required]],
    plannedAtUtc: ['', [Validators.required]],
    notes: ['']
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
    this.store.create(this.form.getRawValue() as any);
    this.drawerOpen.set(false);
  }
}
