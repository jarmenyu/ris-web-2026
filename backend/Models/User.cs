namespace LiftService.Api.Models;

public sealed class User
{
    public int Id { get; set; }
    public required string Login { get; set; }
    public string? PasswordHash { get; set; }
    public required string FullName { get; set; }
    public required string Role { get; set; }
    public int? BuildingId { get; set; }
}
