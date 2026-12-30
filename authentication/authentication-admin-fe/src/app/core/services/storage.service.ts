import { Injectable, inject } from '@angular/core';
import { APP_CONFIG } from '../tokens/app-config.token';

/**
 * Namespaced localStorage helper (parity with React VITE_APP_NAMESPACE).
 */
@Injectable({ providedIn: 'root' })
export class StorageService {
  private readonly config = inject(APP_CONFIG);

  private key(name: string): string {
    return `${this.config.appNamespace}:${name}`;
  }

  getItem<T = string>(name: string): T | null {
    try {
      const raw = localStorage.getItem(this.key(name));
      if (raw == null) return null;
      try {
        return JSON.parse(raw) as T;
      } catch {
        return raw as T;
      }
    } catch {
      return null;
    }
  }

  setItem(name: string, value: unknown): void {
    try {
      const raw = typeof value === 'string' ? value : JSON.stringify(value);
      localStorage.setItem(this.key(name), raw);
    } catch {
      // ignore quota / private mode
    }
  }

  removeItem(name: string): void {
    try {
      localStorage.removeItem(this.key(name));
    } catch {
      // ignore
    }
  }

  clearNamespace(): void {
    const prefix = `${this.config.appNamespace}:`;
    const keys: string[] = [];
    for (let i = 0; i < localStorage.length; i++) {
      const k = localStorage.key(i);
      if (k?.startsWith(prefix)) keys.push(k);
    }
    keys.forEach((k) => localStorage.removeItem(k));
  }
}
