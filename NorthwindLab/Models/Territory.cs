using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace NorthwindLab.Models;

public partial class Territory
{
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [StringLength(20, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Territorio")]
    public string TerritoryId { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [StringLength(60, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Nombre del territorio")]
    public string TerritoryDescription { get; set; } = null!;

    [Display(Name = "Región")]
    public short RegionId { get; set; }

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual Region Region { get; set; } = null!;

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}


