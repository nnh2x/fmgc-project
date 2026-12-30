import { Injectable, inject } from '@angular/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzNotificationService } from 'ng-zorro-antd/notification';

export type NotifyLevel = 'success' | 'error' | 'warning' | 'info';

@Injectable({ providedIn: 'root' })
export class NotifyService {
  private readonly message = inject(NzMessageService);
  private readonly notification = inject(NzNotificationService);

  /** Toast ngắn góc trên */
  toast(level: NotifyLevel, content: string, duration = 2800): void {
    const text = (content || '').trim() || 'Thông báo';
    switch (level) {
      case 'success':
        this.message.success(text, { nzDuration: duration });
        break;
      case 'error':
        this.message.error(text, { nzDuration: Math.max(duration, 3500) });
        break;
      case 'warning':
        this.message.warning(text, { nzDuration: duration });
        break;
      default:
        this.message.info(text, { nzDuration: duration });
    }
  }

  /** Notification panel (nổi bật hơn) */
  notify(
    level: NotifyLevel,
    title: string,
    content: string,
    duration = 4000
  ): void {
    const opts = { nzDuration: duration, nzPlacement: 'topRight' as const };
    switch (level) {
      case 'success':
        this.notification.success(title, content, opts);
        break;
      case 'error':
        this.notification.error(title, content, { ...opts, nzDuration: 5000 });
        break;
      case 'warning':
        this.notification.warning(title, content, opts);
        break;
      default:
        this.notification.info(title, content, opts);
    }
  }

  success(content: string): void {
    this.toast('success', content);
  }

  error(content: string): void {
    this.toast('error', content);
  }

  warning(content: string): void {
    this.toast('warning', content);
  }

  info(content: string): void {
    this.toast('info', content);
  }
}
