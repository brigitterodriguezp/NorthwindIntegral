using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindLab.Data;
using NorthwindLab.Models;
namespace NorthwindLab.Controllers;

public class EmployeesController(NorthwindContext context) : CrudController
{
    private readonly NorthwindContext _context = context;
    private IQueryable<Employee> Query() => _context.Employees.Include(x => x.ReportsToNavigation);
    private async Task Lists(Employee? row = null)
    {
        ViewData["ReportsTo"] = new SelectList(await _context.Employees.AsNoTracking().OrderBy(x => x.EmployeeId).ToListAsync(), "EmployeeId", "LastName", row?.ReportsTo);
        await Task.CompletedTask;
    }
    public async Task<IActionResult> Index(int page = 1)
    {
        var total = await _context.Employees.CountAsync();
        var pages = Math.Max(1, (int)Math.Ceiling(total / 5.0));
        page = Math.Clamp(page, 1, pages);
        ViewBag.Total = total; ViewBag.Page = page; ViewBag.Pages = pages;
        return View(await Query().AsNoTracking().OrderBy(x => x.EmployeeId).Skip((page - 1) * 5).Take(5).ToListAsync());
    }
    public async Task<IActionResult> Details(short EmployeeId)
    {
        var row = await Query().AsNoTracking().FirstOrDefaultAsync(x => x.EmployeeId == EmployeeId);
        return row == null ? NotFound() : View(row);
    }
    public async Task<IActionResult> Create() { await Lists(); return View(new Employee()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EmployeeId,LastName,FirstName,Title,TitleOfCourtesy,BirthDate,HireDate,Address,City,Region,PostalCode,Country,HomePhone,Extension,Photo,Notes,ReportsTo,PhotoPath")] Employee row)
    {
        row.EmployeeId = 0;
        if (ModelState.IsValid)
        {
            _context.Add(row);
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Edit(short EmployeeId)
    {
        var row = await _context.Employees.FirstOrDefaultAsync(x => x.EmployeeId == EmployeeId);
        if (row == null) return NotFound();
        await Lists(row); return View(row);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short EmployeeId, [Bind("EmployeeId,LastName,FirstName,Title,TitleOfCourtesy,BirthDate,HireDate,Address,City,Region,PostalCode,Country,HomePhone,Extension,Photo,Notes,ReportsTo,PhotoPath")] Employee row)
    {
        var existing = await _context.Employees.FirstOrDefaultAsync(x => x.EmployeeId == EmployeeId);
        if (existing == null) return NotFound();
        if (ModelState.IsValid)
        {
            existing.LastName = row.LastName;
        existing.FirstName = row.FirstName;
        existing.Title = row.Title;
        existing.TitleOfCourtesy = row.TitleOfCourtesy;
        existing.BirthDate = row.BirthDate;
        existing.HireDate = row.HireDate;
        existing.Address = row.Address;
        existing.City = row.City;
        existing.Region = row.Region;
        existing.PostalCode = row.PostalCode;
        existing.Country = row.Country;
        existing.HomePhone = row.HomePhone;
        existing.Extension = row.Extension;
        existing.Photo = row.Photo;
        existing.Notes = row.Notes;
        existing.ReportsTo = row.ReportsTo;
        existing.PhotoPath = row.PhotoPath;
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Delete(short EmployeeId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.EmployeeId == EmployeeId);
        return row == null ? NotFound() : View(row);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short EmployeeId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.EmployeeId == EmployeeId);
        if (row == null) return NotFound();
        _context.Remove(row);
        if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        return View(row);
    }
}
