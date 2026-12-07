namespace LiftService.Api.Models;

public sealed class Lift
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int BuildingId { get; set; }
    public Building Building { get; set; } = null!;
}
