# Global Collapsible Filter System

Reusable filter panel integrated into `app-base-table`.

## Defaults

- Panel **collapsed** on page load
- Opens only via **Bộ lọc** toolbar button
- Light animation (~160ms), no layout jump when closed
- Apply-only query (no API while typing), unless `autoApply: true` on a field

## Toolbar

```
Left:  Title · Record count
Right: Search · Filter · Refresh · Column settings · More
```

## Feature usage

```ts
// feature store owns filter state
readonly filterFields = MY_FILTER_FIELDS;
readonly filterValues = computed(() => store.filters());

onFilterApply(e: FilterApplyEvent) {
  store.applyFilters(e.values); // → API or local filter
}
onSearchChange(q: string) {
  store.searchXxx(q);
}
```

```html
<app-base-table
  tableTitle="..."
  [showSearch]="true"
  [filterFields]="filterFields"
  [filterValues]="filterValues()"
  (searchChange)="onSearchChange($event)"
  (filterApply)="onFilterApply($event)"
  (filterReset)="onFilterReset($event)"
  (refresh)="onRefresh()"
/>
```

## Field types

`text` · `select` · `multi-select` · `status` · `date` · `date-range` · `number` · `number-range` · `custom`

## Files

- `base-filter.types.ts` — config + helpers
- `base-filter-panel.component.*` — UI
- Wired inside `base-table`
