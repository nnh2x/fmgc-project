export interface SellTxn {
  id: string;
  direction: any;
  documentNo: any;
  sku: any;
  quantity: any;
  productName: any;
  distributorId: any;
}

export interface CreateSellTxnRequest {
  direction?: any;
  distributorId?: any;
  documentNo?: any;
  documentDateUtc?: any;
  sku?: any;
  productName?: any;
  quantity?: any;
  unitPrice?: any;
  outletId?: any;
}
