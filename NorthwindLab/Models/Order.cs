using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace NorthwindLab.Models;

public partial class Order
{
    public short OrderId { get; set; }

    [StringLength(5, ErrorMessage = "Supera la longitud permitida.")]
    public string? CustomerId { get; set; }

    public short? EmployeeId { get; set; }

    public DateOnly? OrderDate { get; set; }

    public DateOnly? RequiredDate { get; set; }

    public DateOnly? ShippedDate { get; set; }

    public short? ShipVia { get; set; }

    [Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "El importe debe ser positivo o cero.")]
    public decimal? Freight { get; set; }

    [StringLength(40, ErrorMessage = "Supera la longitud permitida.")]
    public string? ShipName { get; set; }

    [StringLength(60, ErrorMessage = "Supera la longitud permitida.")]
    public string? ShipAddress { get; set; }

    [StringLength(15, ErrorMessage = "Supera la longitud permitida.")]
    public string? ShipCity { get; set; }

    [StringLength(15, ErrorMessage = "Supera la longitud permitida.")]
    public string? ShipRegion { get; set; }

    [StringLength(10, ErrorMessage = "Supera la longitud permitida.")]
    public string? ShipPostalCode { get; set; }

    [StringLength(15, ErrorMessage = "Supera la longitud permitida.")]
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

