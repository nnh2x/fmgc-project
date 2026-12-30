import { Component, ChangeDetectionStrategy, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzLayoutModule } from 'ng-zorro-antd/layout';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzAvatarModule } from 'ng-zorro-antd/avatar';
import { NzDropdownModule } from 'ng-zorro-antd/dropdown';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzMenuModule } from 'ng-zorro-antd/menu';

import { AuthStore } from '../../../auth/store/auth.store';

@Component({
  selector: 'app-layout-header',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    NzLayoutModule,
    NzButtonModule,
    NzAvatarModule,
    NzDropdownModule,
    NzIconModule,
    NzMenuModule,
  ],
  templateUrl: './layout-header.component.html',
  styles: `
    :host {
      display: block;
    }
    nz-header {
      height: 56px;
      line-height: 56px;
      padding-inline: 16px;
      background: #fff;
      border-bottom: 1px solid #f0f0f0;
    }
  `,
})
export class LayoutHeaderComponent {
  readonly authStore = inject(AuthStore);

  onLogout(): void {
    this.authStore.logout();
  }
}
