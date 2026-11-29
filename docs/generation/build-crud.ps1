$ErrorActionPreference='Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)
$modules=@(
@('Categories','Category','CategoryId','Categorías'),@('Customers','Customer','CustomerId','Clientes'),
@('Employees','Employee','EmployeeId','Empleados'),@('Orders','Order','OrderId','Pedidos'),
@('Products','Product','ProductId','Productos'),@('Regions','Region','RegionId','Regiones'),
@('Shippers','Shipper','ShipperId','Transportistas'),@('Suppliers','Supplier','SupplierId','Proveedores'),
@('Territories','Territory','TerritoryId','Territorios'),@('UsStates','UsState','StateId','Estados'),
@('OrderDetails','OrderDetail','OrderId,ProductId','Detalles de pedidos'),
@('EmployeeTerritories','EmployeeTerritory','EmployeeId,TerritoryId','Empleados y territorios'))
$refs=@{
CategoryId=@('Categories','CategoryId','CategoryName','Category');SupplierId=@('Suppliers','SupplierId','CompanyName','Supplier');
CustomerId=@('Customers','CustomerId','CompanyName','Customer');EmployeeId=@('Employees','EmployeeId','LastName','Employee');
ShipVia=@('Shippers','ShipperId','CompanyName','ShipViaNavigation');RegionId=@('Regions','RegionId','RegionDescription','Region');
ReportsTo=@('Employees','EmployeeId','LastName','ReportsToNavigation');ProductId=@('Products','ProductId','ProductName','Product');
OrderId=@('Orders','OrderId','OrderId','Order');TerritoryId=@('Territories','TerritoryId','TerritoryDescription','Territory')}
$context=Get-Content NorthwindLab/Data/NorthwindContext.cs -Raw -Encoding UTF8
$catalog=@()
foreach($m in $modules){
 $name,$entity,$keyText,$title=$m; $keys=$keyText.Split(',')
 $model=Get-Content "NorthwindLab/Models/$entity.cs" -Raw -Encoding UTF8
 $props=@([regex]::Matches($model,'public (string\??|short\??|decimal\??|bool|DateOnly\??|byte\[\]\??) (\w+) \{ get; set; \}') | ForEach-Object { @{Type=$_.Groups[1].Value;Name=$_.Groups[2].Value} })
 $identity=$keys.Count -eq 1 -and $props[0].Type -eq 'short'
 $fk=@{}; foreach($p in $props){if($refs.ContainsKey($p.Name) -and ($p.Name -notin $keys -or $keys.Count -gt 1)){$fk[$p.Name]=$refs[$p.Name]}}
 $parameters=($keys | ForEach-Object { $k=$_; ($props | Where-Object Name -eq $k).Type.TrimEnd('?')+' '+$k }) -join ', '
 $predicate=($keys | ForEach-Object {"x.$_ == $_"}) -join ' && '
 $order='.OrderBy(x => x.'+$keys[0]+')'; foreach($k in $keys | Select-Object -Skip 1){$order+=".ThenBy(x => x.$k)"}
 $includes=($fk.Values | ForEach-Object {'.Include(x => x.'+$_[3]+')'}) -join ''
 $listLines=($fk.Keys | ForEach-Object { $r=$fk[$_]; 'ViewData["'+$_+'"] = new SelectList(await _context.'+$r[0]+'.AsNoTracking().OrderBy(x => x.'+$r[1]+').ToListAsync(), "'+$r[1]+'", "'+$r[2]+'", row?.'+$_+');' }) -join "`n        "
 $bind=($props.Name) -join ','
 $assignment=($props | Where-Object {$_.Name -notin $keys} | ForEach-Object { 'existing.'+$_.Name+' = row.'+$_.Name+';' }) -join "`n        "
 $identityReset=if($identity){'row.'+$keys[0]+' = 0;'}else{''}
 $source=@"
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindLab.Data;
using NorthwindLab.Models;
namespace NorthwindLab.Controllers;

public class ${name}Controller(NorthwindContext context) : CrudController
{
    private readonly NorthwindContext _context = context;
    private IQueryable<$entity> Query() => _context.$name$includes;
    private async Task Lists($entity`? row = null)
    {
        $listLines
        await Task.CompletedTask;
    }
    public async Task<IActionResult> Index(int page = 1)
    {
        var total = await _context.$name.CountAsync();
        var pages = Math.Max(1, (int)Math.Ceiling(total / 5.0));
        page = Math.Clamp(page, 1, pages);
        ViewBag.Total = total; ViewBag.Page = page; ViewBag.Pages = pages;
        return View(await Query().AsNoTracking()$order.Skip((page - 1) * 5).Take(5).ToListAsync());
    }
    public async Task<IActionResult> Details($parameters)
    {
        var row = await Query().AsNoTracking().FirstOrDefaultAsync(x => $predicate);
        return row == null ? NotFound() : View(row);
    }
    public async Task<IActionResult> Create() { await Lists(); return View(new $entity()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("$bind")] $entity row)
    {
        $identityReset
        if (ModelState.IsValid)
        {
            _context.Add(row);
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Edit($parameters)
    {
        var row = await _context.$name.FirstOrDefaultAsync(x => $predicate);
        if (row == null) return NotFound();
        await Lists(row); return View(row);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit($parameters, [Bind("$bind")] $entity row)
    {
        var existing = await _context.$name.FirstOrDefaultAsync(x => $predicate);
        if (existing == null) return NotFound();
        if (ModelState.IsValid)
        {
            $assignment
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Delete($parameters)
    {
        var row = await Query().FirstOrDefaultAsync(x => $predicate);
        return row == null ? NotFound() : View(row);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed($parameters)
    {
        var row = await Query().FirstOrDefaultAsync(x => $predicate);
        if (row == null) return NotFound();
        _context.Remove(row);
        if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        return View(row);
    }
}
"@
 Set-Content "NorthwindLab/Controllers/${name}Controller.cs" $source -Encoding UTF8
 $dir="NorthwindLab/Views/$name"; New-Item -ItemType Directory -Force $dir | Out-Null
 $routes=($keys | ForEach-Object {'asp-route-'+$_+'="@item.'+$_+'"'}) -join ' '
 $modelRoutes=$routes.Replace('@item.','@Model.')
 $visible=@($props | Where-Object {$_.Type -notlike 'byte*'})
 $heads=($visible | ForEach-Object {'<th>@Html.DisplayNameFor(x => x.'+$_.Name+')</th>'}) -join "`n"
 $cells=($visible | ForEach-Object { $field=$_.Name; if($fk.ContainsKey($field)){$r=$fk[$field]; '<td>@(item.'+$r[3]+'?.'+$r[2]+'.ToString() ?? "—")</td>'}else{'<td>@Html.DisplayFor(x => item.'+$field+')</td>'} }) -join "`n"
 $index=@"
@model IEnumerable<NorthwindLab.Models.$entity>
@{ ViewData["Title"] = "$title"; }
<div class="page-heading"><h1>$title</h1><a class="btn btn-primary" asp-action="Create">Crear registro</a></div>
<div class="table-responsive"><table class="table table-striped"><thead><tr>$heads<th>Acciones</th></tr></thead>
<tbody>@foreach(var item in Model){<tr>$cells<td class="text-nowrap"><a asp-action="Details" $routes>Detalles</a> · <a asp-action="Edit" $routes>Editar</a> · <a asp-action="Delete" $routes>Eliminar</a></td></tr>}</tbody></table></div>
@if(!Model.Any()){<p>No hay registros. Puedes crear el primero.</p>}
<partial name="_Pagination" />
"@
 Set-Content "$dir/Index.cshtml" $index -Encoding UTF8
 foreach($action in @('Create','Edit')){
  $fields=@(); foreach($p in $props){
   $field=$p.Name
   if($action -eq 'Create' -and $identity -and $field -in $keys){continue}
   if($action -eq 'Edit' -and $field -in $keys){$fields+='<input type="hidden" asp-for="'+$field+'" /><p><strong>'+ $field+'</strong>: @Model.'+$field+'</p>'; continue}
   $input=if($fk.ContainsKey($field)){'<select class="form-select" asp-for="'+$field+'" asp-items="ViewBag.'+$field+'"><option value="">Seleccionar</option></select>'}elseif($p.Type -like 'byte*'){'<input class="form-control" asp-for="'+$field+'" /><small>Contenido binario en Base64; vacío si no corresponde.</small>'}elseif($p.Type -eq 'bool'){'<input class="form-check-input" asp-for="'+$field+'" />'}elseif($p.Type -like 'DateOnly*'){'<input type="date" class="form-control" asp-for="'+$field+'" />'}elseif($p.Type -like 'decimal*'){'<input type="number" step="0.001" class="form-control" asp-for="'+$field+'" />'}else{'<input class="form-control" asp-for="'+$field+'" />'}
   $fields+='<div class="col-md-6 mb-3"><label class="form-label" asp-for="'+$field+'"></label>'+$input+'<span class="text-danger" asp-validation-for="'+$field+'"></span></div>'
  }
  $label=if($action -eq 'Create'){'Crear'}else{'Editar'}
  $form=@"
@model NorthwindLab.Models.$entity
@{ ViewData["Title"] = "$label $title"; }
<h1>$label $title</h1>
<form asp-action="$action" $modelRoutes method="post"><div asp-validation-summary="All" class="text-danger" role="alert"></div>
<div class="row">$($fields -join "`n")</div>
<button class="btn btn-primary" type="submit">Guardar</button> <a asp-action="Index" class="btn btn-outline-secondary">Volver al listado</a></form>
@section Scripts { <partial name="_ValidationScriptsPartial" /> }
"@
  Set-Content "$dir/$action.cshtml" $form -Encoding UTF8
 }
 $details=($visible | ForEach-Object {'<dt class="col-sm-4">@Html.DisplayNameFor(x => x.'+$_.Name+')</dt><dd class="col-sm-8">@Html.DisplayFor(x => x.'+$_.Name+')</dd>'}) -join "`n"
 foreach($action in @('Details','Delete')){
  $label=if($action -eq 'Delete'){'Eliminar'}else{'Detalles de'}
  $button=if($action -eq 'Delete'){'<p>Confirma la eliminación. Las relaciones existentes pueden impedirla.</p><form asp-action="Delete" '+$modelRoutes+' method="post"><button class="btn btn-danger">Confirmar eliminación</button></form>'}else{'<a asp-action="Edit" '+$modelRoutes+' class="btn btn-primary">Editar</a>'}
  Set-Content "$dir/$action.cshtml" @"
@model NorthwindLab.Models.$entity
@{ ViewData["Title"] = "$label $title"; }
<h1>$label $title</h1><div asp-validation-summary="All" class="text-danger" role="alert"></div>
<dl class="row">$details</dl>$button
<a class="btn btn-outline-secondary mt-3" asp-action="Index">Volver al listado</a>
"@ -Encoding UTF8
 }
 $catalog+=@{Controller=$name;Title=$title;Entity=$entity}
}
$catalog | ConvertTo-Json | Set-Content docs/modules.json -Encoding UTF8

