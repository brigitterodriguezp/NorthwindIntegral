using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindLab.Data;
using NorthwindLab.Models;
namespace NorthwindLab.Controllers;

public class CategoriesController(NorthwindContext context) : CrudController
{
    private readonly NorthwindContext _context = context;
    private IQueryable<Category> Query() => _context.Categories;
    private async Task Lists(Category? row = null)
    {
        
        await Task.CompletedTask;
    }
    public async Task<IActionResult> Index(int page = 1)
    {
        var total = await _context.Categories.CountAsync();
        var pages = Math.Max(1, (int)Math.Ceiling(total / 5.0));
        page = Math.Clamp(page, 1, pages);
        ViewBag.Total = total; ViewBag.Page = page; ViewBag.Pages = pages;
        return View(await Query().AsNoTracking().OrderBy(x => x.CategoryId).Skip((page - 1) * 5).Take(5).ToListAsync());
    }
    public async Task<IActionResult> Details(short CategoryId)
    {
        var row = await Query().AsNoTracking().FirstOrDefaultAsync(x => x.CategoryId == CategoryId);
        return row == null ? NotFound() : View(row);
    }
    public async Task<IActionResult> Create() { await Lists(); return View(new Category()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CategoryId,CategoryName,Description,Picture")] Category row)
    {
        row.CategoryId = 0;
        if (ModelState.IsValid)
        {
            _context.Add(row);
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Edit(short CategoryId)
    {
        var row = await _context.Categories.FirstOrDefaultAsync(x => x.CategoryId == CategoryId);
        if (row == null) return NotFound();
        await Lists(row); return View(row);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short CategoryId, [Bind("CategoryId,CategoryName,Description,Picture")] Category row)
    {
        var existing = await _context.Categories.FirstOrDefaultAsync(x => x.CategoryId == CategoryId);
        if (existing == null) return NotFound();
        if (ModelState.IsValid)
        {
            existing.CategoryName = row.CategoryName;
        existing.Description = row.Description;
        existing.Picture = row.Picture;
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Delete(short CategoryId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.CategoryId == CategoryId);
        return row == null ? NotFound() : View(row);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short CategoryId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.CategoryId == CategoryId);
        if (row == null) return NotFound();
        _context.Remove(row);
        if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        return View(row);
    }
}
