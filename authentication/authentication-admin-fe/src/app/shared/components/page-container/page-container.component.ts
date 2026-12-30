import { Component, ChangeDetectionStrategy, input } from '@angular/core';
import { CommonModule } from '@angular/common';

/**
 * Full-height page shell.
 * Header shrinks; body flex-grows to fill remaining viewport.
 */
@Component({
  selector: 'app-page-container',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule],
  template: `
    <div class="page-container" [class.page-container--scroll]="scroll()">
      <ng-content select="app-page-header" />
      <ng-content select="[header]" />
      <div class="page-container__body">
        <ng-content />
      </div>
    </div>
  `,
  styleUrl: './page-container.component.scss',
  host: {
    '[class.page-container-host--scroll]': 'scroll()',
  },
})
export class PageContainerComponent {
  /**
   * When true, body scrolls (dashboard / long pages).
   * Default false = fill viewport (list pages + tables).
   */
  readonly scroll = input(false);
  /** @deprecated use scroll — kept for API compat */
  readonly fill = input(true);
}
