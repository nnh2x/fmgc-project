using System.Text.RegularExpressions;
using Authentication.Application.Interfaces;
using Authentication.Application.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Authentication.Infrastructure.Security;

public sealed class PasswordService : IPasswordService
{
    private readonly PasswordHasher<object> _hasher = new();
    private readonly SecurityOptions _options;

    public PasswordService(IOptions<SecurityOptions> options)
    {
        _options = options.Value;
    }

    public string HashPassword(string password) =>
        _hasher.HashPassword(new object(), password);

    public bool VerifyPassword(string hashedPassword, string providedPassword)
    {
        var result = _hasher.VerifyHashedPassword(new object(), hashedPassword, providedPassword);
        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }

    public bool IsPasswordStrong(string password, out IReadOnlyList<string> errors)
    {
        var list = new List<string>();
        if (string.IsNullOrEmpty(password) || password.Length < _options.PasswordMinLength)
            list.Add($"Password must be at least {_options.PasswordMinLength} characters.");
        if (_options.PasswordRequireDigit && !Regex.IsMatch(password, @"\d"))
            list.Add("Password must contain a digit.");
        if (_options.PasswordRequireLowercase && !Regex.IsMatch(password, "[a-z]"))
            list.Add("Password must contain a lowercase letter.");
        if (_options.PasswordRequireUppercase && !Regex.IsMatch(password, "[A-Z]"))
            list.Add("Password must contain an uppercase letter.");
        if (_options.PasswordRequireNonAlphanumeric && !Regex.IsMatch(password, @"[\W_]"))
            list.Add("Password must contain a non-alphanumeric character.");

        errors = list;
        return list.Count == 0;
    }
}
