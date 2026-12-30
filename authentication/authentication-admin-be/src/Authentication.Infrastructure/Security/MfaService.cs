using System.Security.Cryptography;
using System.Text;
using Authentication.Application.Interfaces;
using Authentication.Application.Options;
using Microsoft.Extensions.Options;
using OtpNet;

namespace Authentication.Infrastructure.Security;

public sealed class MfaService : IMfaService
{
    private readonly byte[] _key;

    public MfaService(IOptions<SecurityOptions> options)
    {
        var key = options.Value.DataProtectionKey
                  ?? throw new InvalidOperationException("Security:DataProtectionKey is required.");
        _key = Convert.FromBase64String(key);
        if (_key.Length < 32)
            throw new InvalidOperationException("DataProtectionKey must be at least 256 bits.");
    }

    public string GenerateTotpSecret()
    {
        var key = KeyGeneration.GenerateRandomKey(20);
        return Base32Encoding.ToString(key);
    }

    public string EncryptSecret(string plainSecret)
    {
        var nonce = RandomNumberGenerator.GetBytes(12);
        var plain = Encoding.UTF8.GetBytes(plainSecret);
        var cipher = new byte[plain.Length];
        var tag = new byte[16];
        using var aes = new AesGcm(_key, 16);
        aes.Encrypt(nonce, plain, cipher, tag);
        var payload = new byte[nonce.Length + tag.Length + cipher.Length];
        Buffer.BlockCopy(nonce, 0, payload, 0, nonce.Length);
        Buffer.BlockCopy(tag, 0, payload, nonce.Length, tag.Length);
        Buffer.BlockCopy(cipher, 0, payload, nonce.Length + tag.Length, cipher.Length);
        return Convert.ToBase64String(payload);
    }

    public string DecryptSecret(string encryptedSecret)
    {
        var payload = Convert.FromBase64String(encryptedSecret);
        var nonce = payload.AsSpan(0, 12);
        var tag = payload.AsSpan(12, 16);
        var cipher = payload.AsSpan(28);
        var plain = new byte[cipher.Length];
        using var aes = new AesGcm(_key, 16);
        aes.Decrypt(nonce, cipher, tag, plain);
        return Encoding.UTF8.GetString(plain);
    }

    public bool VerifyTotp(string plainSecret, string code)
    {
        var secretBytes = Base32Encoding.ToBytes(plainSecret);
        var totp = new Totp(secretBytes);
        return totp.VerifyTotp(code.Trim(), out _, new VerificationWindow(previous: 1, future: 1));
    }

    public string GetTotpUri(string email, string plainSecret, string issuer = "Authentication Platform") =>
        $"otpauth://totp/{Uri.EscapeDataString(issuer)}:{Uri.EscapeDataString(email)}?secret={plainSecret}&issuer={Uri.EscapeDataString(issuer)}&digits=6";

    public IReadOnlyList<string> GenerateRecoveryCodes(int count = 10)
    {
        var codes = new List<string>(count);
        for (var i = 0; i < count; i++)
        {
            var bytes = RandomNumberGenerator.GetBytes(5);
            codes.Add(Convert.ToHexString(bytes).ToLowerInvariant());
        }
        return codes;
    }

    public string HashRecoveryCode(string code)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(code.Trim().ToUpperInvariant()));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
