using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace NorthwindLab.Models;

public partial class Order
{
    [Display(Name = "Pedido")]
    public short OrderId { get; set; }

    [StringLength(5, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Cliente")]
    public string? CustomerId { get; set; }

    [Display(Name = "Empleado")]
    public short? EmployeeId { get; set; }

    [Display(Name = "Fecha del pedido")]
    public DateOnly? OrderDate { get; set; }

    [Display(Name = "Fecha requerida")]
    public DateOnly? RequiredDate { get; set; }

    [Display(Name = "Fecha de envío")]
    public DateOnly? ShippedDate { get; set; }

    [Display(Name = "Transportista")]
    public short? ShipVia { get; set; }

    [Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "El importe debe ser positivo o cero.")]
    [Display(Name = "Flete")]
    public decimal? Freight { get; set; }

    [StringLength(40, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Destinatario")]
    public string? ShipName { get; set; }

    [StringLength(60, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Dirección de envío")]
    public string? ShipAddress { get; set; }

    [StringLength(15, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Ciudad de envío")]
    public string? ShipCity { get; set; }

    [StringLength(15, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Región de envío")]
    public string? ShipRegion { get; set; }

    [StringLength(10, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Código postal de envío")]
    public string? ShipPostalCode { get; set; }

    [StringLength(15, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "País de envío")]
    public string? ShipCountry { get; set; }

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual Customer? Customer { get; set; }

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual Employee? Employee { get; set; }

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual Shipper? ShipViaNavigation { get; set; }
}


