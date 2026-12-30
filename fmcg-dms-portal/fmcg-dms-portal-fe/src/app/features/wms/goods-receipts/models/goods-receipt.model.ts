export interface GoodsReceipt {
  id: string;
  documentNo: any;
  warehouseId: any;
  sku: any;
  quantity: any;
  status: any;
}

export interface CreateGoodsReceiptRequest {
  warehouseId?: any;
  documentNo?: any;
  sku?: any;
  quantity?: any;
  lot?: any;
  productName?: any;
}
