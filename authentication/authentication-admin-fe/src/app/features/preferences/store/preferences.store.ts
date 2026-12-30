import { computed, inject } from '@angular/core';
import {
  signalStore,
  withState,
  withComputed,
  withMethods,
  withHooks,
  patchState,
} from '@ngrx/signals';

import {
  DEFAULT_PREFERENCES,
  BuiltinThemeType,
  NavigationType,
  PreferencesState,
  ThemeType,
} from '../models/preferences.model';
import { ThemeService } from '../services/theme.service';
import { StorageService } from '../../../core/services/storage.service';

const STORAGE_KEY = 'preferences';

export const PreferencesStore = signalStore(
  { providedIn: 'root' },
  withState<PreferencesState>({ ...DEFAULT_PREFERENCES }),
  withComputed((store) => ({
    isDark: computed(() => {
      const theme = store.theme();
      if (theme === 'dark') return true;
      if (theme === 'light') return false;
      return window.matchMedia('(prefers-color-scheme: dark)').matches;
    }),
    isDefault: computed(() =>
      (Object.keys(DEFAULT_PREFERENCES) as (keyof PreferencesState)[]).every(
        (key) => store[key]() === DEFAULT_PREFERENCES[key]
      )
    ),
    computedSidebarWidth: computed(() => {
      if (!store.sidebarEnable()) return 0;
      if (store.navigationStyle() === 'top-navigation') return 0;
      return store.sidebarCollapsed()
        ? store.sideCollapsedWidth()
        : store.sidebarWidth();
    }),
  })),
  withMethods(
    (
      store,
      themeService = inject(ThemeService),
      storage = inject(StorageService)
    ) => {
      const snapshot = (): PreferencesState => {
        return (Object.keys(DEFAULT_PREFERENCES) as (keyof PreferencesState)[]).reduce(
          (acc, key) => {
            // eslint-disable-next-line @typescript-eslint/no-explicit-any
            (acc as any)[key] = store[key]();
            return acc;
          },
          {} as PreferencesState
        );
      };

      const persist = (): void => {
        const data = snapshot();
        storage.setItem(STORAGE_KEY, data);
        themeService.apply(data);
      };

      return {
        hydrate(): void {
          const saved = storage.getItem<Partial<PreferencesState>>(STORAGE_KEY);
          const loaded = { ...DEFAULT_PREFERENCES, ...(saved ?? {}) };
          patchState(store, loaded);
          themeService.apply(loaded);
        },

        setPreference<K extends keyof PreferencesState>(
          key: K,
          value: PreferencesState[K]
        ): void {
          patchState(store, { [key]: value } as Pick<PreferencesState, K>);
          persist();
        },

        setPreferences(preferences: Partial<PreferencesState>): void {
          patchState(store, preferences);
          persist();
        },

        changeSiteTheme(theme: ThemeType): void {
          patchState(store, { theme });
          persist();
        },

        changeBuiltinTheme(
          builtinTheme: BuiltinThemeType,
          themeColorPrimary: string
        ): void {
          patchState(store, { builtinTheme, themeColorPrimary });
          persist();
        },

        changeNavigationStyle(navigationStyle: NavigationType): void {
          patchState(store, { navigationStyle });
          persist();
        },

        toggleSidebarCollapsed(): void {
          patchState(store, { sidebarCollapsed: !store.sidebarCollapsed() });
          persist();
        },

        reset(): void {
          patchState(store, { ...DEFAULT_PREFERENCES });
          storage.setItem(STORAGE_KEY, DEFAULT_PREFERENCES);
          themeService.apply(DEFAULT_PREFERENCES);
        },

        clearStorage(): void {
          storage.removeItem(STORAGE_KEY);
        },
      };
    }
  ),
  withHooks({
    onInit(store) {
      store.hydrate();
    },
  })
);

export type PreferencesStoreInstance = InstanceType<typeof PreferencesStore>;
