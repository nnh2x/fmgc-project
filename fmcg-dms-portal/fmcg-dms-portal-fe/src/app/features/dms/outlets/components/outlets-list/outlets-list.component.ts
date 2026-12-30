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
import { OutletStore } from '../../store/outlet.store';
import { Outlet } from '../../models/outlet.model';

@Component({
  selector: 'app-outlets-list',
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
  templateUrl: './outlets-list.component.html',
})
export class OutletsListComponent implements OnInit {
  readonly store = inject(OutletStore);
  private readonly fb = inject(FormBuilder);
  readonly drawerOpen = signal(false);

  readonly columns = signal<BaseTableColumn<Outlet>[]>([
    { key: 'code', title: 'Mã', dataIndex: 'code', width: 120 },
    { key: 'name', title: 'Tên', dataIndex: 'name' },
    { key: 'distributorId', title: 'NPP', dataIndex: 'distributorId', width: 220 },
    { key: 'regionCode', title: 'Vùng', dataIndex: 'regionCode', width: 100 },
    { key: 'phone', title: 'SĐT', dataIndex: 'phone', width: 140 }
  ]);

  readonly form = this.fb.nonNullable.group({
    distributorId: ['', [Validators.required]],
    code: ['', [Validators.required]],
    name: ['', [Validators.required]],
    regionCode: [''],
    phone: [''],
    address: ['']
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
