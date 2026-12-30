export interface WmsWarehouse {
  id: string;
  code: string;
  name: string;
  address?: string | null;
}

export interface CreateWmsWarehouseRequest {
  code: string;
  name: string;
  address?: string | null;
}
