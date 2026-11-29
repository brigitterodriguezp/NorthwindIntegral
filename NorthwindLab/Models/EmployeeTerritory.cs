namespace NorthwindLab.Models;

public class EmployeeTerritory
{
    public short EmployeeId { get; set; }
    public string TerritoryId { get; set; } = null!;
    public Employee Employee { get; set; } = null!;
    public Territory Territory { get; set; } = null!;
}
