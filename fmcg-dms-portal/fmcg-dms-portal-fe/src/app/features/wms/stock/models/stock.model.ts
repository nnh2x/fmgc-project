export interface Stock {
  id: string;
  warehouseId: string;
  sku: string;
  productName: string;
  onHand: number;
  reserved: number;
  available: number;
  lot?: string | null;
}

export interface UpsertStockRequest {
  warehouseId: string;
  sku: string;
  productName: string;
  onHand: number;
  locationId?: string | null;
  lot?: string | null;
}
