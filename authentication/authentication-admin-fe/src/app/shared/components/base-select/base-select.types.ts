export interface BaseSelectOption<T = unknown> {
  label: string;
  value: T;
  disabled?: boolean;
  group?: string;
}

export type BaseSelectMode = 'default' | 'multiple' | 'tags';
