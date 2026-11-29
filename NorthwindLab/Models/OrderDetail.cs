using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace NorthwindLab.Models;

public partial class OrderDetail
{
    [Display(Name = "Pedido")]
    public short OrderId { get; set; }

    [Display(Name = "Código de producto")]
    public short ProductId { get; set; }

    [Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "El importe debe ser positivo o cero.")]
    [Display(Name = "Precio unitario")]
    public decimal UnitPrice { get; set; }

    [Range(1, 32767, ErrorMessage = "Cantidad fuera del rango permitido.")]
    [Display(Name = "Cantidad")]
    public short Quantity { get; set; }

    [Range(typeof(decimal), "0", "1", ErrorMessage = "El descuento debe estar entre 0 y 1.")]
    [Display(Name = "Descuento")]
    public decimal Discount { get; set; }

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual Order Order { get; set; } = null!;

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual Product Product { get; set; } = null!;
}


