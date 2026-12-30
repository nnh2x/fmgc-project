using Authentication.Domain.Common;

namespace Authentication.Domain.Entities;

public class TrustedDevice : Entity
{
    public Guid UserId { get; private set; }
    public string DeviceFingerprintHash { get; private set; } = null!;
    public string? DeviceName { get; private set; }
    public DateTime TrustedAtUtc { get; private set; } = DateTime.UtcNow;
    public DateTime ExpiresAtUtc { get; private set; }
    public DateTime? RevokedAtUtc { get; private set; }
    public string? LastIpAddress { get; private set; }

    public bool IsRevoked => RevokedAtUtc.HasValue;
    public bool IsExpired => DateTime.UtcNow >= ExpiresAtUtc;

    public User User { get; private set; } = null!;

    private TrustedDevice() { }

    public static TrustedDevice Create(
        Guid userId,
        string deviceFingerprintHash,
        DateTime expiresAtUtc,
        string? deviceName = null,
        string? lastIpAddress = null)
    {
        var device = new TrustedDevice
        {
            UserId = userId,
            DeviceFingerprintHash = deviceFingerprintHash,
            DeviceName = deviceName,
            ExpiresAtUtc = expiresAtUtc,
            LastIpAddress = lastIpAddress,
            TrustedAtUtc = DateTime.UtcNow
        };
        device.SetCreated(userId);
        return device;
    }

    public bool IsActive() => !IsRevoked && !IsExpired;

    public void Revoke()
    {
        RevokedAtUtc = DateTime.UtcNow;
        SetUpdated();
    }

    public void Touch(string? ipAddress = null)
    {
        LastIpAddress = ipAddress ?? LastIpAddress;
        SetUpdated();
    }
}
