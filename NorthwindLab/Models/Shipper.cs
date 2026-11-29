using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace NorthwindLab.Models;

public partial class Shipper
{
    [Display(Name = "Transportista")]
    public short ShipperId { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [StringLength(40, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Empresa")]
    public string CompanyName { get; set; } = null!;

    [StringLength(24, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Teléfono")]
    public string? Phone { get; set; }

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}


