using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindLab.Data;
using NorthwindLab.Models;
namespace NorthwindLab.Controllers;

public class EmployeeTerritoriesController(NorthwindContext context) : CrudController
{
    private readonly NorthwindContext _context = context;
    private IQueryable<EmployeeTerritory> Query() => _context.EmployeeTerritories.Include(x => x.Employee).Include(x => x.Territory);
    private async Task Lists(EmployeeTerritory? row = null)
    {
        ViewData["EmployeeId"] = new SelectList(await _context.Employees.AsNoTracking().OrderBy(x => x.EmployeeId).ToListAsync(), "EmployeeId", "LastName", row?.EmployeeId);
        ViewData["TerritoryId"] = new SelectList(await _context.Territories.AsNoTracking().OrderBy(x => x.TerritoryId).ToListAsync(), "TerritoryId", "TerritoryDescription", row?.TerritoryId);
        await Task.CompletedTask;
    }
    public async Task<IActionResult> Index(int page = 1)
    {
        var total = await _context.EmployeeTerritories.CountAsync();
        var pages = Math.Max(1, (int)Math.Ceiling(total / 5.0));
        page = Math.Clamp(page, 1, pages);
        ViewBag.Total = total; ViewBag.Page = page; ViewBag.Pages = pages;
        return View(await Query().AsNoTracking().OrderBy(x => x.EmployeeId).ThenBy(x => x.TerritoryId).Skip((page - 1) * 5).Take(5).ToListAsync());
    }
    public async Task<IActionResult> Details(short EmployeeId, string TerritoryId)
    {
        var row = await Query().AsNoTracking().FirstOrDefaultAsync(x => x.EmployeeId == EmployeeId && x.TerritoryId == TerritoryId);
        return row == null ? NotFound() : View(row);
    }
    public async Task<IActionResult> Create() { await Lists(); return View(new EmployeeTerritory()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EmployeeId,TerritoryId")] EmployeeTerritory row)
    {
        
        if (ModelState.IsValid)
        {
            _context.Add(row);
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Edit(short EmployeeId, string TerritoryId)
    {
        ViewBag.OriginalEmployeeId = EmployeeId; ViewBag.OriginalTerritoryId = TerritoryId;
        var row = await _context.EmployeeTerritories.FirstOrDefaultAsync(x => x.EmployeeId == EmployeeId && x.TerritoryId == TerritoryId);
        if (row == null) return NotFound();
        await Lists(row); return View(row);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short originalEmployeeId, string originalTerritoryId, [Bind("EmployeeId,TerritoryId")] EmployeeTerritory row)
    {
        ViewBag.OriginalEmployeeId = originalEmployeeId; ViewBag.OriginalTerritoryId = originalTerritoryId;
        var existing = await _context.EmployeeTerritories.FirstOrDefaultAsync(x => x.EmployeeId == originalEmployeeId && x.TerritoryId == originalTerritoryId);
        if (existing == null) return NotFound();
        if (ModelState.IsValid)
        {
            if (existing.EmployeeId != row.EmployeeId || existing.TerritoryId != row.TerritoryId)
            {
                _context.Remove(existing);
                _context.Add(row);
            }
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Delete(short EmployeeId, string TerritoryId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.EmployeeId == EmployeeId && x.TerritoryId == TerritoryId);
        return row == null ? NotFound() : View(row);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short EmployeeId, string TerritoryId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.EmployeeId == EmployeeId && x.TerritoryId == TerritoryId);
        if (row == null) return NotFound();
        _context.Remove(row);
        if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        return View(row);
    }
}

