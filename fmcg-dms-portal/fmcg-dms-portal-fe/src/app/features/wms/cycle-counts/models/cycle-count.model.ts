export interface CycleCount {
  id: string;
  documentNo: any;
  sku: any;
  systemQty: any;
  countedQty: any;
  status: any;
  warehouseId: any;
}
export interface CreateCycleCountRequest {
  warehouseId?: any;
  documentNo?: any;
  sku?: any;
}
