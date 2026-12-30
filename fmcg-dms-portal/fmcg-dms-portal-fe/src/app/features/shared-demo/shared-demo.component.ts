import {
  AfterViewInit,
  Component,
  ChangeDetectionStrategy,
  signal,
  TemplateRef,
  viewChild,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { FormsModule } from '@angular/forms';

import {
  BaseAlertComponent,
  BaseAvatarComponent,
  BaseBreadcrumbComponent,
  BaseButtonComponent,
  BaseCardComponent,
  BaseCheckboxComponent,
  BaseDatePickerComponent,
  BaseDividerComponent,
  BaseDrawerComponent,
  BaseEmptyComponent,
  BaseFormFieldComponent,
  BaseInputComponent,
  BaseLoadingComponent,
  BaseModalComponent,
  BasePaginationComponent,
  BasePopconfirmComponent,
  BaseRadioComponent,
  BaseSelectComponent,
  BaseSkeletonComponent,
  BaseStatisticComponent,
  BaseSwitchComponent,
  BaseTableColumn,
  BaseTableComponent,
  BaseTablePageEvent,
  BaseTagComponent,
  BaseTextareaComponent,
  BaseSelectOption,
} from '@shared/components';

interface DemoRow {
  id: string;
  name: string;
  code: string;
  status: 'active' | 'inactive' | 'pending';
  createdAt: string;
}

@Component({
  selector: 'app-shared-demo',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    BaseAlertComponent,
    BaseAvatarComponent,
    BaseBreadcrumbComponent,
    BaseButtonComponent,
    BaseCardComponent,
    BaseCheckboxComponent,
    BaseDatePickerComponent,
    BaseDividerComponent,
    BaseDrawerComponent,
    BaseEmptyComponent,
    BaseFormFieldComponent,
    BaseInputComponent,
    BaseLoadingComponent,
    BaseModalComponent,
    BasePaginationComponent,
    BasePopconfirmComponent,
    BaseRadioComponent,
    BaseSelectComponent,
    BaseSkeletonComponent,
    BaseStatisticComponent,
    BaseSwitchComponent,
    BaseTableComponent,
    BaseTagComponent,
    BaseTextareaComponent,
  ],
  templateUrl: './shared-demo.component.html',
  styleUrl: './shared-demo.component.scss',
})
export class SharedDemoComponent implements AfterViewInit {
  private readonly fb = new FormBuilder();

  readonly statusTpl = viewChild<TemplateRef<{ $implicit: DemoRow; row: DemoRow }>>('statusTpl');
  readonly actionTpl = viewChild<TemplateRef<{ $implicit: DemoRow; row: DemoRow }>>('actionTpl');

  readonly modalOpen = signal(false);
  readonly drawerOpen = signal(false);
  readonly loadingDemo = signal(false);
  readonly pageIndex = signal(1);
  readonly pageSize = signal(5);

  readonly selectOptions: BaseSelectOption[] = [
    { label: 'Admin', value: 'admin' },
    { label: 'Editor', value: 'editor' },
    { label: 'Viewer', value: 'viewer' },
  ];

  readonly radioOptions: BaseSelectOption[] = [
    { label: 'Sáng', value: 'light' },
    { label: 'Tối', value: 'dark' },
    { label: 'Auto', value: 'auto' },
  ];

  readonly tableData: DemoRow[] = [
    { id: '1', name: 'Admin', code: 'ADMIN', status: 'active', createdAt: '2025-01-01' },
    { id: '2', name: 'Editor', code: 'EDITOR', status: 'active', createdAt: '2025-01-02' },
    { id: '3', name: 'Viewer', code: 'VIEWER', status: 'inactive', createdAt: '2025-01-03' },
    { id: '4', name: 'Guest', code: 'GUEST', status: 'pending', createdAt: '2025-01-04' },
    { id: '5', name: 'Auditor', code: 'AUDIT', status: 'active', createdAt: '2025-01-05' },
  ];

  columns: BaseTableColumn<DemoRow>[] = [
    { key: 'name', title: 'Tên', dataIndex: 'name', sortable: true },
    { key: 'code', title: 'Mã', dataIndex: 'code', width: 120 },
    { key: 'status', title: 'Trạng thái', width: 140 },
    { key: 'createdAt', title: 'Ngày tạo', dataIndex: 'createdAt', width: 140 },
    { key: 'actions', title: 'Hành động', width: 140, align: 'center' },
  ];

  form = this.fb.group({
    username: ['', [Validators.required, Validators.minLength(3)]],
    role: [null as string | null, Validators.required],
    bio: [''],
    active: [true],
    theme: ['light'],
    birthday: [null as Date | null],
    agree: [false, Validators.requiredTrue],
  });

  ngAfterViewInit(): void {
    // Bind templates after view init
    const status = this.statusTpl();
    const action = this.actionTpl();
    this.columns = this.columns.map((c) => {
      if (c.key === 'status' && status) return { ...c, cellTemplate: status as never };
      if (c.key === 'actions' && action) return { ...c, cellTemplate: action as never };
      return c;
    });
  }

  onPageChange(e: BaseTablePageEvent): void {
    this.pageIndex.set(e.pageIndex);
    this.pageSize.set(e.pageSize);
  }

  toggleLoading(): void {
    this.loadingDemo.set(true);
    setTimeout(() => this.loadingDemo.set(false), 1200);
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    console.log(this.form.getRawValue());
  }
}
