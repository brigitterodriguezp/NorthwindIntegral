# Northwind Integral

Aplicación académica ASP.NET Core MVC, EF Core 10 y PostgreSQL, construida sobre la base Northwind existente mediante Database First.

Repositorio: https://github.com/brigitterodriguezp/NorthwindIntegral

## Requisitos

- SDK .NET 10.0.401 (o parche posterior compatible con `global.json`).
- PostgreSQL 18 y herramientas `psql`, `createdb`; pgAdmin es opcional.
- PowerShell para los scripts de verificación.

## Restaurar y ejecutar

El respaldo `database/northwind.sql` corresponde a las **12 tablas reales de la base utilizada**, incluidas sus relaciones, datos y secuencias. No contiene usuarios ni contraseñas de PostgreSQL. Es un volcado de datos académicos Northwind; no se debe sustituir por datos personales de producción para publicarlo.

```powershell
git clone https://github.com/brigitterodriguezp/NorthwindIntegral.git
cd NorthwindIntegral
createdb -h localhost -U postgres northwind_integral
psql -h localhost -U postgres -d northwind_integral -v ON_ERROR_STOP=1 -f database/northwind.sql
```

Si PostgreSQL no está en PATH, utiliza la ruta completa de su carpeta `bin`. Ejecuta la restauración sobre una base nueva y vacía. PostgreSQL solicitará la contraseña de tu usuario.

Crea `NorthwindLab/appsettings.Local.json` (excluido de Git):

```json
{
  "ConnectionStrings": {
    "NorthwindConnection": "Host=localhost;Port=5432;Database=northwind_integral;Username=TU_USUARIO;Password=TU_CLAVE"
  }
}
```

También puedes definir `ConnectionStrings__NorthwindConnection` como variable de entorno; tiene prioridad sobre el archivo local. La aplicación usa punto decimal en los campos numéricos HTML y etiquetas en español.

```powershell
dotnet restore NorthwindLab
dotnet build NorthwindLab --no-restore
dotnet run --project NorthwindLab --no-launch-profile --urls http://localhost:5080
```

Abre http://localhost:5080. El panel ofrece acceso a los doce módulos. Cada módulo incluye Index, Details, Create, Edit y Delete. Los listados muestran cinco filas como máximo, total de registros, página actual, botones Anterior/Siguiente y números cercanos.

## Cobertura

| Tabla | Módulo | Clave | Registros del respaldo |
|---|---|---|---:|
| categories | Categories | category_id, identity | 8 |
| customers | Customers | customer_id | 91 |
| employees | Employees | employee_id, identity | 9 |
| employee_territories | EmployeeTerritories | employee_id + territory_id | 49 |
| orders | Orders | order_id, identity | 830 |
| order_details | OrderDetails | order_id + product_id | 2155 |
| products | Products | product_id, identity | 77 |
| region | Regions | region_id, identity | 4 |
| shippers | Shippers | shipper_id, identity | 6 |
| suppliers | Suppliers | supplier_id, identity | 29 |
| territories | Territories | territory_id | 53 |
| us_states | UsStates | state_id, identity | 51 |

Los totales de inicio se consultan de nuevo mediante `CountAsync()` y `ViewBag`. No son constantes ni se calculan a partir de las cinco filas visibles.

## Database First y generación

Se conservaron los modelos y `NorthwindContext` obtenidos previamente mediante ingeniería inversa. Se contrastaron contra `information_schema` de PostgreSQL. No se utiliza `EnsureCreated`, migraciones Code First ni una base simulada.

