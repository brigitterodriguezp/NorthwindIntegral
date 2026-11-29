using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace NorthwindLab.Models;

public partial class Customer
{
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [StringLength(5, ErrorMessage = "Supera la longitud permitida.")]
    public string CustomerId { get; set; } = null!;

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

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}

