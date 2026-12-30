import { Component, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { NzLayoutModule } from 'ng-zorro-antd/layout';
import { NzIconModule } from 'ng-zorro-antd/icon';

@Component({
  selector: 'app-layout-sidebar',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    RouterLink,
    RouterLinkActive,
    NzMenuModule,
    NzLayoutModule,
    NzIconModule,
  ],
  templateUrl: './layout-sidebar.component.html',
  styles: `
    :host {
      display: block;
    }
    nz-sider {
      height: calc(100vh - 56px);
    }
  `,
})
export class LayoutSidebarComponent {}
