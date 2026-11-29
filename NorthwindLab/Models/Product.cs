using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace NorthwindLab.Models;

public partial class Product
{
    [Display(Name = "Código de producto")]
    public short ProductId { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [StringLength(40, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Producto")]
    public string ProductName { get; set; } = null!;

    [Display(Name = "Proveedor")]
    public short? SupplierId { get; set; }

    [Display(Name = "Categoría")]
    public short? CategoryId { get; set; }

    [StringLength(20, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Presentación")]
    public string? QuantityPerUnit { get; set; }

    [Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "El importe debe ser positivo o cero.")]
    [Display(Name = "Precio unitario")]
    public decimal? UnitPrice { get; set; }

    [Range(0, 32767, ErrorMessage = "Cantidad fuera del rango permitido.")]
    [Display(Name = "Existencias")]
    public short? UnitsInStock { get; set; }

    [Range(0, 32767, ErrorMessage = "Cantidad fuera del rango permitido.")]
    [Display(Name = "Unidades pedidas")]
    public short? UnitsOnOrder { get; set; }

    [Range(0, 32767, ErrorMessage = "Cantidad fuera del rango permitido.")]
    [Display(Name = "Nivel de reposición")]
    public short? ReorderLevel { get; set; }

    [Display(Name = "Descontinuado")]
    public bool Discontinued { get; set; }

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual Category? Category { get; set; }

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual Supplier? Supplier { get; set; }
}


