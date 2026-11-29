using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindLab.Data;
using NorthwindLab.Models;
namespace NorthwindLab.Controllers;

public class OrdersController(NorthwindContext context) : CrudController
{
    private readonly NorthwindContext _context = context;
    private IQueryable<Order> Query() => _context.Orders.Include(x => x.Customer).Include(x => x.Employee).Include(x => x.ShipViaNavigation);
    private async Task Lists(Order? row = null)
    {
        ViewData["CustomerId"] = new SelectList(await _context.Customers.AsNoTracking().OrderBy(x => x.CustomerId).ToListAsync(), "CustomerId", "CompanyName", row?.CustomerId);
        ViewData["EmployeeId"] = new SelectList(await _context.Employees.AsNoTracking().OrderBy(x => x.EmployeeId).ToListAsync(), "EmployeeId", "LastName", row?.EmployeeId);
        ViewData["ShipVia"] = new SelectList(await _context.Shippers.AsNoTracking().OrderBy(x => x.ShipperId).ToListAsync(), "ShipperId", "CompanyName", row?.ShipVia);
        await Task.CompletedTask;
    }
    public async Task<IActionResult> Index(int page = 1)
    {
        var total = await _context.Orders.CountAsync();
        var pages = Math.Max(1, (int)Math.Ceiling(total / 5.0));
        page = Math.Clamp(page, 1, pages);
        ViewBag.Total = total; ViewBag.Page = page; ViewBag.Pages = pages;
        return View(await Query().AsNoTracking().OrderBy(x => x.OrderId).Skip((page - 1) * 5).Take(5).ToListAsync());
    }
    public async Task<IActionResult> Details(short OrderId)
    {
        var row = await Query().AsNoTracking().FirstOrDefaultAsync(x => x.OrderId == OrderId);
        return row == null ? NotFound() : View(row);
    }
    public async Task<IActionResult> Create() { await Lists(); return View(new Order()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("OrderId,CustomerId,EmployeeId,OrderDate,RequiredDate,ShippedDate,ShipVia,Freight,ShipName,ShipAddress,ShipCity,ShipRegion,ShipPostalCode,ShipCountry")] Order row)
    {
        row.OrderId = 0;
        if (ModelState.IsValid)
        {
            _context.Add(row);
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Edit(short OrderId)
    {
        var row = await _context.Orders.FirstOrDefaultAsync(x => x.OrderId == OrderId);
        if (row == null) return NotFound();
        await Lists(row); return View(row);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short OrderId, [Bind("OrderId,CustomerId,EmployeeId,OrderDate,RequiredDate,ShippedDate,ShipVia,Freight,ShipName,ShipAddress,ShipCity,ShipRegion,ShipPostalCode,ShipCountry")] Order row)
    {
        var existing = await _context.Orders.FirstOrDefaultAsync(x => x.OrderId == OrderId);
        if (existing == null) return NotFound();
        if (ModelState.IsValid)
        {
            existing.CustomerId = row.CustomerId;
        existing.EmployeeId = row.EmployeeId;
        existing.OrderDate = row.OrderDate;
        existing.RequiredDate = row.RequiredDate;
        existing.ShippedDate = row.ShippedDate;
        existing.ShipVia = row.ShipVia;
        existing.Freight = row.Freight;
        existing.ShipName = row.ShipName;
        existing.ShipAddress = row.ShipAddress;
        existing.ShipCity = row.ShipCity;
        existing.ShipRegion = row.ShipRegion;
        existing.ShipPostalCode = row.ShipPostalCode;
        existing.ShipCountry = row.ShipCountry;
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Delete(short OrderId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.OrderId == OrderId);
        return row == null ? NotFound() : View(row);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short OrderId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.OrderId == OrderId);
        if (row == null) return NotFound();
        _context.Remove(row);
        if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        return View(row);
    }
}