Comandos de referencia para repetir la ingeniería inversa **en una copia de trabajo**:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.4
dotnet tool install --global dotnet-aspnet-codegenerator --version 10.0.2
cd NorthwindLab
dotnet ef dbcontext scaffold 'Name=ConnectionStrings:NorthwindConnection' Npgsql.EntityFrameworkCore.PostgreSQL --output-dir Models --context-dir Data --context NorthwindContext --no-onconfiguring
dotnet aspnet-codegenerator controller -name CategoriesController -m Category -dc NorthwindContext -dbProvider postgres --relativeFolderPath Controllers --useDefaultLayout --referenceScriptLibraries
```

El generador MVC se ejecutó para los módulos simples; su resultado necesitó adaptaciones. `docs/generation/` conserva scripts de elaboración, **no son pasos de instalación ni deben volver a ejecutarse sobre el resultado final**, porque reemplazan archivos y no incluyen todos los ajustes posteriores.

Se hicieron estos ajustes:

- Exponer `EmployeeTerritory` como entidad tipada de la relación muchos a muchos, conservando su PK compuesta.
- Usar ambas claves en enlaces, búsquedas y orden de tablas intermedias.
- Editar una asignación empleado-territorio mediante eliminación e inserción atómicas dentro del mismo `SaveChangesAsync`.
- Mantener las PK de las demás entidades en edición; en detalles de pedido se modifican precio, cantidad y descuento.
- Excluir navegaciones de la validación MVC, aplicar Required, StringLength y Range a datos escalares, y usar listas legibles de FK.
- No solicitar los IDs identity al crear. PostgreSQL asigna los valores.
- Capturar conflictos de unicidad, FK y concurrencia; no desactivar restricciones ni eliminar registros dependientes automáticamente.
- Aplicar `OrderBy` y, para claves compuestas, `ThenBy`, antes de `Skip` y `Take`; materializar al final con `ToListAsync`.

La consulta LINQ anterior del archivo de productos se conserva en `docs/ProductsController.original.cs.txt` como referencia del trabajo previo.

## Pruebas

Las pruebas modifican registros de ejemplo. **Ejecutarlas únicamente contra una copia de prueba**:

```powershell
createdb -h localhost -U postgres northwind_lab_verification
psql -h localhost -U postgres -d northwind_lab_verification -v ON_ERROR_STOP=1 -f database/northwind.sql
$env:ConnectionStrings__NorthwindConnection = 'Host=localhost;Database=northwind_lab_verification;Username=TU_USUARIO;Password=TU_CLAVE'
dotnet run --project NorthwindLab --no-launch-profile --urls http://localhost:5080
# En otra terminal, desde la raíz:
powershell -ExecutionPolicy Bypass -File scripts/test-http.ps1
```

El script envía formularios reales con cookies y antiforgery, comprueba persistencia leyendo Details, prueba los doce módulos y elimina sus registros de prueba cuando termina correctamente. Si se interrumpe, restaura una copia vacía antes de repetirlo. `docs/test-results.json` registra las 133 comprobaciones iniciales aprobadas. `docs/evidence/` contiene capturas de ejecución. Los casos complementarios y las limitaciones se describen en `docs/PRUEBAS.md`.

## Informe

`docs/Informe_Northwind.html` es el informe editable e imprimible. Completa los datos personales y revisa especialmente la reflexión personal antes de entregar. Su versión PDF se encuentra en `docs/Informe_Northwind.pdf`. La estructura sigue la guía institucional adjunta; no se recibió una plantilla de informe distinta.

## Alcance y limitaciones

Aplicación de laboratorio local sin autenticación ni autorización por roles. No debe exponerse directamente a Internet como un sistema administrativo de producción. Las listas de FK cargan los valores disponibles; una versión con grandes catálogos debería utilizar búsqueda remota. El desplazamiento con `Skip` puede resultar más costoso en páginas muy avanzadas y no garantiza una instantánea consistente si otros usuarios cambian los datos durante la navegación.

La compilación informa dos advertencias NU1901 de gravedad baja en dependencias transitivas de las herramientas de generación (`NuGet.Packaging` y `NuGet.Protocol` 6.12.1). No impiden compilar ni ejecutar las pruebas. No se ocultan en este proyecto.

## Referencias

- [Ingeniería inversa en EF Core](https://learn.microsoft.com/en-us/ef/core/managing-schemas/scaffolding/)
- [Paginación en EF Core](https://learn.microsoft.com/en-us/ef/core/querying/pagination)
- [Generador ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/tools/dotnet-aspnet-codegenerator?view=aspnetcore-10.0)

Para completar la portada puedes editar docs/Informe_Northwind.html en un editor de texto y abrirlo en el navegador. Al imprimir, usa A4, escala 100 %, sin m�rgenes adicionales ni encabezados del navegador y con gr�ficos de fondo. El archivo scripts/build-report.cjs reproduce el informe inicial usando Node.js, Playwright y Microsoft Edge; no lo ejecutes despu�s de editar manualmente el HTML sin trasladar tambi�n los cambios al script.
