# Resultados de verificación

Fecha de verificación: 28 de noviembre de 2026. Entorno: Windows, SDK .NET 10.0.401, EF Core 10.0.4, proveedor Npgsql 10.0.3, PostgreSQL 18 y Edge sin ventana para capturas.

Se restauró `database/northwind.sql` en `northwind_lab_verification`. Las pruebas HTTP utilizaron esa copia, no la base original del usuario. Las secuencias de la copia avanzaron como consecuencia normal de las inserciones y no se reiniciaron al eliminar las filas de prueba.

## Resultados

| Comprobación | Resultado |
|---|---|
| Compilación | Correcta, cero errores; dos advertencias NU1901 documentadas en README |
| Restauración del respaldo | Correcta con `ON_ERROR_STOP=1` |
| Index y formulario Create | HTTP 200 en los doce módulos |
| Paginación | Máximo cinco filas en los doce listados |
| Página negativa y extremadamente grande | Se ajustan a primera y última página sin error |
| Create y Details | Persistencia verificada en los doce módulos |
| Edit | Valores modificados comprobados mediante Details; claves compuestas conservadas o reasignadas según la entidad |
| Delete | Registros de prueba eliminados en los doce módulos |
| Integridad referencial | Eliminación de producto con detalles de pedidos rechazada con mensaje legible |
| Unicidad | Creación repetida de detalle de pedido rechazada sin error HTTP 500 |
| Validación | Nombre de producto vacío, nombre de categoría demasiado largo y descuento fuera de rango rechazados |
| Antiforgery | Todos los formularios Create emiten token; los POST de pruebas usan cookie y token |
| Navegación | Doce accesos comprobados en el panel |
| Totales | Los doce valores visibles coinciden con los conteos SQL de `database-counts.json` |
| Tabla vacía | UsStates vacío muestra página 1 de 1, 0 registros y mensaje; datos restaurados después |
| Una sola página | Regions contiene cuatro filas y ambas direcciones están deshabilitadas |
| Vista móvil | Panel a 390 px sin desbordamiento horizontal |

El script `scripts/test-http.ps1` produjo **133 comprobaciones aprobadas** en su última ejecución. El caso adicional de tabla vacía se ejecutó por separado en la copia: se exportó únicamente `us_states`, se eliminaron sus filas, se solicitó `/UsStates?page=999` y se restauraron los datos en un bloque `finally`. Resultado guardado en `empty-table-test.txt`.

## Evidencias

Las imágenes de `evidence/` son capturas reales de la aplicación. Se verificaron el panel, paginación, tabla intermedia, validación, bloqueo de eliminación y creación/edición/eliminación de un transportista de prueba. Las etiquetas se muestran en español y los fondos del contenido son claros.

## Límites de las pruebas

No se realizó una prueba de carga con 10.000 filas ni una prueba de usuarios concurrentes; el análisis de rendimiento del informe es teórico. No se certifican todos los formatos posibles de cada campo ni todas las combinaciones de errores de PostgreSQL. No hay autenticación porque el alcance implementado es un laboratorio local. Las restricciones de integridad permanecen en PostgreSQL.

La publicación del repositorio debe verificarse por separado mediante su URL pública. Los commits del repositorio nuevo corresponden a las cinco instantáneas reales de desarrollo registradas en el repositorio de trabajo; no incluyen el historial previo de DisneyPlusLab.

Se a�adi� la prueba scripts/test-binary.ps1 para categor�as y empleados: creaci�n de contenido Base64, visualizaci�n correcta en Edit, conservaci�n despu�s de modificar otro campo y eliminaci�n del registro de prueba. Resultados en binary-test-results.txt.
