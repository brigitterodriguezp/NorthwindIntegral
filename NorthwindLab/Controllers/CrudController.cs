using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindLab.Data;
using Npgsql;

namespace NorthwindLab.Controllers;

public abstract class CrudController : Controller
{
    protected async Task<bool> SaveAsync(NorthwindContext context)
    {
        try
        {
            await context.SaveChangesAsync();
            TempData["Success"] = "Operación realizada correctamente.";
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            ModelState.AddModelError("", "El registro ya no existe o cambió. Recarga la página.");
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException pg &&
            pg.SqlState is "23503" or "23505" or "23514" or "22001" or "23502")
        {
            
            ModelState.AddModelError("", pg.SqlState switch
            {
                "23503" => "La operación no es posible: existen registros relacionados o la referencia seleccionada ya no existe.",
                "23505" => "Ya existe un registro con esa clave.",
                _ => "Revisa los campos obligatorios, las longitudes y los rangos permitidos."
            });
        }
        return false;
    }
}

