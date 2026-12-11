# Cuentas bancarias de la organización

Cuentas propias desde las que Tesorería confirma y dispersa pagos. No son las cuentas del proveedor ni del cliente. El layout usa la CLABE del proveedor; esta cuenta es el origen y la cuenta contable de bancos del abono.

Tabla nueva: `cuentas_bancarias_organizacion`. Aplicar con `dotnet ef database update --project src/SinergyRP.Infrastructure --startup-project src/SinergyRP.Infrastructure`.

Todas las rutas exigen token. La organización sale de `organizacionId`.

Base: `/api/tesoreria/cuentas-bancarias`.

| Método | Ruta | Respuesta |
|---|---|---|
| `GET` | `/` | Cuentas no eliminadas. La principal va primero |
| `GET` | `/selector` | Activas: `id`, `codigo`, `banco`, `clabe`, `monedaId`, `esPrincipal` |
| `GET` | `/{id}` | Ficha |
| `POST` | `/` | Alta |
| `PUT` | `/{id}` | Actualización |
| `DELETE` | `/{id}` | Baja lógica y deja de ser principal |

## Cuerpo de alta y actualización

| Campo | Regla |
|---|---|
| `codigo` | Obligatorio, máximo 20, se guarda en mayúsculas. Único en la organización |
| `banco` | Obligatorio, máximo 150 |
| `titularCuenta` | Obligatorio, máximo 150. Es el titular que Tesorería confirma antes de dispersar |
| `nombreCuenta` | Opcional, máximo 150 |
| `numeroCuenta` | Opcional, máximo 50 |
| `clabe` | 18 dígitos, o vacía. Única entre cuentas no eliminadas. Exige CLABE o número de cuenta |
| `swift` | Opcional, máximo 11 |
| `monedaId` | Moneda de la organización |
| `unidadNegocioId` | Vacío si la cuenta es de toda la organización. Si se envía, debe existir en la organización |
| `cuentaContable` | Obligatoria, máximo 20. Es la cuenta de bancos del abono contable |
| `esPrincipal` | Solo una cuenta activa de la organización queda principal. Sirve como origen por defecto |
| `observaciones` | Opcional, máximo 500 |

La CLABE se valida con `GuardiaDominio.Clabe`, la misma regla de las cuentas de proveedor.

## Layout Bajionet

El Excel del banco (hoja `Captura`, versión 1, 2025) trae macros con contraseña. El ERP no las abre. Llena los mismos datos para pegarlos en ese archivo y usar el botón **Generar Archivo**.

`GET /api/cxp/programaciones/{id}/layout-bancario`

Rol `TESORERIA`. Programación `Autorizada`. `formato` es `bajionet-captura-v1`.

| Query | Uso |
|---|---|
| `cuentaOrigenId` | Cuenta de cargo. Si se omite, usa la principal |
| `numeroArchivo` | Consecutivo del día. Default 1. Va a la celda F4 |
| `descripcion` | Texto del pago, máximo 250. Default `PAGO FACT` |
| `descarga=csv` | Archivo para copiar al Excel |

Encabezado: empresa, tipo y número de cuenta origen, fecha de la programación, `Pesos` o `Dólar`, total y número de operaciones.

Cada línea, desde el número 2 como en la hoja: alias (código del proveedor, 15), tipo de cuenta (`40` CLABE o `1` cuenta BanBajío), número, banco del catálogo, importe, medio (`BCO` si es BanBajío, `SPI` en pesos, `SPD` en dólares), nombre (40), RFC y descripción. `advertencia` marca lo que el Excel no va a aceptar.

El alta de proveedores de las columnas W a AJ y el medio `TEF` siguen capturándose en el archivo oficial.
