# Módulo administrativo: Cuentas por pagar y Cuentas por cobrar

Documento de la capa de aplicación y de la API. El modelo de tablas está en la migración `ModuloAdministrativoCxpCxc`.

Todas las rutas exigen JWT (`Authorization: Bearer`). La organización no se envía en el cuerpo: sale del claim `organizacionId`. El usuario sale de `sub`. Los roles salen de los claims `role`.

## Roles del flujo

Hay que dar de alta estos códigos en el catálogo de roles y asignarlos al usuario en la organización:

| Código | Quién | Qué puede hacer |
| --- | --- | --- |
| `TESORERIA` | Tesorería | Crear, enviar a revisión y ejecutar programaciones de pago y de cobranza. Registrar el pago o el cobro. |
| `DIRECCION` | Dirección administrativa / general | Autorizar o rechazar una programación que está en revisión. |

Catálogos, órdenes, recepciones, facturas y documentos de cobro solo exigen sesión válida de la organización. No piden esos roles.

## Códigos HTTP

| Situación | HTTP | `ErrorOperacion` |
| --- | --- | --- |
| Operación correcta | 200 | — |
| Dato de entrada inválido o regla de negocio | 400 | `Validacion` |
| Token sin usuario u organización | 401 | — |
| Falta el rol del paso | 403 | `NoAutorizado` |
| No existe en la organización | 404 | `NoEncontrado` |
| Folio o UUID repetido, o estado que no permite el paso | 409 | `Duplicado` o `EstadoInvalido` |

El título del problema (`title`) trae el motivo en español.

## Cuentas por pagar (`/api/cxp`)

### Flujo

1. Alta de proveedor.
2. Orden de compra abierta, con partidas.
3. Una o varias recepciones parciales. Cada línea no puede recibir más de lo pendiente. Cuando todas las partidas llegan al 100 %, la orden pasa a `Cerrada`.
4. Factura. El sistema compara proveedor, orden y recepción (validación 3-tripartita). El UUID es único por organización. Si pasa, la factura queda `Validada`. La fecha tentativa de pago, si no se envía, es la siguiente corrida del día 15 o del cierre del mes (día 30, o el último día si el mes es más corto).
5. Programación de pago (`TESORERIA`): se elige qué factura entra (`incluirEnPago`). Estado `Borrador`.
6. Envío a revisión (`TESORERIA`): `EnRevision`.
7. Autorización o rechazo (`DIRECCION`): `Autorizada` o `Rechazada`.
8. Pago (`TESORERIA`): solo con programación `Autorizada` cuando se indica `programacionPagoId`. La suma de aplicaciones debe ser igual al monto. Baja el saldo, pone `PagadaParcial` o `Pagada` y, si liquida, guarda `fechaRealPago`. La programación pasa a `Ejecutada`.

Si el proveedor tiene contrarrecibo activo, el pago exige `contrarreciboLiberado: true`.

### Validación 3-tripartita

Se rechaza la factura cuando:

- la orden está cancelada;
- el proveedor de la factura no es el de la orden;
- el tipo es material directo, material indirecto o importación y no hay recepción;
- la recepción no es de esa orden;
- el subtotal supera el importe recibido (cantidad recibida × precio de la partida) en más de 0.01.

Servicios generales y técnicos pueden facturarse sin recepción, siempre ligados a la orden.

### Estados

Orden: `Borrador=1`, `Abierta=2`, `Cerrada=3`, `Cancelada=4`. El alta deja la orden `Abierta`.

Factura: `Capturada=1`, `Validada=2`, `Rechazada=3`, `Programada=4`, `PagadaParcial=5`, `Pagada=6`, `Cancelada=7`. El alta que pasa la validación queda `Validada`.

Programación: `Borrador=1` → `EnRevision=2` → `Autorizada=3` o `Rechazada=4` → `Ejecutada=5` al pagar.

