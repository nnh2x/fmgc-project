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
import {
  BaseButtonComponent,
  BasePopconfirmComponent,
  BaseTableColumn,
  BaseTableComponent,
  PageContainerComponent,
  PageHeaderComponent,
} from '@shared/components';
import { SessionStore } from '../../store/session.store';
import { SessionItem } from '../../models/session.model';

@Component({
  selector: 'app-session-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    BaseTableComponent,
    BaseButtonComponent,
    BasePopconfirmComponent,
    PageContainerComponent,
    PageHeaderComponent,
  ],
  templateUrl: './session-list.component.html',
})
export class SessionListComponent implements OnInit, AfterViewInit {
  readonly store = inject(SessionStore);
  private readonly actionTpl = viewChild.required<TemplateRef<{ row: SessionItem }>>('actionTpl');
  readonly columns = signal<BaseTableColumn<SessionItem>[]>([]);

  ngOnInit(): void {
    this.store.load();
  }

  ngAfterViewInit(): void {
    this.columns.set([
      { key: 'deviceName', title: 'Thiết bị', dataIndex: 'deviceName', width: 160, render: (r) => r.deviceName || '—' },
      { key: 'ipAddress', title: 'IP', dataIndex: 'ipAddress', width: 140, render: (r) => r.ipAddress || '—' },
      {
        key: 'isCurrent',
        title: 'Hiện tại',
        width: 100,
        render: (r) => (r.isCurrent ? 'Yes' : ''),
      },
      {
        key: 'lastActivityAtUtc',
        title: 'Last activity',
        width: 180,
        render: (r) => new Date(r.lastActivityAtUtc).toLocaleString('vi-VN'),
      },
      {
        key: 'expiresAtUtc',
        title: 'Hết hạn',
        width: 180,
        render: (r) => new Date(r.expiresAtUtc).toLocaleString('vi-VN'),
      },
      {
        key: 'actions',
        title: 'Thao tác',
        width: 100,
        align: 'center',
        hideable: false,
        fixed: 'right',
        cellTemplate: this.actionTpl() as never,
      },
    ]);
  }
}
