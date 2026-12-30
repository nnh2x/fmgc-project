import { Component, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-layout-tabbar',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule],
  template: `
    <div class="bg-white border-b px-3 h-10 flex items-center gap-1 overflow-x-auto">
      <div
        class="px-3 h-7 leading-7 text-sm rounded bg-blue-50 text-blue-600 border border-blue-100 whitespace-nowrap"
      >
        Dashboard
      </div>
    </div>
  `,
})
export class LayoutTabbarComponent {}