Tipo de compra: `MaterialDirecto=1`, `MaterialIndirecto=2`, `ServicioGeneral=3`, `ServicioTecnico=4`, `Importacion=5`.

### Endpoints

| Método y ruta | Cuerpo / query | Respuesta |
| --- | --- | --- |
| `/api/cxp/proveedores` | Ficha, contactos, domicilios, cuentas y unidades | [Proveedores.md](Proveedores.md) |
| `POST /api/cxp/pagos-recurrentes` | `concepto`, `montoEstimado`, `diaProgramado` (15 o 30), `proveedorId` | Pago recurrente |
| `GET /api/cxp/pagos-recurrentes` | — | Lista |
| `POST /api/cxp/ordenes-compra` | `proveedorId`, `folio`, `tipoCompra`, `fechaOrden`, `moneda`, `tipoCambio`, `observaciones`, `partidas[]` | Orden con partidas |
| `GET /api/cxp/ordenes-compra/{id}` | — | Orden con cantidad recibida |
| `POST /api/cxp/recepciones` | `ordenCompraId`, `folio`, `fechaRecepcion`, `programaEntrega`, `partidas[{ordenCompraPartidaId, cantidad}]` | Recepción y estado de la orden |
| `POST /api/cxp/facturas` | `proveedorId`, `ordenCompraId`, `recepcionCompraId`, `uuid`, `serie`, `folio`, importes, `moneda`, `tipoCambio`, rutas PDF/XML, `folioValeRecepcionParcial`, fechas | Factura validada |
| `GET /api/cxp/facturas` | `proveedorId`, `soloConSaldo` | Lista |
| `POST /api/cxp/programaciones` | `folio`, `fechaProgramacion`, `detalles[{facturaProveedorId, montoProgramado, incluirEnPago}]` | Programación |
| `POST /api/cxp/programaciones/{id}/enviar` | — | Estado `EnRevision` |
| `POST /api/cxp/programaciones/{id}/autorizar` | — | Estado `Autorizada` |
| `POST /api/cxp/programaciones/{id}/rechazar` | — | Estado `Rechazada` |
| `POST /api/cxp/pagos` | `proveedorId`, `programacionPagoId`, `folio`, `fechaPago`, `monto`, `referenciaBancaria`, `contrarreciboLiberado`, `aplicaciones[{facturaProveedorId, montoAplicado}]` | Pago |
| `/api/tesoreria/cuentas-bancarias` | Cuenta origen de la organización para confirmar la dispersión | [CuentasBancariasOrganizacion.md](CuentasBancariasOrganizacion.md) |
| `GET /api/cxp/reportes/antiguedad` | `corte` (fecha, opcional) | Líneas con `dias` y `rango` |
| `GET /api/cxp/reportes/estado-cuenta/{proveedorId}` | — | Facturas y `saldoTotal` |

Partida de orden: `numeroLinea`, `descripcion`, `cantidadOrdenada`, `precioUnitario`, `unidadMedida`, `claveProducto`.

Rangos de antigüedad: `0-30`, `31-60`, `61-90`, `91-120`, `Mas de 120`. Los días se cuentan desde el vencimiento o, si no hay, desde la fecha del documento, hasta `corte` (hoy en UTC si se omite).

## Cuentas por cobrar (`/api/cxc`)

### Flujo

1. Alta de cliente.
2. Documento: factura de venta, nota de cargo a cliente, nota de cargo a proveedor o nota de crédito. UUID único por organización. Queda `Vigente`.
3. Programación de cobranza (`TESORERIA`) → revisión → autorización o rechazo (`DIRECCION`).
4. Cobro (`TESORERIA`): aplica el monto a documentos del mismo cliente, guarda referencia bancaria y el UUID del complemento de pago, y marca la programación `Ejecutada` si se indicó.

### Estados

Documento: `Vigente=1`, `CobradaParcial=2`, `Cobrada=3`, `Cancelada=4`.

Tipo: `FacturaVenta=1`, `NotaCargoCliente=2`, `NotaCargoProveedor=3`, `NotaCredito=4`.

