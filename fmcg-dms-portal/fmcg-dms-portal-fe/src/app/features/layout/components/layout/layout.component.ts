import {
  Component,
  ChangeDetectionStrategy,
  signal,
  computed,
  inject,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';
import { filter, map, startWith } from 'rxjs/operators';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzAvatarModule } from 'ng-zorro-antd/avatar';
import { NzDropdownModule } from 'ng-zorro-antd/dropdown';
import { NzBadgeModule } from 'ng-zorro-antd/badge';
import { NzTooltipModule } from 'ng-zorro-antd/tooltip';
import { NzFloatButtonModule } from 'ng-zorro-antd/float-button';

import {
  HEADER_HEIGHT,
  FOOTER_HEIGHT,
  TABBAR_HEIGHT,
  SIDER_TRIGGER_HEIGHT,
} from '../../layout.constants';
import { AuthStore } from '../../../auth/store/auth.store';
import { PreferencesStore } from '../../../preferences/store/preferences.store';
import { PreferencesDrawerComponent } from '../../../preferences/components/preferences-drawer/preferences-drawer.component';
import { GlobalSearchComponent } from '../../../../layout/widgets/global-search/global-search.component';
import { environment } from '../../../../../environments/environment';
import { MenuService } from '../../../../core/services/menu.service';

interface OpenTab {
  path: string;
  title: string;
}

@Component({
  selector: 'app-layout',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    NzMenuModule,
    NzButtonModule,
    NzIconModule,
    NzAvatarModule,
    NzDropdownModule,
    NzBadgeModule,
    NzTooltipModule,
    NzFloatButtonModule,
    PreferencesDrawerComponent,
    GlobalSearchComponent,
  ],
  templateUrl: './layout.component.html',
  styleUrl: './layout.component.scss',
})
export class LayoutComponent {
  private readonly router = inject(Router);
  private readonly menuService = inject(MenuService);

  readonly authStore = inject(AuthStore);
  readonly prefsStore = inject(PreferencesStore);

  readonly prefsOpen = signal(false);
  readonly openTabs = signal<OpenTab[]>([
    { path: '/home', title: 'Trang chủ' },
  ]);

  readonly headerHeight = HEADER_HEIGHT;
  readonly footerHeight = FOOTER_HEIGHT;
  readonly tabbarHeight = TABBAR_HEIGHT;
  readonly siderTriggerHeight = SIDER_TRIGGER_HEIGHT;
  readonly appTitle = environment.appTitle;

  readonly currentUrl = toSignal(
    this.router.events.pipe(
      filter((e): e is NavigationEnd => e instanceof NavigationEnd),
      map((e) => e.urlAfterRedirects.split('?')[0]),
      startWith(this.router.url.split('?')[0])
    ),
    { initialValue: this.router.url.split('?')[0] }
  );

  readonly menus = this.menuService.getMenus();

  readonly isTopNav = computed(
    () => this.prefsStore.navigationStyle() === 'top-navigation'
  );
  readonly isMixedNav = computed(
    () => this.prefsStore.navigationStyle() === 'mixed-navigation'
  );
  readonly isTwoColumn = computed(
    () => this.prefsStore.navigationStyle() === 'two-column-navigation'
  );

  readonly showSideNav = computed(() => {
    if (!this.prefsStore.sidebarEnable()) return false;
    return this.prefsStore.navigationStyle() !== 'top-navigation';
  });

  /** Always keep a sane sidebar width so layout never collapses to a thin strip */
  readonly sidebarWidthPx = computed(() => {
    if (!this.showSideNav()) return 0;
    const collapsed = this.prefsStore.sidebarCollapsed();
    const full = this.prefsStore.sidebarWidth() || 210;
    const mini = this.prefsStore.sideCollapsedWidth() || 56;
    if (this.isTwoColumn()) {
      return (collapsed ? mini : full) + 64;
    }
    return collapsed ? mini : full;
  });

  readonly currentTitle = computed(() => {
    const url = this.currentUrl();
    const flat = this.menuService.getFlatMenus();
    return flat.find((m) => m.key === url)?.label ?? 'Trang chủ';
  });

  constructor() {
    // keep tabs in sync with navigation
    this.router.events
      .pipe(filter((e): e is NavigationEnd => e instanceof NavigationEnd))
      .subscribe((e) => {
        const path = e.urlAfterRedirects.split('?')[0];
        if (!path || path === '/') return;
        const title =
          this.menuService.getFlatMenus().find((m) => m.key === path)?.label ?? path;
        const exists = this.openTabs().some((t) => t.path === path);
        if (!exists) {
          this.openTabs.update((tabs) => [...tabs, { path, title }]);
        }
      });
  }

  toggleCollapsed(): void {
    this.prefsStore.toggleSidebarCollapsed();
  }

  openPreferences(): void {
    this.prefsOpen.set(true);
  }

  onPrefsOpenChange(open: boolean): void {
    this.prefsOpen.set(open);
  }

  toggleTheme(): void {
    const current = this.prefsStore.theme();
    this.prefsStore.changeSiteTheme(current === 'dark' ? 'light' : 'dark');
  }

  onLogout(): void {
    this.authStore.logout();
  }

  closeTab(path: string, event: MouseEvent): void {
    event.preventDefault();
    event.stopPropagation();
    const tabs = this.openTabs().filter((t) => t.path !== path);
    if (tabs.length === 0) {
      this.openTabs.set([{ path: '/home', title: 'Trang chủ' }]);
      void this.router.navigateByUrl('/home');
      return;
    }
    this.openTabs.set(tabs);
    if (this.currentUrl() === path) {
      void this.router.navigateByUrl(tabs[tabs.length - 1].path);
    }
  }

  isActivePath(path: string): boolean {
    return this.currentUrl() === path;
  }
}
