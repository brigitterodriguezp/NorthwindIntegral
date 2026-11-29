using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindLab.Data;
using NorthwindLab.Models;
namespace NorthwindLab.Controllers;

public class UsStatesController(NorthwindContext context) : CrudController
{
    private readonly NorthwindContext _context = context;
    private IQueryable<UsState> Query() => _context.UsStates;
    private async Task Lists(UsState? row = null)
    {
        
        await Task.CompletedTask;
    }
    public async Task<IActionResult> Index(int page = 1)
    {
        var total = await _context.UsStates.CountAsync();
        var pages = Math.Max(1, (int)Math.Ceiling(total / 5.0));
        page = Math.Clamp(page, 1, pages);
        ViewBag.Total = total; ViewBag.Page = page; ViewBag.Pages = pages;
        return View(await Query().AsNoTracking().OrderBy(x => x.StateId).Skip((page - 1) * 5).Take(5).ToListAsync());
    }
    public async Task<IActionResult> Details(short StateId)
    {
        var row = await Query().AsNoTracking().FirstOrDefaultAsync(x => x.StateId == StateId);
        return row == null ? NotFound() : View(row);
    }
    public async Task<IActionResult> Create() { await Lists(); return View(new UsState()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("StateId,StateName,StateAbbr,StateRegion")] UsState row)
    {
        row.StateId = 0;
        if (ModelState.IsValid)
        {
            _context.Add(row);
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Edit(short StateId)
    {
        var row = await _context.UsStates.FirstOrDefaultAsync(x => x.StateId == StateId);
        if (row == null) return NotFound();
        await Lists(row); return View(row);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short StateId, [Bind("StateId,StateName,StateAbbr,StateRegion")] UsState row)
    {
        var existing = await _context.UsStates.FirstOrDefaultAsync(x => x.StateId == StateId);
        if (existing == null) return NotFound();
        if (ModelState.IsValid)
        {
            existing.StateName = row.StateName;
        existing.StateAbbr = row.StateAbbr;
        existing.StateRegion = row.StateRegion;
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Delete(short StateId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.StateId == StateId);
        return row == null ? NotFound() : View(row);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short StateId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.StateId == StateId);
        if (row == null) return NotFound();
        _context.Remove(row);
        if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        return View(row);
    }
}
