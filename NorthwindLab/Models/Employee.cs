using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace NorthwindLab.Models;

public partial class Employee
{
    [Display(Name = "Empleado")]
    public short EmployeeId { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [StringLength(20, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Apellidos")]
    public string LastName { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [StringLength(10, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Nombres")]
    public string FirstName { get; set; } = null!;

    [StringLength(30, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Cargo")]
    public string? Title { get; set; }

    [StringLength(25, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Tratamiento")]
    public string? TitleOfCourtesy { get; set; }

    [Display(Name = "Nacimiento")]
    public DateOnly? BirthDate { get; set; }

    [Display(Name = "Contratación")]
    public DateOnly? HireDate { get; set; }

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
    public string? HomePhone { get; set; }

    [StringLength(4, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Extensión")]
    public string? Extension { get; set; }

    [Display(Name = "Foto")]
    public byte[]? Photo { get; set; }

    [Display(Name = "Notas")]
    public string? Notes { get; set; }

    [Display(Name = "Supervisor")]
    public short? ReportsTo { get; set; }

    [StringLength(255, ErrorMessage = "Supera la longitud permitida.")]
    [Display(Name = "Ruta de foto")]
    public string? PhotoPath { get; set; }

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual ICollection<Employee> InverseReportsToNavigation { get; set; } = new List<Employee>();

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual Employee? ReportsToNavigation { get; set; }

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public virtual ICollection<Territory> Territories { get; set; } = new List<Territory>();
}


