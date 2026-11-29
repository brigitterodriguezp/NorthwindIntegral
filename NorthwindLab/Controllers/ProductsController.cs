using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindLab.Data;
using NorthwindLab.Models;
namespace NorthwindLab.Controllers;

public class ProductsController(NorthwindContext context) : CrudController
{
    private readonly NorthwindContext _context = context;
    private IQueryable<Product> Query() => _context.Products.Include(x => x.Supplier).Include(x => x.Category);
    private async Task Lists(Product? row = null)
    {
        ViewData["SupplierId"] = new SelectList(await _context.Suppliers.AsNoTracking().OrderBy(x => x.SupplierId).ToListAsync(), "SupplierId", "CompanyName", row?.SupplierId);
        ViewData["CategoryId"] = new SelectList(await _context.Categories.AsNoTracking().OrderBy(x => x.CategoryId).ToListAsync(), "CategoryId", "CategoryName", row?.CategoryId);
        await Task.CompletedTask;
    }
    public async Task<IActionResult> Index(int page = 1)
    {
        var total = await _context.Products.CountAsync();
        var pages = Math.Max(1, (int)Math.Ceiling(total / 5.0));
        page = Math.Clamp(page, 1, pages);
        ViewBag.Total = total; ViewBag.Page = page; ViewBag.Pages = pages;
        return View(await Query().AsNoTracking().OrderBy(x => x.ProductId).Skip((page - 1) * 5).Take(5).ToListAsync());
    }
    public async Task<IActionResult> Details(short ProductId)
    {
        var row = await Query().AsNoTracking().FirstOrDefaultAsync(x => x.ProductId == ProductId);
        return row == null ? NotFound() : View(row);
    }
    public async Task<IActionResult> Create() { await Lists(); return View(new Product()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ProductId,ProductName,SupplierId,CategoryId,QuantityPerUnit,UnitPrice,UnitsInStock,UnitsOnOrder,ReorderLevel,Discontinued")] Product row)
    {
        row.ProductId = 0;
        if (ModelState.IsValid)
        {
            _context.Add(row);
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Edit(short ProductId)
    {
        var row = await _context.Products.FirstOrDefaultAsync(x => x.ProductId == ProductId);
        if (row == null) return NotFound();
        await Lists(row); return View(row);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short ProductId, [Bind("ProductId,ProductName,SupplierId,CategoryId,QuantityPerUnit,UnitPrice,UnitsInStock,UnitsOnOrder,ReorderLevel,Discontinued")] Product row)
    {
        var existing = await _context.Products.FirstOrDefaultAsync(x => x.ProductId == ProductId);
        if (existing == null) return NotFound();
        if (ModelState.IsValid)
        {
            existing.ProductName = row.ProductName;
        existing.SupplierId = row.SupplierId;
        existing.CategoryId = row.CategoryId;
        existing.QuantityPerUnit = row.QuantityPerUnit;
        existing.UnitPrice = row.UnitPrice;
        existing.UnitsInStock = row.UnitsInStock;
        existing.UnitsOnOrder = row.UnitsOnOrder;
        existing.ReorderLevel = row.ReorderLevel;
        existing.Discontinued = row.Discontinued;
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Delete(short ProductId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.ProductId == ProductId);
        return row == null ? NotFound() : View(row);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short ProductId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.ProductId == ProductId);
        if (row == null) return NotFound();
        _context.Remove(row);
        if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        return View(row);
    }
}
