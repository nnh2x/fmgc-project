export interface InventoryItem {
  sku: any;
  productName: any;
  distributorId: any;
  onHandQty: any;
  availableQty: any;
  id: string;
}

export type CreateInventoryItemRequest = Partial<InventoryItem> & Record<string, unknown>;
