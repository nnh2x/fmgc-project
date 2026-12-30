export interface TradeBudget {
  id: string;
  period: string;
  category: string;
  approvedBudget: number;
  committed: number;
  actual: number;
  available: number;
}

export interface CreateTradeBudgetRequest {
  period: string;
  approvedBudget: number;
  category?: string;
}
