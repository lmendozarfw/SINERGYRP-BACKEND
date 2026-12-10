# Proveedores

Catálogo de cuentas por pagar de la organización del token. Tablas ya existentes: `proveedores`, `contactos_proveedor`, `domicilios_proveedor`, `cuentas_bancarias_proveedor`, `proveedores_unidades_negocio`. No hay migración nueva.

Todas las rutas exigen `Authorization: Bearer`. La organización sale de `organizacionId` y el usuario de `sub`. No se envían en el cuerpo.

Códigos HTTP: 200 correcto, 400 validación, 401 sin token, 404 no existe en la organización, 409 código duplicado. El `title` trae el motivo.

## Rutas

Base: `/api/cxp/proveedores`.

| Método | Ruta | Qué devuelve |
|---|---|---|
| `GET` | `/` | Lista activa: `id`, `codigo`, `rfc`, `razonSocial`, `nombreComercial`, `esPagoContrarrecibo`, `regimenFiscalId`, `diasCredito`, `monedaPredeterminadaId`, `activo` |
| `GET` | `/selector` | Combo: `id`, `codigo`, `razonSocial` |
| `GET` | `/{id}` | Ficha con contactos, domicilios, cuentas y unidades |
| `POST` | `/` | Alta. Puede incluir las cuatro relaciones. Devuelve la ficha |
| `PUT` | `/{id}` | Actualiza solo la ficha |
| `DELETE` | `/{id}` | Baja lógica |
| `PUT` | `/{id}/contrarrecibo` | `{ requiereContrarrecibo }` |
| `POST` | `/{id}/contactos` | Alta de contacto |
| `PUT` | `/{id}/contactos/{contactoId}` | Actualiza contacto |
| `DELETE` | `/{id}/contactos/{contactoId}` | Desactiva el contacto |
| `POST` | `/{id}/domicilios` | Alta de domicilio |
| `PUT` | `/{id}/domicilios/{domicilioId}` | Actualiza domicilio |
| `DELETE` | `/{id}/domicilios/{domicilioId}` | Desactiva el domicilio |
| `POST` | `/{id}/cuentas-bancarias` | Alta de cuenta |
| `PUT` | `/{id}/cuentas-bancarias/{cuentaId}` | Actualiza cuenta |
| `DELETE` | `/{id}/cuentas-bancarias/{cuentaId}` | Desactiva la cuenta |
| `POST` | `/{id}/unidades-negocio` | Liga una unidad |
| `PUT` | `/{id}/unidades-negocio/{vinculoId}` | Cambia principal y vigencia |
| `DELETE` | `/{id}/unidades-negocio/{vinculoId}` | Quita el vínculo |

La ficha `GET /{id}` incluye también los inactivos, para poder reactivarlos.

## Alta y actualización de la ficha

`POST` acepta el cuerpo anterior y estos campos. `PUT /{id}` usa el mismo bloque de ficha, sin listas ni cuenta inicial.

| Campo | Regla |
|---|---|
| `codigo` | Obligatorio, máximo 30. Único por organización, también si el proveedor ya fue dado de baja |
| `razonSocial` | Obligatoria, máximo 250 |
| `nombreComercial` | Opcional, máximo 250 |
| `tipoPersona` | `Fisica`, `Moral` o `Extranjero`. Vacío si no se envía |
| `rfc` | Obligatorio si el tipo es física o moral. Formato de 12 o 13 posiciones: 3 o 4 letras, 6 dígitos de fecha y homoclave |
| `identificadorFiscalExtranjero` | Obligatorio si el tipo es extranjero. Máximo 30 |
| `regimenFiscalId` | Régimen vigente |
| `cuentaContable` | Opcional, máximo 20 |
| `diasCredito` | Cero o mayor |
| `limiteCredito` | Vacío o cero o mayor |
| `monedaPredeterminadaId` | Moneda de la organización, o vacío |
| `formaPagoPredeterminadaId` | Catálogo SAT vigente, o vacío |
| `metodoPagoPredeterminadoId` | Catálogo SAT vigente, o vacío |
| `esPagoContrarrecibo` | Si es verdadero, el pago exige `contrarreciboLiberado: true` |
| `observaciones` | Opcional |
| `banco`, `monedaCuentaId`, `clabe`, `numeroCuenta`, `titularCuenta` | Cuenta inicial opcional del alta. Si hay banco, exige moneda y CLABE o número de cuenta |

## Relaciones

Solo un contacto, un domicilio y una unidad pueden ser principales. Al marcar otro, el anterior deja de serlo.

Contacto: `nombre` (150), `puesto` (100), `tipoContacto` (30), `telefono` (50), `email` (254), `esPrincipal`. En actualización también `activo`.

Domicilio: `tipoDomicilio` (30), `alias`, `calle` (200), `numeroExterior` (30), `numeroInterior`, `colonia` (150), `codigoPostal` (10), `localidad` (150), `municipioId`, `telefono` (50), `referencias`, `esPrincipal`. El municipio debe existir. En actualización también `activo`.

Cuenta: `banco` (150), `monedaId` de la organización, `nombreCuenta`, `titularCuenta`, `numeroCuenta` (50), `clabe` de 18 dígitos, `swift` (11), `observaciones` (500). Exige CLABE o número de cuenta. En actualización también `activo`.

Unidad: `unidadNegocioId` de la organización, `esPrincipal`, `fechaInicio`, `fechaFin`. La unidad no se repite en el mismo proveedor. La fecha de inicio no puede ser mayor que la de fin. La actualización no cambia la unidad: solo principal y vigencia.

## Baja

Proveedor, contacto, domicilio y cuenta quedan inactivos. El vínculo con la unidad de negocio se elimina. El código del proveedor dado de baja no se puede reutilizar.
