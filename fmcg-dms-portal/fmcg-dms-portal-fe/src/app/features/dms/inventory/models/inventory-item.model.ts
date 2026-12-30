export interface InventoryItem {
  id: string;
  sku?: any;
  productName?: any;
  distributorId?: any;
  onHandQty?: any;
  availableQty?: any;
}

export type CreateInventoryItemRequest = Record<string, unknown>;
