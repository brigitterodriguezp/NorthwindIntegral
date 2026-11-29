using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindLab.Data;
using NorthwindLab.Models;
namespace NorthwindLab.Controllers;

public class OrderDetailsController(NorthwindContext context) : CrudController
{
    private readonly NorthwindContext _context = context;
    private IQueryable<OrderDetail> Query() => _context.OrderDetails.Include(x => x.Product).Include(x => x.Order);
    private async Task Lists(OrderDetail? row = null)
    {
        ViewData["ProductId"] = new SelectList(await _context.Products.AsNoTracking().OrderBy(x => x.ProductId).ToListAsync(), "ProductId", "ProductName", row?.ProductId);
        ViewData["OrderId"] = new SelectList(await _context.Orders.AsNoTracking().OrderBy(x => x.OrderId).ToListAsync(), "OrderId", "OrderId", row?.OrderId);
        await Task.CompletedTask;
    }
    public async Task<IActionResult> Index(int page = 1)
    {
        var total = await _context.OrderDetails.CountAsync();
        var pages = Math.Max(1, (int)Math.Ceiling(total / 5.0));
        page = Math.Clamp(page, 1, pages);
        ViewBag.Total = total; ViewBag.Page = page; ViewBag.Pages = pages;
        return View(await Query().AsNoTracking().OrderBy(x => x.OrderId).ThenBy(x => x.ProductId).Skip((page - 1) * 5).Take(5).ToListAsync());
    }
    public async Task<IActionResult> Details(short OrderId, short ProductId)
    {
        var row = await Query().AsNoTracking().FirstOrDefaultAsync(x => x.OrderId == OrderId && x.ProductId == ProductId);
        return row == null ? NotFound() : View(row);
    }
    public async Task<IActionResult> Create() { await Lists(); return View(new OrderDetail()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("OrderId,ProductId,UnitPrice,Quantity,Discount")] OrderDetail row)
    {
        
        if (ModelState.IsValid)
        {
            _context.Add(row);
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Edit(short OrderId, short ProductId)
    {
        var row = await _context.OrderDetails.FirstOrDefaultAsync(x => x.OrderId == OrderId && x.ProductId == ProductId);
        if (row == null) return NotFound();
        await Lists(row); return View(row);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short OrderId, short ProductId, [Bind("OrderId,ProductId,UnitPrice,Quantity,Discount")] OrderDetail row)
    {
        var existing = await _context.OrderDetails.FirstOrDefaultAsync(x => x.OrderId == OrderId && x.ProductId == ProductId);
        if (existing == null) return NotFound();
        if (ModelState.IsValid)
        {
            existing.UnitPrice = row.UnitPrice;
        existing.Quantity = row.Quantity;
        existing.Discount = row.Discount;
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Delete(short OrderId, short ProductId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.OrderId == OrderId && x.ProductId == ProductId);
        return row == null ? NotFound() : View(row);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short OrderId, short ProductId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.OrderId == OrderId && x.ProductId == ProductId);
        if (row == null) return NotFound();
        _context.Remove(row);
        if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        return View(row);
    }
}
