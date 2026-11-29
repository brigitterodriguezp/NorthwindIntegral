using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace NorthwindLab.Models;

public partial class Supplier
{
    public short SupplierId { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [StringLength(40, ErrorMessage = "Supera la longitud permitida.")]
    public string CompanyName { get; set; } = null!;

    [StringLength(30, ErrorMessage = "Supera la longitud permitida.")]
    public string? ContactName { get; set; }

    [StringLength(30, ErrorMessage = "Supera la longitud permitida.")]
    public string? ContactTitle { get; set; }

    [StringLength(60, ErrorMessage = "Supera la longitud permitida.")]
    public string? Address { get; set; }

    [StringLength(15, ErrorMessage = "Supera la longitud permitida.")]
    public string? City { get; set; }

    [StringLength(15, ErrorMessage = "Supera la longitud permitida.")]
    public string? Region { get; set; }

    [StringLength(10, ErrorMessage = "Supera la longitud permitida.")]
    public string? PostalCode { get; set; }

    [StringLength(15, ErrorMessage = "Supera la longitud permitida.")]
    public string? Country { get; set; }

    [StringLength(24, ErrorMessage = "Supera la longitud permitida.")]
    public string? Phone { get; set; }

    [StringLength(24, ErrorMessage = "Supera la longitud permitida.")]
    public string? Fax { get; set; }

    public string? Homepage { get; set; }

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}

