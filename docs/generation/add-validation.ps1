$ErrorActionPreference='Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)
$context=Get-Content NorthwindLab/Data/NorthwindContext.cs -Raw -Encoding UTF8
foreach($module in (Get-Content docs/modules.json -Raw -Encoding UTF8 | ConvertFrom-Json)){
 $entity=$module.Entity; $file="NorthwindLab/Models/$entity.cs"; $s=Get-Content $file -Raw -Encoding UTF8
 if($s.Contains('using System.ComponentModel.DataAnnotations;')){continue}
 $block=[regex]::Match($context,'modelBuilder.Entity<'+$entity+'>.*?(?=modelBuilder.Entity<|OnModelCreatingPartial)',[Text.RegularExpressions.RegexOptions]::Singleline).Value
 $s=[regex]::Replace($s,'public (string\??|short\??|decimal\??|bool|DateOnly\??|byte\[\]\??) (\w+) \{ get; set; \}',{
  param($match)
  $type=$match.Groups[1].Value; $field=$match.Groups[2].Value; $a=''
  $max=[regex]::Match($block,'entity.Property\(e => e\.'+$field+'\)\s*\.HasMaxLength\((\d+)\)')
  if($type -eq 'string'){$a+='[Required(ErrorMessage = "Este campo es obligatorio.")]'+"`n    "}
  if($max.Success){$a+='[StringLength('+$max.Groups[1].Value+', ErrorMessage = "Supera la longitud permitida.")]'+"`n    "}
  if($field -eq 'Discount'){$a+='[Range(typeof(decimal), "0", "1", ErrorMessage = "El descuento debe estar entre 0 y 1.")]'+"`n    "}
  elseif($field -in @('UnitPrice','Freight')){$a+='[Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "El importe debe ser positivo o cero.")]'+"`n    "}
  elseif($field -in @('Quantity','UnitsInStock','UnitsOnOrder','ReorderLevel')){$min=if($field -eq 'Quantity'){1}else{0};$a+='[Range('+$min+', 32767, ErrorMessage = "Cantidad fuera del rango permitido.")]'+"`n    "}
  return $a+$match.Value
 })
 $s=[regex]::Replace($s,'(    public (?:virtual )?(?:ICollection<[^>]+>|Category\??|Supplier\??|Customer\??|Employee\??|Order\??|Product\??|Shipper\??|Region\??|Territory\??) \w+ \{)','    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]'+"`n"+'$1')
 Set-Content $file ('using System.ComponentModel.DataAnnotations;'+"`n"+$s) -Encoding UTF8
}