Programación: los mismos cinco estados que en pagos.

### Endpoints

| Método y ruta | Cuerpo / query | Respuesta |
| --- | --- | --- |
| `POST /api/clientes` | `codigo`, `rfc`, `razonSocial`, `nombreComercial`, `clasificacionClienteId` opcional | Cliente |
| `/api/cxc/clasificaciones-cliente` | `codigo` (30), `descripcion` (150), `activo` | [ClasificacionesCliente.md](ClasificacionesCliente.md) |
| `GET /api/cxc/clientes` | — | Lista |
| `POST /api/cxc/documentos` | `clienteId`, `tipoDocumento`, `uuid`, `serie`, `folio`, `fechaDocumento`, `fechaVencimiento`, importes, `moneda`, rutas | Documento |
| `GET /api/cxc/documentos` | `clienteId`, `soloConSaldo` | Lista |
| `POST /api/cxc/programaciones` | `folio`, `fechaProgramacion`, `detalles[{documentoCobroId, montoProgramado}]` | Programación |
| `POST /api/cxc/programaciones/{id}/enviar` | — | `EnRevision` |
| `POST /api/cxc/programaciones/{id}/autorizar` | — | `Autorizada` |
| `POST /api/cxc/programaciones/{id}/rechazar` | — | `Rechazada` |
| `POST /api/cxc/cobros` | `clienteId`, `programacionCobroId`, `folio`, `fechaCobro`, `monto`, `referenciaBancaria`, `complementoPagoUuid`, `aplicaciones[{documentoCobroId, montoAplicado}]` | Cobro |
| `GET /api/cxc/reportes/antiguedad` | `corte` | Mismos rangos que CXP |
| `GET /api/cxc/reportes/estado-cuenta/{clienteId}` | — | Documentos y `saldoTotal` |

## Aislamiento

El módulo sigue el mismo corte que el catálogo de monedas.

| Pieza | Responsabilidad |
| --- | --- |
| Entidad | Reglas de su propio estado (saldo, cierre de orden, contrarrecibo). |
| `IXxxRepositorio` | Persistencia de una sola entidad. Las partidas viven en el repositorio del agregado (orden, recepción, programación, pago o cobro) porque no existen solas. |
| Manejador | Un caso de uso. Si necesita otra entidad, recibe el repositorio de esa entidad; no consulta sus tablas. |
| Controlador | Solo arma el comando o la consulta y lo envía a `IMediador`. |
| `IMediador` | Localiza el manejador. Scrutor los registra todos; no hay un servicio CXP ni CXC. |

## Dónde está el código

| Capa | Ubicación |
| --- | --- |
| Reglas de estado, saldos y cantidades | `src/SinergyRP.Domain/Entidades/Administrativo` |
| Un caso de uso por carpeta | `src/SinergyRP.Application/Administrativo/Cxp/CasosUsos` y `.../Cxc/CasosUsos` |
| Contratos de repositorio | `src/SinergyRP.Application/Administrativo/Cxp/Repositorios` y `.../Cxc/Repositorios` |
| Consultas EF | `src/SinergyRP.Infrastructure/Persistencia/Repositorios/Administracion/Cxp` y `.../Cxc` |
| HTTP | `src/SinergyRP.Api/Controladores/Administracion/Cxp` y `.../Cxc` |

Los comentarios XML de los controladores se publican en OpenAPI (`/openapi/v1.json`) y en Scalar, en entorno de desarrollo.

## Fuera de este incremento

El layout de Bajionet se arma en `GET /api/cxp/programaciones/{id}/layout-bancario` (`?descarga=csv`). El Excel oficial conserva su macro; el detalle está en `CuentasBancariasOrganizacion.md`. Siguen fuera la póliza contable, el ajuste cambiario, el portal de proveedores y la carga del CFDI desde archivo. La API guarda la ruta del PDF y del XML y el UUID ya extraído.
