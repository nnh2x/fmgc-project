import { AfterViewInit, ChangeDetectionStrategy, Component, OnInit, TemplateRef, inject, signal, viewChild } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { BaseButtonComponent, BaseDrawerComponent, BaseTableColumn, BaseTableComponent, PageContainerComponent, PageHeaderComponent } from '@shared/components';
import { AppNotificationStore } from '../../store/notification.store';
import { AppNotification } from '../../models/notification.model';

@Component({
  selector: 'app-notification-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [ReactiveFormsModule, NzFormModule, NzInputModule, NzInputNumberModule, BaseTableComponent, BaseButtonComponent, BaseDrawerComponent, PageContainerComponent, PageHeaderComponent],
  templateUrl: './notification-list.component.html',
})
export class AppNotificationListComponent implements OnInit, AfterViewInit {
  readonly store = inject(AppNotificationStore);
  private readonly fb = inject(FormBuilder);
  readonly drawerOpen = signal(false);
  private readonly actionTpl = viewChild.required<TemplateRef<{ row: AppNotification }>>('actionTpl');
  readonly columns = signal<BaseTableColumn<AppNotification>[]>([]);
  readonly form = this.fb.nonNullable.group({
    userId: ['', Validators.required],
    type: ['INFO', Validators.required],
    title: ['', Validators.required],
    body: [''],
    link: ['']
  });
  ngOnInit(): void { this.store.load(); }
  ngAfterViewInit(): void {
    this.columns.set([
      { key: 'type', title: 'Type', dataIndex: 'type', width: 100 },
      { key: 'title', title: 'Title', dataIndex: 'title', width: 200 },
      { key: 'body', title: 'Body', dataIndex: 'body', width: 200 },
      { key: 'isRead', title: 'Read', dataIndex: 'isRead', width: 80 },
      { key: 'createdAtUtc', title: 'At', dataIndex: 'createdAtUtc', width: 160 },
      { key: 'actions', title: 'Thao tác', width: 220, align: 'center', hideable: false, fixed: 'right', cellTemplate: this.actionTpl() as never },
    ]);
  }
  openCreate(): void { this.form.reset(); this.drawerOpen.set(true); }
  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const v = this.form.getRawValue();
    this.store.create({
      userId: v.userId,
      type: v.type,
      title: v.title,
      body: v.body || null,
      link: v.link || null
    } as never);
    this.drawerOpen.set(false);
  }
}
