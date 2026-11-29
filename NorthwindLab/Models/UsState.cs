using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace NorthwindLab.Models;

public partial class UsState
{
    public short StateId { get; set; }

    [StringLength(100, ErrorMessage = "Supera la longitud permitida.")]
    public string? StateName { get; set; }

    [StringLength(2, ErrorMessage = "Supera la longitud permitida.")]
    public string? StateAbbr { get; set; }

    [StringLength(50, ErrorMessage = "Supera la longitud permitida.")]
    public string? StateRegion { get; set; }
}

