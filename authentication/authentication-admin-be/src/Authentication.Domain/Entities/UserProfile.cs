using Authentication.Domain.Common;

namespace Authentication.Domain.Entities;

public class UserProfile : Entity
{
    public Guid UserId { get; private set; }
    public string? FirstName { get; private set; }
    public string? LastName { get; private set; }
    public string? DisplayName { get; private set; }
    public string? PhoneNumber { get; private set; }
    public string? AvatarUrl { get; private set; }
    public string? TimeZone { get; private set; }
    public string? Locale { get; private set; }

    public User User { get; private set; } = null!;

    private UserProfile() { }

    public static UserProfile Create(
        Guid userId,
        string? firstName = null,
        string? lastName = null,
        string? displayName = null)
    {
        var profile = new UserProfile
        {
            UserId = userId,
            FirstName = firstName?.Trim(),
            LastName = lastName?.Trim(),
            DisplayName = displayName?.Trim()
                ?? BuildDisplayName(firstName, lastName)
        };
        profile.SetCreated();
        return profile;
    }

    public void Update(
        string? firstName,
        string? lastName,
        string? displayName,
        string? phoneNumber,
        string? avatarUrl,
        string? timeZone,
        string? locale,
        Guid? actorId = null)
    {
        FirstName = firstName?.Trim();
        LastName = lastName?.Trim();
        DisplayName = string.IsNullOrWhiteSpace(displayName)
            ? BuildDisplayName(FirstName, LastName)
            : displayName.Trim();
        PhoneNumber = phoneNumber?.Trim();
        AvatarUrl = avatarUrl?.Trim();
        TimeZone = timeZone?.Trim();
        Locale = locale?.Trim();
        SetUpdated(actorId);
    }

    private static string? BuildDisplayName(string? first, string? last)
    {
        var name = $"{first} {last}".Trim();
        return string.IsNullOrWhiteSpace(name) ? null : name;
    }
}
