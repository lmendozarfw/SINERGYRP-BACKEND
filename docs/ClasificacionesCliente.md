# Clasificación de clientes

Catálogo por organización. Sirve para agrupar clientes en reportes de cobranza (región, ejecutivo, tipo de portal). El cliente guarda una clasificación opcional.

La organización sale del claim `organizacionId`. Solo exige sesión válida.

| Método y ruta | Cuerpo | Respuesta |
| --- | --- | --- |
| `GET /api/cxc/clasificaciones-cliente` | — | Activas e inactivas que no estén eliminadas |
| `GET /api/cxc/clasificaciones-cliente/selector` | — | Solo activas: `id`, `codigo`, `descripcion` |
| `GET /api/cxc/clasificaciones-cliente/{id}` | — | Una clasificación |
| `POST /api/cxc/clasificaciones-cliente` | `codigo`, `descripcion` | Queda activa |
| `PUT /api/cxc/clasificaciones-cliente/{id}` | `codigo`, `descripcion`, `activo` | Actualizada |
| `DELETE /api/cxc/clasificaciones-cliente/{id}` | — | Baja lógica. Devuelve el id |

## Reglas

- `codigo` se guarda en mayúsculas, máximo 30. Es único por organización, también si la clasificación ya se eliminó. No se reutiliza.
- `descripcion` es obligatoria, máximo 150.
- Código repetido responde 409. Una eliminada responde 404 en consulta, actualización y baja.
- `activo: false` la oculta del selector y la deja en el listado.
- No se elimina si algún cliente activo la tiene. Responde 409.

## En el cliente

`clasificacionClienteId` es opcional en `POST /api/clientes` y en `PUT /api/clientes/{id}/informacion-general`.

- Se acepta solo una clasificación activa de la misma organización.
- Si se omite o se envía `null` en la información general, el cliente queda sin clasificación.
- Si ya tenía una inactiva, puede conservarla. No puede cambiar a otra inactiva.
- El detalle trae `clasificacion` con `id`, `codigo`, `descripcion` y `activo`. El listado trae `clasificacionClienteId`, `clasificacionCodigo` y `clasificacionDescripcion`.
