using AirAstana.Flights.Domain.Common;

namespace AirAstana.Flights.Domain.Entities;

public class Role : BaseEntity
{
    public string Code { get; set; } = string.Empty;

    public ICollection<User> Users { get; set; } = new List<User>();
}

public static class RoleCodes
{
    public const string Moderator = "Moderator";
    public const string User = "User";
}
