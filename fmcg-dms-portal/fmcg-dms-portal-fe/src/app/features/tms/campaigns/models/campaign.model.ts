export interface Campaign {
  id: string;
  code: string;
  name: string;
  brand?: string | null;
  status: string;
  budget: number;
  spent: number;
  startDateUtc: string;
  endDateUtc: string;
}

export interface CreateCampaignRequest {
  code: string;
  name: string;
  startDateUtc: string;
  endDateUtc: string;
  budget: number;
  brand?: string | null;
  objective?: string | null;
}
