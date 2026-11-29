$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
Set-Location $root
$modules=@(
    @('Categories','Category','CategoryId','Categorías'),
    @('Customers','Customer','CustomerId','Clientes'),
    @('Employees','Employee','EmployeeId','Empleados'),
    @('Orders','Order','OrderId','Pedidos'),
    @('Products','Product','ProductId','Productos'),
    @('Regions','Region','RegionId','Regiones'),
    @('Shippers','Shipper','ShipperId','Transportistas'),
    @('Suppliers','Supplier','SupplierId','Proveedores'),
    @('Territories','Territory','TerritoryId','Territorios'),
    @('UsStates','UsState','StateId','Estados')
)
$includes=@{Products='.Include(x => x.Category).Include(x => x.Supplier)'; Orders='.Include(x => x.Customer).Include(x => x.Employee).Include(x => x.ShipViaNavigation)';Employees='.Include(x => x.ReportsToNavigation)';Territories='.Include(x => x.Region)'}
foreach($m in $modules){
    $name,$entity,$pk,$title=$m
    $file="NorthwindLab/Controllers/${name}Controller.cs"
    $s=Get-Content $file -Raw
    $s=$s.Replace(': Controller',': CrudController')
    $body=@"
public async Task<IActionResult> Index(int page = 1)
        {
            var total = await _context.$name.CountAsync();
            var pages = Math.Max(1, (int)Math.Ceiling(total / 5.0));
            page = Math.Clamp(page, 1, pages);
            ViewBag.Total = total;
            ViewBag.Page = page;
            ViewBag.Pages = pages;
            var rows = await _context.$name.AsNoTracking()$($includes[$name])
                .OrderBy(x => x.$pk).Skip((page - 1) * 5).Take(5).ToListAsync();
            return View(rows);
        }

        // GET:
"@
    $s=[regex]::Replace($s,'public async Task<IActionResult> Index\(\).*?// GET:', $body,[Text.RegularExpressions.RegexOptions]::Singleline)
    foreach($pair in @(@('CategoryId','CategoryName'),@('SupplierId','CompanyName'),@('CustomerId','CompanyName'),@('EmployeeId','LastName'),@('ShipperId','CompanyName'),@('RegionId','RegionDescription'))){
        $s=$s.Replace('"'+$pair[0]+'", "'+$pair[0]+'"','"'+$pair[0]+'", "'+$pair[1]+'"')
    }
    # Failed saves redisplay forms and retain their validation messages.
    $s=$s.Replace('await _context.SaveChangesAsync();'+"`r`n"+'                return RedirectToAction(nameof(Index));','if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));')
    $s=$s.Replace('await _context.SaveChangesAsync();'+"`r`n"+'                }','if (!await SaveAsync(_context)) return View('+ $entity.Substring(0,1).ToLower()+$entity.Substring(1)+');'+"`r`n"+'                }')
    $variable=$entity.Substring(0,1).ToLower()+$entity.Substring(1)
    $s=$s.Replace('await _context.SaveChangesAsync();'+"`r`n"+'            return RedirectToAction(nameof(Index));','if (!await SaveAsync(_context)) return View('+ $variable+');'+"`r`n"+'            return RedirectToAction(nameof(Index));')
    # Identity keys are assigned by PostgreSQL, not supplied by the client.
    if($name -notin @('Customers','Territories')){
        $s=$s.Replace("_context.Add($variable);","$variable.$pk = 0;`n                _context.Add($variable);")
    }
    Set-Content $file $s -Encoding UTF8
    $index="NorthwindLab/Views/$name/Index.cshtml"
    $v=Get-Content $index -Raw
    $v += "`n<partial name=`"_Pagination`" />`n"
    $v=$v.Replace('ViewData["Title"] = "Index";', 'ViewData["Title"] = "'+$title+'";').Replace('<h1>Index</h1>',"<h1>$title</h1>")
    Set-Content $index $v -Encoding UTF8
    if($name -notin @('Customers','Territories')){
        $file="NorthwindLab/Views/$name/Create.cshtml"
        $v=Get-Content $file -Raw
        $v=[regex]::Replace($v,'<div class="form-group">\s*<label asp-for="'+$pk+'".*?</div>','',[Text.RegularExpressions.RegexOptions]::Singleline)
        Set-Content $file $v -Encoding UTF8
    }
}
