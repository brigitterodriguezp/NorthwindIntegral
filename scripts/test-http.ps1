param([string]$BaseUrl='http://localhost:5080')
$ErrorActionPreference='Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)
$session=New-Object Microsoft.PowerShell.Commands.WebRequestSession
$results=[Collections.Generic.List[object]]::new()
function Assert($condition,$name){if(!$condition){throw "FALLO: $name"}; $results.Add([pscustomobject]@{Prueba=$name;Resultado='OK'}); Write-Output "OK $name"}
function GetPage($path){(Invoke-WebRequest ($BaseUrl+$path) -WebSession $session -UseBasicParsing).Content}
function Submit($path,$data){
 $html=GetPage $path
 $token=[regex]::Match($html,'name="__RequestVerificationToken" type="hidden" value="([^"]+)"').Groups[1].Value
 if(!$token){throw "Falta token en $path"}
 $body=@{}; foreach($key in $data.Keys){$body[$key]=$data[$key]}; $body.__RequestVerificationToken=$token
 (Invoke-WebRequest ($BaseUrl+$path) -Method Post -Body $body -WebSession $session -UseBasicParsing).Content
}
function RowCount($html){[regex]::Matches([regex]::Match($html,'(?s)<tbody>(.*?)</tbody>').Groups[1].Value,'<tr>').Count}
$modules=Get-Content docs/modules.json -Raw -Encoding UTF8 | ConvertFrom-Json
foreach($m in $modules){
 $html=GetPage ('/'+$m.Controller)
 Assert ((RowCount $html) -le 5) ($m.Controller+' listado máximo cinco')
 $low=GetPage ('/'+$m.Controller+'?page=-20'); Assert ($low -match 'gina 1 de') ($m.Controller+' límite inferior')
 $high=GetPage ('/'+$m.Controller+'?page=2147483647'); Assert ((RowCount $high) -le 5) ($m.Controller+' límite superior')
 $create=GetPage ('/'+$m.Controller+'/Create'); Assert ($create -match '__RequestVerificationToken') ($m.Controller+' formulario protegido')
}
$fixtures=@(
@{Module='Categories';Key='CategoryId';Data=@{CategoryName='LABTEST';Description='Prueba'};Field='Description';New='Editado'},
@{Module='Customers';Key='CustomerId';Data=@{CustomerId='ZZLAB';CompanyName='LABTEST'};Field='CompanyName';New='Editado'},
@{Module='Employees';Key='EmployeeId';Data=@{FirstName='LABTEST';LastName='LABTEST'};Field='FirstName';New='Editado'},
@{Module='Regions';Key='RegionId';Data=@{RegionDescription='LABTEST'};Field='RegionDescription';New='Editado'},
@{Module='Shippers';Key='ShipperId';Data=@{CompanyName='LABTEST'};Field='CompanyName';New='Editado'},
@{Module='Suppliers';Key='SupplierId';Data=@{CompanyName='LABTEST'};Field='CompanyName';New='Editado'},
@{Module='UsStates';Key='StateId';Data=@{StateName='LABTEST'};Field='StateName';New='Editado'},
@{Module='Products';Key='ProductId';Data=@{ProductName='LABTEST';UnitPrice='2.50';Discontinued='false'};Field='ProductName';New='Editado'},
@{Module='Orders';Key='OrderId';Data=@{ShipName='LABTEST';Freight='2.50'};Field='ShipName';New='Editado'},
@{Module='Territories';Key='TerritoryId';Data=@{TerritoryId='ZZLAB';TerritoryDescription='LABTEST';RegionId='1'};Field='TerritoryDescription';New='Editado'}
)
$ids=@{}
foreach($f in $fixtures){
 $html=Submit ('/'+$f.Module+'/Create') $f.Data
 Assert ($html -match 'realizada correctamente') ($f.Module+' Create persistido')
 # New identity rows sort last; string test keys also sort last in this database.
 $last=GetPage ('/'+$f.Module+'?page=2147483647')
 $key=if($f.Data.ContainsKey($f.Key)){$f.Data[$f.Key]}else{ [regex]::Matches($last,('/'+$f.Module+'/Details\?'+$f.Key+'=([^"&]+)')) | Select-Object -Last 1 | ForEach-Object {$_.Groups[1].Value} }
 Assert (![string]::IsNullOrEmpty($key)) ($f.Module+' clave recuperada')
 $ids[$f.Module]=$key; $f.Data[$f.Key]=$key; $query='?'+$f.Key+'='+$key
 $details=GetPage ('/'+$f.Module+'/Details'+$query); Assert ($details -match 'LABTEST') ($f.Module+' Details')
 $f.Data[$f.Field]=$f.New; $edited=Submit ('/'+$f.Module+'/Edit'+$query) $f.Data
 Assert ($edited -match 'realizada correctamente') ($f.Module+' Edit')
 $details=GetPage ('/'+$f.Module+'/Details'+$query); Assert ($details -match 'Editado') ($f.Module+' Edit persistido')
}
$data=@{OrderId=$ids.Orders;ProductId=$ids.Products;UnitPrice='5.50';Quantity='2';Discount='0.1'}
$query='?OrderId='+$ids.Orders+'&ProductId='+$ids.Products
Assert ((Submit '/OrderDetails/Create' $data) -match 'realizada correctamente') 'OrderDetails Create compuesto'
$data.Quantity='3'; Assert ((Submit ('/OrderDetails/Edit'+$query) $data) -match 'realizada correctamente') 'OrderDetails Edit compuesto'
Assert ((GetPage ('/OrderDetails/Details'+$query)) -match '>3</dd>') 'OrderDetails persistencia'
Assert ((Submit ('/Products/Delete?ProductId='+$ids.Products) @{}) -match 'registros relacionados') 'Delete bloqueado por FK'
Assert ((Submit '/OrderDetails/Create' $data) -match 'Ya existe') 'Clave compuesta duplicada'
$data.Discount='2'; Assert ((Submit '/OrderDetails/Create' $data) -match 'descuento debe') 'Validación rango descuento'
Assert ((Submit ('/OrderDetails/Delete'+$query) @{}) -match 'realizada correctamente') 'OrderDetails Delete'
$data=@{EmployeeId=$ids.Employees;TerritoryId='ZZLAB'}
$query='?EmployeeId='+$ids.Employees+'&TerritoryId=ZZLAB'
Assert ((Submit '/EmployeeTerritories/Create' $data) -match 'realizada correctamente') 'EmployeeTerritories Create'
$data.originalEmployeeId=$ids.Employees; $data.originalTerritoryId='ZZLAB'; $data.TerritoryId='01581'
Assert ((Submit ('/EmployeeTerritories/Edit'+$query) $data) -match 'realizada correctamente') 'EmployeeTerritories Edit clave'
$query='?EmployeeId='+$ids.Employees+'&TerritoryId=01581'
Assert ((GetPage ('/EmployeeTerritories/Details'+$query)) -match '01581') 'EmployeeTerritories persistencia'
Assert ((Submit ('/EmployeeTerritories/Delete'+$query) @{}) -match 'realizada correctamente') 'EmployeeTerritories Delete'
Assert ((Submit '/Products/Create' @{ProductName='';Discontinued='false'}) -match 'obligatorio') 'Validación requerido'
Assert ((Submit '/Categories/Create' @{CategoryName=('x'*16)}) -match 'longitud') 'Validación longitud'
foreach($f in $fixtures){
 $query='?'+$f.Key+'='+$ids[$f.Module]
 Assert ((Submit ('/'+$f.Module+'/Delete'+$query) @{}) -match 'realizada correctamente') ($f.Module+' Delete')
}
$dashboard=GetPage '/'; foreach($m in $modules){Assert ($dashboard -match ('/'+$m.Controller)) ($m.Controller+' navegación dashboard')}
$results | ConvertTo-Json | Set-Content docs/test-results.json -Encoding UTF8
Write-Output ($results.Count.ToString()+' comprobaciones aprobadas')

