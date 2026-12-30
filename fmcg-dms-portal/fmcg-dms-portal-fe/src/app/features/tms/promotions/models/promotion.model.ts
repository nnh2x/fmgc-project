export interface Promotion {
  id: string;
  code: string;
  name: string;
  mechanism: string;
  value?: number | null;
  status: string;
  usageCount: number;
}

export interface CreatePromotionRequest {
  code: string;
  name: string;
  mechanism: string;
  startDateUtc: string;
  endDateUtc: string;
  value?: number | null;
  campaignId?: string | null;
}
