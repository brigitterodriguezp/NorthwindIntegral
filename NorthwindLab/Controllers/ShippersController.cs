using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindLab.Data;
using NorthwindLab.Models;
namespace NorthwindLab.Controllers;

public class ShippersController(NorthwindContext context) : CrudController
{
    private readonly NorthwindContext _context = context;
    private IQueryable<Shipper> Query() => _context.Shippers;
    private async Task Lists(Shipper? row = null)
    {
        
        await Task.CompletedTask;
    }
    public async Task<IActionResult> Index(int page = 1)
    {
        var total = await _context.Shippers.CountAsync();
        var pages = Math.Max(1, (int)Math.Ceiling(total / 5.0));
        page = Math.Clamp(page, 1, pages);
        ViewBag.Total = total; ViewBag.Page = page; ViewBag.Pages = pages;
        return View(await Query().AsNoTracking().OrderBy(x => x.ShipperId).Skip((page - 1) * 5).Take(5).ToListAsync());
    }
    public async Task<IActionResult> Details(short ShipperId)
    {
        var row = await Query().AsNoTracking().FirstOrDefaultAsync(x => x.ShipperId == ShipperId);
        return row == null ? NotFound() : View(row);
    }
    public async Task<IActionResult> Create() { await Lists(); return View(new Shipper()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ShipperId,CompanyName,Phone")] Shipper row)
    {
        row.ShipperId = 0;
        if (ModelState.IsValid)
        {
            _context.Add(row);
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Edit(short ShipperId)
    {
        var row = await _context.Shippers.FirstOrDefaultAsync(x => x.ShipperId == ShipperId);
        if (row == null) return NotFound();
        await Lists(row); return View(row);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short ShipperId, [Bind("ShipperId,CompanyName,Phone")] Shipper row)
    {
        var existing = await _context.Shippers.FirstOrDefaultAsync(x => x.ShipperId == ShipperId);
        if (existing == null) return NotFound();
        if (ModelState.IsValid)
        {
            existing.CompanyName = row.CompanyName;
        existing.Phone = row.Phone;
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Delete(short ShipperId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.ShipperId == ShipperId);
        return row == null ? NotFound() : View(row);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short ShipperId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.ShipperId == ShipperId);
        if (row == null) return NotFound();
        _context.Remove(row);
        if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        return View(row);
    }
}
