using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace NorthwindLab.Models;

public partial class UsState
{
    [Display(Name = "Código de estado")]
    public short StateId { get; set; }

    [StringLength(100, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Estado")]
    public string? StateName { get; set; }

    [StringLength(2, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Abreviatura")]
    public string? StateAbbr { get; set; }

    [StringLength(50, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Región del estado")]
    public string? StateRegion { get; set; }
}


