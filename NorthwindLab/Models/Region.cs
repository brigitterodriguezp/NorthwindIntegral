using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace NorthwindLab.Models;

public partial class Region
{
    [Display(Name = "Región")]
    public short RegionId { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [StringLength(60, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Nombre de región")]
    public string RegionDescription { get; set; } = null!;

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual ICollection<Territory> Territories { get; set; } = new List<Territory>();
}


