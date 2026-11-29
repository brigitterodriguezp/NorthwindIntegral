using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindLab.Data;
using NorthwindLab.Models;
namespace NorthwindLab.Controllers;

public class TerritoriesController(NorthwindContext context) : CrudController
{
    private readonly NorthwindContext _context = context;
    private IQueryable<Territory> Query() => _context.Territories.Include(x => x.Region);
    private async Task Lists(Territory? row = null)
    {
        ViewData["RegionId"] = new SelectList(await _context.Regions.AsNoTracking().OrderBy(x => x.RegionId).ToListAsync(), "RegionId", "RegionDescription", row?.RegionId);
        await Task.CompletedTask;
    }
    public async Task<IActionResult> Index(int page = 1)
    {
        var total = await _context.Territories.CountAsync();
        var pages = Math.Max(1, (int)Math.Ceiling(total / 5.0));
        page = Math.Clamp(page, 1, pages);
        ViewBag.Total = total; ViewBag.Page = page; ViewBag.Pages = pages;
        return View(await Query().AsNoTracking().OrderBy(x => x.TerritoryId).Skip((page - 1) * 5).Take(5).ToListAsync());
    }
    public async Task<IActionResult> Details(string TerritoryId)
    {
        var row = await Query().AsNoTracking().FirstOrDefaultAsync(x => x.TerritoryId == TerritoryId);
        return row == null ? NotFound() : View(row);
    }
    public async Task<IActionResult> Create() { await Lists(); return View(new Territory()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("TerritoryId,TerritoryDescription,RegionId")] Territory row)
    {
        
        if (ModelState.IsValid)
        {
            _context.Add(row);
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Edit(string TerritoryId)
    {
        var row = await _context.Territories.FirstOrDefaultAsync(x => x.TerritoryId == TerritoryId);
        if (row == null) return NotFound();
        await Lists(row); return View(row);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string TerritoryId, [Bind("TerritoryId,TerritoryDescription,RegionId")] Territory row)
    {
        var existing = await _context.Territories.FirstOrDefaultAsync(x => x.TerritoryId == TerritoryId);
        if (existing == null) return NotFound();
        if (ModelState.IsValid)
        {
            existing.TerritoryDescription = row.TerritoryDescription;
        existing.RegionId = row.RegionId;
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Delete(string TerritoryId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.TerritoryId == TerritoryId);
        return row == null ? NotFound() : View(row);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string TerritoryId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.TerritoryId == TerritoryId);
        if (row == null) return NotFound();
        _context.Remove(row);
        if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        return View(row);
    }
}
