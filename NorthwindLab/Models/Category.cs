using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace NorthwindLab.Models;

public partial class Category
{
    public short CategoryId { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [StringLength(15, ErrorMessage = "Supera la longitud permitida.")]
    public string CategoryName { get; set; } = null!;

    public string? Description { get; set; }

    public byte[]? Picture { get; set; }

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}

