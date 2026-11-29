using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace NorthwindLab.Models;

public partial class Product
{
    public short ProductId { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [StringLength(40, ErrorMessage = "Supera la longitud permitida.")]
    public string ProductName { get; set; } = null!;

    public short? SupplierId { get; set; }

    public short? CategoryId { get; set; }

    [StringLength(20, ErrorMessage = "Supera la longitud permitida.")]
    public string? QuantityPerUnit { get; set; }

    [Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "El importe debe ser positivo o cero.")]
    public decimal? UnitPrice { get; set; }

    [Range(0, 32767, ErrorMessage = "Cantidad fuera del rango permitido.")]
    public short? UnitsInStock { get; set; }

    [Range(0, 32767, ErrorMessage = "Cantidad fuera del rango permitido.")]
    public short? UnitsOnOrder { get; set; }

    [Range(0, 32767, ErrorMessage = "Cantidad fuera del rango permitido.")]
    public short? ReorderLevel { get; set; }

    public bool Discontinued { get; set; }

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual Category? Category { get; set; }

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual Supplier? Supplier { get; set; }
}

