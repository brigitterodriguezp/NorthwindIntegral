using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace NorthwindLab.Models;

public partial class Supplier
{
    [Display(Name = "Proveedor")]
    public short SupplierId { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [StringLength(40, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Empresa")]
    public string CompanyName { get; set; } = null!;

    [StringLength(30, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Contacto")]
    public string? ContactName { get; set; }

    [StringLength(30, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Cargo")]
    public string? ContactTitle { get; set; }

    [StringLength(60, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Dirección")]
    public string? Address { get; set; }

    [StringLength(15, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Ciudad")]
    public string? City { get; set; }

    [StringLength(15, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Región")]
    public string? Region { get; set; }

    [StringLength(10, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Código postal")]
    public string? PostalCode { get; set; }

    [StringLength(15, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "País")]
    public string? Country { get; set; }

    [StringLength(24, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Teléfono")]
    public string? Phone { get; set; }

    [StringLength(24, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Fax")]
    public string? Fax { get; set; }

    [Display(Name = "Página web")]
    public string? Homepage { get; set; }

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}


