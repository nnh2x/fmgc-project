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
import {
  BaseButtonComponent,
  BaseDrawerComponent,
  BaseInputComponent,
  BaseTableColumn,
  BaseTableComponent,
  PageContainerComponent,
  PageHeaderComponent,
} from '@shared/components';
import { TenantStore } from '../../store/tenant.store';
import { Tenant } from '../../models/tenant.model';

@Component({
  selector: 'app-tenant-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule,
    NzFormModule,
    BaseTableComponent,
    BaseButtonComponent,
    BaseDrawerComponent,
    BaseInputComponent,
    PageContainerComponent,
    PageHeaderComponent,
  ],
  templateUrl: './tenant-list.component.html',
})
export class TenantListComponent implements OnInit, AfterViewInit {
  readonly store = inject(TenantStore);
  private readonly fb = inject(FormBuilder);
  readonly drawerOpen = signal(false);
  readonly membersOpen = signal(false);
  private readonly actionTpl = viewChild.required<TemplateRef<{ row: Tenant }>>('actionTpl');
  readonly columns = signal<BaseTableColumn<Tenant>[]>([]);
  readonly memberColumns = signal<BaseTableColumn<any>[]>([
    { key: 'email', title: 'Email', dataIndex: 'email' },
    { key: 'displayName', title: 'Tên', dataIndex: 'displayName', width: 160 },
    { key: 'status', title: 'Status', dataIndex: 'status', width: 120 },
    { key: 'roles', title: 'Roles', render: (r) => (r.roles || []).join(', '), width: 200 },
  ]);

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required]],
    slug: ['', [Validators.required, Validators.pattern(/^[a-z0-9-]+$/)]],
  });

  ngOnInit(): void {
    this.store.load();
  }

  ngAfterViewInit(): void {
    this.columns.set([
      { key: 'name', title: 'Tên', dataIndex: 'name' },
      { key: 'slug', title: 'Slug', dataIndex: 'slug', width: 140 },
      { key: 'status', title: 'Status', dataIndex: 'status', width: 120 },
      {
        key: 'createdAtUtc',
        title: 'Tạo lúc',
        width: 180,
        render: (r) => new Date(r.createdAtUtc).toLocaleString('vi-VN'),
      },
      {
        key: 'actions',
        title: 'Thao tác',
        width: 120,
        align: 'center',
        hideable: false,
        fixed: 'right',
        cellTemplate: this.actionTpl() as never,
      },
    ]);
  }

  openCreate(): void {
    this.form.reset({ name: '', slug: '' });
    this.drawerOpen.set(true);
  }

  openMembers(row: Tenant): void {
    this.store.loadMembers(row.id);
    this.membersOpen.set(true);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.store.create(this.form.getRawValue());
    this.drawerOpen.set(false);
  }
}
