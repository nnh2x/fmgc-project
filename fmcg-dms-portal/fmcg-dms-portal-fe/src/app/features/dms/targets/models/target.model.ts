export interface SalesTarget {
  id: string;
  period: any;
  metric: any;
  targetValue: any;
  actualValue: any;
  achievementRate: any;
  distributorId: any;
}

export interface CreateSalesTargetRequest {
  period?: any;
  targetValue?: any;
  metric?: any;
  distributorId?: any;
}
