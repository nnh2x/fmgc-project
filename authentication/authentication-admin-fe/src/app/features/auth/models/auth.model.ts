export interface User {
  id: string;
  username: string;
  email: string;
  avatar?: string;
  roles: string[];
  permissions?: string[];
  firstName?: string | null;
  lastName?: string | null;
  displayName?: string | null;
  tenantId?: string | null;
  membershipId?: string | null;
  status?: string;
  mfaEnabled?: boolean;
}

export interface LoginRequest {
  /** Email đăng nhập (giữ field username để tương thích form cũ) */
  username: string;
  password: string;
  loginType?: 'password' | 'code';
  tenantId?: string | null;
}

export interface TenantSummary {
  id: string;
  name: string;
  slug: string;
  membershipId: string;
  membershipStatus: string;
  isDefault: boolean;
  roles: string[];
}

export interface AuthTokens {
  accessToken: string;
  refreshToken?: string | null;
  accessTokenExpiresAtUtc: string;
  refreshTokenExpiresAtUtc: string;
  tokenType: string;
  sessionId: string;
}

export interface LoginApiData {
  requiresMfa: boolean;
  mfaToken?: string | null;
  tokens?: AuthTokens | null;
  user?: {
    id: string;
    email: string;
    emailConfirmed: boolean;
    status: string;
    firstName?: string | null;
    lastName?: string | null;
    displayName?: string | null;
    tenantId?: string | null;
    membershipId?: string | null;
    roles: string[];
    permissions: string[];
    mfaEnabled: boolean;
  } | null;
  tenants?: TenantSummary[] | null;
  selectedTenantId?: string | null;
}

export interface AuthState {
  user: User | null;
  token: string | null;
  loading: boolean;
  error: string | null;
  isAuthenticated: boolean;
  tenants: TenantSummary[];
  selectedTenantId: string | null;
}

export function mapUserMe(dto: NonNullable<LoginApiData['user']>): User {
  return {
    id: dto.id,
    username: dto.displayName || dto.email.split('@')[0],
    email: dto.email,
    roles: dto.roles ?? [],
    permissions: dto.permissions ?? [],
    firstName: dto.firstName,
    lastName: dto.lastName,
    displayName: dto.displayName,
    tenantId: dto.tenantId,
    membershipId: dto.membershipId,
    status: dto.status,
    mfaEnabled: dto.mfaEnabled,
  };
}
