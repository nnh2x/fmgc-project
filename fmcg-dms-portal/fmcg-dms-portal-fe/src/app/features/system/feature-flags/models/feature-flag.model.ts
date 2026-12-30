export interface FeatureFlag {
  id: string;
  flagKey: any;
  enabled: any;
  description: any;
}
export interface CreateFeatureFlagRequest {
  flagKey?: any;
  enabled?: any;
  description?: any;
}
