param([string]$BaseUrl='http://localhost:5080')
$ErrorActionPreference='Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)
$session=New-Object Microsoft.PowerShell.Commands.WebRequestSession
function GetPage($path){(Invoke-WebRequest ($BaseUrl+$path) -WebSession $session -UseBasicParsing).Content}
function Submit($path,$data){
 $html=GetPage $path
 $data.__RequestVerificationToken=[regex]::Match($html,'name="__RequestVerificationToken" type="hidden" value="([^"]+)"').Groups[1].Value
 (Invoke-WebRequest ($BaseUrl+$path) -Method Post -Body $data -WebSession $session -UseBasicParsing).Content
}
$results=@()
foreach($fixture in @(@{Module='Categories';Key='CategoryId';Field='Picture';Data=@{CategoryName='BINTEST';Description='Inicial';Picture='AQIDBA=='}},@{Module='Employees';Key='EmployeeId';Field='Photo';Data=@{FirstName='BINTEST';LastName='BINTEST';Notes='Inicial';Photo='AQIDBA=='}})){
 $module=$fixture.Module;$keyName=$fixture.Key;$field=$fixture.Field;$data=$fixture.Data
 $created=Submit ("/$module/Create") $data
 if($created -notmatch 'realizada correctamente'){throw "Create binario falló: $module"}
 $last=GetPage ("/$module`?page=2147483647")
 $id=([regex]::Matches($last,"/$module/Details\?$keyName=([^`"&]+)") | Select-Object -Last 1).Groups[1].Value
 $query='?'+$keyName+'='+$id
 try {
  $edit=GetPage ("/$module/Edit"+$query)
  if($edit -notmatch ('<input(?=[^>]*name="'+$field+'")(?=[^>]*value="AQIDBA==")[^>]*>')){throw "Base64 incorrecto en formulario: $module"}
  $data[$keyName]=$id
  if($module -eq 'Categories'){$data.Description='Editado'}else{$data.Notes='Editado'}
  $updated=Submit ("/$module/Edit"+$query) $data
  if($updated -notmatch 'realizada correctamente'){throw "Edit binario falló: $module"}
  $edit=GetPage ("/$module/Edit"+$query)
  if($edit -notmatch ('<input(?=[^>]*name="'+$field+'")(?=[^>]*value="AQIDBA==")[^>]*>')){throw "Se perdió imagen: $module"}
  $results+="$module`: crear, mostrar y conservar bytes al editar: OK"
 } finally { $deleted=Submit ("/$module/Delete"+$query) @{}; if($deleted -notmatch 'realizada correctamente'){throw 'No se eliminó fixture binario'} }
}
$results | Set-Content docs/binary-test-results.txt -Encoding UTF8
$results

