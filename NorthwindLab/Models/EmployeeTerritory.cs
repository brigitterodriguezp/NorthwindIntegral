using System.ComponentModel.DataAnnotations;
namespace NorthwindLab.Models;

public class EmployeeTerritory
{
    public short EmployeeId { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string TerritoryId { get; set; } = null!;
    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public Employee Employee { get; set; } = null!;
    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public Territory Territory { get; set; } = null!;
}

