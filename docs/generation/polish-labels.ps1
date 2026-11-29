Set-Location (Split-Path $PSScriptRoot -Parent)
$labels=@{ProductId='Código de producto';ProductName='Producto';CategoryId='Categoría';CategoryName='Nombre de categoría';SupplierId='Proveedor';CompanyName='Empresa';ContactName='Contacto';ContactTitle='Cargo';QuantityPerUnit='Presentación';UnitPrice='Precio unitario';UnitsInStock='Existencias';UnitsOnOrder='Unidades pedidas';ReorderLevel='Nivel de reposición';Discontinued='Descontinuado';Description='Descripción';Picture='Imagen';CustomerId='Cliente';Address='Dirección';City='Ciudad';Region='Región';Country='País';PostalCode='Código postal';Phone='Teléfono';Fax='Fax';EmployeeId='Empleado';LastName='Apellidos';FirstName='Nombres';Title='Cargo';TitleOfCourtesy='Tratamiento';BirthDate='Nacimiento';HireDate='Contratación';HomePhone='Teléfono';Extension='Extensión';Photo='Foto';Notes='Notas';ReportsTo='Supervisor';PhotoPath='Ruta de foto';OrderId='Pedido';OrderDate='Fecha del pedido';RequiredDate='Fecha requerida';ShippedDate='Fecha de envío';ShipVia='Transportista';Freight='Flete';ShipName='Destinatario';ShipAddress='Dirección de envío';ShipCity='Ciudad de envío';ShipRegion='Región de envío';ShipCountry='País de envío';ShipPostalCode='Código postal de envío';Quantity='Cantidad';Discount='Descuento';RegionId='Región';RegionDescription='Nombre de región';ShipperId='Transportista';Homepage='Página web';TerritoryId='Territorio';TerritoryDescription='Nombre del territorio';StateId='Código de estado';StateName='Estado';StateAbbr='Abreviatura';StateRegion='Región del estado'}
foreach($f in Get-ChildItem NorthwindLab/Models/*.cs){
 $s=Get-Content $f.FullName -Raw -Encoding UTF8
 if(!$s.Contains('using System.ComponentModel.DataAnnotations;')){continue}
 $s=[regex]::Replace($s,'public (string\??|short\??|decimal\??|bool|DateOnly\??|byte\[\]\??) (\w+) \{ get; set; \}',{param($m) $name=$m.Groups[2].Value; if($labels.ContainsKey($name)){return '[Display(Name = "'+$labels[$name]+'")]' + "`n    " + $m.Value};return $m.Value})
 Set-Content $f.FullName $s -Encoding UTF8
}
$related=@{Products=@{CategoryId='Category?.CategoryName';SupplierId='Supplier?.CompanyName'};Orders=@{CustomerId='Customer?.CompanyName';EmployeeId='Employee?.LastName';ShipVia='ShipViaNavigation?.CompanyName'};Employees=@{ReportsTo='ReportsToNavigation?.LastName'};Territories=@{RegionId='Region?.RegionDescription'};OrderDetails=@{ProductId='Product?.ProductName'};EmployeeTerritories=@{EmployeeId='Employee?.LastName';TerritoryId='Territory?.TerritoryDescription'}}
foreach($module in $related.Keys){foreach($action in @('Details','Delete')){
 $f="NorthwindLab/Views/$module/$action.cshtml";$s=Get-Content $f -Raw -Encoding UTF8
 foreach($field in $related[$module].Keys){$s=$s.Replace('@Html.DisplayFor(x => x.'+$field+')','@Html.DisplayFor(x => x.'+$field+') · @(Model.'+$related[$module][$field]+')')}
 Set-Content $f $s -Encoding UTF8
}}

