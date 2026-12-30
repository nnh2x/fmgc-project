export interface Distributor {
  id: string;
  code: string;
  name: string;
  taxCode?: string | null;
  phone?: string | null;
  email?: string | null;
  address?: string | null;
  regionCode?: string | null;
  status: number;
  createdAtUtc: string;
}

export interface CreateDistributorRequest {
  code: string;
  name: string;
  taxCode?: string | null;
  phone?: string | null;
  email?: string | null;
  address?: string | null;
  regionCode?: string | null;
}
