using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace NorthwindLab.Models;

public partial class Category
{
    [Display(Name = "Categoría")]
    public short CategoryId { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [StringLength(15, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Nombre de categoría")]
    public string CategoryName { get; set; } = null!;

    [Display(Name = "Descripción")]
    public string? Description { get; set; }

    [Display(Name = "Imagen")]
    public byte[]? Picture { get; set; }

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}


