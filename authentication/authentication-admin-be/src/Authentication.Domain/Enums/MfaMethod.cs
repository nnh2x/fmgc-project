namespace Authentication.Domain.Enums;

public enum MfaMethod
{
    None = 0,
    Totp = 1,
    WebAuthn = 2,
    Email = 3,
    Sms = 4
}
