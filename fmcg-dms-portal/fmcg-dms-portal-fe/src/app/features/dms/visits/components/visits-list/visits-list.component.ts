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
export class VisitsListComponent implements OnInit, AfterViewInit {
  checkInGeo(row: Visit): void {
    if (!navigator.geolocation) {
      this.store.checkIn(row.id);
      return;
    }
    navigator.geolocation.getCurrentPosition(
      (pos) => {
        // service signature checkIn(id, lat?, lng?)
        (this.store as any).checkInWithGeo
          ? (this.store as any).checkInWithGeo({ id: row.id, lat: pos.coords.latitude, lng: pos.coords.longitude })
          : this.store.checkIn(row.id);
      },
      () => this.store.checkIn(row.id),
      { enableHighAccuracy: true, timeout: 8000 },
    );
  }

  readonly store = inject(VisitStore);
  private readonly fb = inject(FormBuilder);
  readonly drawerOpen = signal(false);
  private readonly actionTpl = viewChild<TemplateRef<{ row: Visit }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<Visit>[]>([
    { key: 'outletId', title: 'Outlet', dataIndex: 'outletId', width: 220 },
    { key: 'distributorId', title: 'NPP', dataIndex: 'distributorId', width: 220 },
    { key: 'salesRepUserId', title: 'Sales Rep', dataIndex: 'salesRepUserId', width: 220 },
    { key: 'status', title: 'TT', dataIndex: 'status', width: 120 },
    { key: 'plannedAtUtc', title: 'Kế hoạch', dataIndex: 'plannedAtUtc', width: 180 },
  ]);

  readonly form = this.fb.nonNullable.group({
    distributorId: ['', [Validators.required]],
    outletId: ['', [Validators.required]],
    salesRepUserId: ['', [Validators.required]],
    plannedAtUtc: [new Date().toISOString(), [Validators.required]],
    notes: [''],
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
        width: 260,
        align: 'center',
        hideable: false,
        fixed: 'right',
        cellTemplate: tpl as never,
      },
    ]);
  }

  openCreate(): void {
    this.form.reset({
      distributorId: '',
      outletId: '',
      salesRepUserId: '',
      plannedAtUtc: new Date().toISOString(),
      notes: '',
    });
    this.drawerOpen.set(true);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.store.create(this.form.getRawValue() as never);
    this.drawerOpen.set(false);
  }
}
