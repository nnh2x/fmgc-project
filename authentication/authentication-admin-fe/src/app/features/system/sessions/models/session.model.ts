export interface SessionItem {
  id: string;
  sessionId: string;
  tenantId?: string | null;
  deviceName?: string | null;
  ipAddress?: string | null;
  lastActivityAtUtc: string;
  expiresAtUtc: string;
  isCurrent: boolean;
}
