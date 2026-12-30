export interface OmsWarehouse {
  id: string;
  code: string;
  name: string;
  address?: string | null;
  isActive: boolean;
}

export interface CreateOmsWarehouseRequest {
  code: string;
  name: string;
  address?: string | null;
}
