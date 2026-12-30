namespace Authentication.Domain.Enums;

public enum SecurityEventType
{
    LoginSuccess = 1,
    LoginFailure = 2,
    Logout = 3,
    LogoutAll = 4,
    TokenRefresh = 5,
    RefreshTokenReuseDetected = 6,
    PasswordChanged = 7,
    PasswordResetRequested = 8,
    PasswordResetCompleted = 9,
    MfaEnabled = 10,
    MfaDisabled = 11,
    MfaChallengeSuccess = 12,
    MfaChallengeFailure = 13,
    TenantSwitched = 14,
    SessionRevoked = 15,
    AccountLocked = 16,
    InvitationAccepted = 17,
    PermissionDenied = 18,
    SuspiciousActivity = 19
}
