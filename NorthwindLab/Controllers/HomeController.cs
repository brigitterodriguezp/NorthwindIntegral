using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindLab.Data;
using NorthwindLab.Models;
namespace NorthwindLab.Controllers;
public class HomeController(NorthwindContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.TotalCategories = await context.Categories.CountAsync();
        ViewBag.TotalCustomers = await context.Customers.CountAsync();
        ViewBag.TotalEmployees = await context.Employees.CountAsync();
        ViewBag.TotalOrders = await context.Orders.CountAsync();
        ViewBag.TotalProducts = await context.Products.CountAsync();
        ViewBag.TotalRegions = await context.Regions.CountAsync();
        ViewBag.TotalShippers = await context.Shippers.CountAsync();
        ViewBag.TotalSuppliers = await context.Suppliers.CountAsync();
        ViewBag.TotalTerritories = await context.Territories.CountAsync();
        ViewBag.TotalUsStates = await context.UsStates.CountAsync();
        ViewBag.TotalOrderDetails = await context.OrderDetails.CountAsync();
        ViewBag.TotalEmployeeTerritories = await context.EmployeeTerritories.CountAsync();
        return View();
    }
    public IActionResult Privacy() => View();
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
