namespace Authentication.Application.Interfaces;

public interface IMfaService
{
    string GenerateTotpSecret();
    string EncryptSecret(string plainSecret);
    string DecryptSecret(string encryptedSecret);
    bool VerifyTotp(string plainSecret, string code);
    string GetTotpUri(string email, string plainSecret, string issuer = "Authentication Platform");
    IReadOnlyList<string> GenerateRecoveryCodes(int count = 10);
    string HashRecoveryCode(string code);
}
