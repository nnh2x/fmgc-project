import {
  Component,
  ChangeDetectionStrategy,
  DestroyRef,
  ElementRef,
  inject,
  signal,
  viewChild,
  afterNextRender,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { fromEvent } from 'rxjs';
import { filter } from 'rxjs/operators';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzEmptyModule } from 'ng-zorro-antd/empty';
import { NzDividerModule } from 'ng-zorro-antd/divider';

import { MenuService } from '../../../core/services/menu.service';
import { StorageService } from '../../../core/services/storage.service';
import { AppMenuItem } from '../../../shared/models/menu-item.model';

const HISTORY_KEY = 'search-history';

@Component({
  selector: 'app-global-search',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    FormsModule,
    NzModalModule,
    NzInputModule,
    NzIconModule,
    NzButtonModule,
    NzEmptyModule,
    NzDividerModule,
  ],
  templateUrl: './global-search.component.html',
  styleUrl: './global-search.component.scss',
})
export class GlobalSearchComponent {
  private readonly router = inject(Router);
  private readonly menuService = inject(MenuService);
  private readonly storage = inject(StorageService);
  private readonly destroyRef = inject(DestroyRef);

  private readonly searchInput = viewChild<ElementRef<HTMLInputElement>>('searchInput');
  private readonly listRef = viewChild<ElementRef<HTMLUListElement>>('listRef');

  readonly open = signal(false);
  readonly keyword = signal('');
  readonly activeKey = signal('');
  readonly results = signal<AppMenuItem[]>([]);

  private readonly flatMenus = this.menuService.getFlatMenus();
  private history: string[] = this.storage.getItem<string[]>(HISTORY_KEY) ?? [];

  constructor() {
    afterNextRender(() => {
      // ⌘K / Ctrl+K
      fromEvent<KeyboardEvent>(document, 'keydown')
        .pipe(
          filter((e) => (e.metaKey || e.ctrlKey) && e.key.toLowerCase() === 'k'),
          takeUntilDestroyed(this.destroyRef)
        )
        .subscribe((e) => {
          e.preventDefault();
          if (!this.open()) {
            this.openModal();
          }
        });
    });
  }

  openModal(): void {
    this.open.set(true);
    this.keyword.set('');
    this.showHistory();
    setTimeout(() => this.searchInput()?.nativeElement?.focus(), 50);
  }

  closeModal(): void {
    this.open.set(false);
    this.keyword.set('');
    this.activeKey.set('');
    this.results.set([]);
  }

  onKeywordChange(value: string): void {
    const trimmed = value.trim();
    this.keyword.set(trimmed);
    this.runSearch(trimmed);
  }

  onInputKeydown(event: KeyboardEvent): void {
    switch (event.key) {
      case 'ArrowDown':
        event.preventDefault();
        this.moveActive(1);
        break;
      case 'ArrowUp':
        event.preventDefault();
        this.moveActive(-1);
        break;
      case 'Enter':
        event.preventDefault();
        this.enter();
        break;
      case 'Escape':
        event.preventDefault();
        this.closeModal();
        break;
    }
  }

  setActive(key: string): void {
    this.activeKey.set(key);
  }

  enter(): void {
    const key = this.activeKey();
    if (!key || this.results().length === 0) return;

    if (!this.history.includes(key)) {
      this.history = [...this.history, key];
      this.storage.setItem(HISTORY_KEY, this.history);
    }

    this.closeModal();
    void this.router.navigateByUrl(key);
  }

  removeHistoryItem(key: string, event: MouseEvent): void {
    event.stopPropagation();
    this.history = this.history.filter((item) => item !== key);
    this.storage.setItem(HISTORY_KEY, this.history);
    if (!this.keyword()) {
      this.showHistory();
    }
  }

  private runSearch(inputValue: string): void {
    if (!inputValue) {
      this.showHistory();
      return;
    }

    const q = inputValue.toLocaleLowerCase();
    const matched = this.flatMenus.filter((item) =>
      item.label.toLocaleLowerCase().includes(q) ||
      item.key.toLocaleLowerCase().includes(q)
    );

    this.results.set(matched);
    this.activeKey.set(matched[0]?.key ?? '');
  }

  private showHistory(): void {
    const items = this.flatMenus.filter((item) => this.history.includes(item.key));
    this.results.set(items);
    this.activeKey.set(items[0]?.key ?? '');
  }

  private moveActive(direction: 1 | -1): void {
    const list = this.results();
    if (list.length === 0) return;

    const index = list.findIndex((item) => item.key === this.activeKey());
    if (index < 0) return;

    const next = (index + direction + list.length) % list.length;
    this.activeKey.set(list[next].key);
    this.scrollIntoView(next);
  }

  private scrollIntoView(index: number): void {
    const listEl = this.listRef()?.nativeElement;
    const item = listEl?.children[index] as HTMLElement | undefined;
    item?.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
  }
}
