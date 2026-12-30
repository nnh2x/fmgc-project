namespace Authentication.Application.Interfaces;

public interface IPasswordService
{
    string HashPassword(string password);
    bool VerifyPassword(string hashedPassword, string providedPassword);
    bool IsPasswordStrong(string password, out IReadOnlyList<string> errors);
}
