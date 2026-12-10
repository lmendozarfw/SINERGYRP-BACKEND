# Catálogos SAT

Las tablas ya existen (`CatalogosTesoreria`). La migración `LlenarCatalogosSat` las llena con el Excel CFDI 4.0 del SAT solo si la tabla está vacía. Después de eso la API lee la base. No descarga archivos en cada consulta.

Sirve para tablas y combos del front. Pide token.

`GET /api/catalogos-sat/{catalogo}/selector` devuelve los vigentes para un combo: `id`, `codigo`, `descripcion`.

`GET /api/catalogos-sat/{catalogo}?pagina=1&registros=100&busqueda=&soloActivos=true`

| catalogo | tabla | uso en pantalla |
|---|---|---|
| formas-pago | formas_pago_sat | combo |
| metodos-pago | metodos_pago_sat | combo |
| usos-cfdi | usos_cfdi_sat | combo |
| regimenes-fiscales | regimenes_fiscales_sat | combo |
| tipos-relacion | tipos_relacion_cfdi_sat | combo |
| unidades-medida | unidades_medida_sat | combo con búsqueda |
| productos-servicios | productos_servicios_sat | combo con búsqueda |

`soloActivos=true` deja solo vigentes (combo). Sin ese parámetro devuelve todo (tabla). `busqueda` filtra código, descripción o nombre. Máximo 500 por página. Avanza `pagina` hasta `totalPaginas`.

Cada elemento trae `codigo` y `descripcion`. `activo` siempre. Nombre, persona física/moral y vigencia solo si esa tabla los tiene.

Aplicar: `dotnet ef database update --project src/SinergyRP.Infrastructure --startup-project src/SinergyRP.Api`

Documentación viva del endpoint: `http://localhost:5062/scalar/v1`
