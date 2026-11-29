using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindLab.Data;
using NorthwindLab.Models;
namespace NorthwindLab.Controllers;

public class SuppliersController(NorthwindContext context) : CrudController
{
    private readonly NorthwindContext _context = context;
    private IQueryable<Supplier> Query() => _context.Suppliers;
    private async Task Lists(Supplier? row = null)
    {
        
        await Task.CompletedTask;
    }
    public async Task<IActionResult> Index(int page = 1)
    {
        var total = await _context.Suppliers.CountAsync();
        var pages = Math.Max(1, (int)Math.Ceiling(total / 5.0));
        page = Math.Clamp(page, 1, pages);
        ViewBag.Total = total; ViewBag.Page = page; ViewBag.Pages = pages;
        return View(await Query().AsNoTracking().OrderBy(x => x.SupplierId).Skip((page - 1) * 5).Take(5).ToListAsync());
    }
    public async Task<IActionResult> Details(short SupplierId)
    {
        var row = await Query().AsNoTracking().FirstOrDefaultAsync(x => x.SupplierId == SupplierId);
        return row == null ? NotFound() : View(row);
    }
    public async Task<IActionResult> Create() { await Lists(); return View(new Supplier()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("SupplierId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax,Homepage")] Supplier row)
    {
        row.SupplierId = 0;
        if (ModelState.IsValid)
        {
            _context.Add(row);
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Edit(short SupplierId)
    {
        var row = await _context.Suppliers.FirstOrDefaultAsync(x => x.SupplierId == SupplierId);
        if (row == null) return NotFound();
        await Lists(row); return View(row);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short SupplierId, [Bind("SupplierId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax,Homepage")] Supplier row)
    {
        var existing = await _context.Suppliers.FirstOrDefaultAsync(x => x.SupplierId == SupplierId);
        if (existing == null) return NotFound();
        if (ModelState.IsValid)
        {
            existing.CompanyName = row.CompanyName;
        existing.ContactName = row.ContactName;
        existing.ContactTitle = row.ContactTitle;
        existing.Address = row.Address;
        existing.City = row.City;
        existing.Region = row.Region;
        existing.PostalCode = row.PostalCode;
        existing.Country = row.Country;
        existing.Phone = row.Phone;
        existing.Fax = row.Fax;
        existing.Homepage = row.Homepage;
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Delete(short SupplierId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.SupplierId == SupplierId);
        return row == null ? NotFound() : View(row);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short SupplierId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.SupplierId == SupplierId);
        if (row == null) return NotFound();
        _context.Remove(row);
        if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        return View(row);
    }
}
