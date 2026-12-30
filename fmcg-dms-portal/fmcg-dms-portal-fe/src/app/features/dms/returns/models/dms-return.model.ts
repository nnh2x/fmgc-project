export interface DmsReturn {
  id: string;
  returnNumber: any;
  reason: any;
  sku: any;
  quantity: any;
  status: any;
  distributorId: any;
}

export interface CreateDmsReturnRequest {
  distributorId?: any;
  returnNumber?: any;
  reason?: any;
  sku?: any;
  quantity?: any;
  notes?: any;
}
