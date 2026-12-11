# Utilidades compartidas

Este documento reúne los métodos de extensión, atributos, patrones de diseño, controladores, middlewares y servicios disponibles para uso general dentro del proyecto.

Su objetivo es evitar la duplicación de funcionalidades, facilitar la reutilización de código, homologar las soluciones y mantener un punto de referencia para todo el equipo.

## Métodos de extensión

| Método | Descripción |
|---|---|
| `Paginar` | Aplica una estructura de paginación a las consultas de base de datos. Se utiliza principalmente desde los repositorios. |
| `Mapear` | Permite transformar los elementos de un resultado paginado a otro tipo de datos, por ejemplo, de entidades a DTOs. |

## Decoradores y atributos

| Atributo | Descripción |
|---|---|
| `RequierePermisos` | Permite establecer los permisos necesarios para ejecutar un caso de uso. Durante las primeras etapas de desarrollo se recomienda mantener esta protección desactivada para facilitar las pruebas. Una vez implementada la gestión de permisos, puede habilitarse progresivamente en los casos de uso correspondientes. |

## Patrones de diseño

### Mediador

Permite desacoplar a los componentes que solicitan la ejecución de casos de uso de sus implementaciones.

Se utiliza mediante inyección de dependencias. Para ejecutar una operación, se invoca el método `Enviar` pasando como argumento un comando o consulta. El mediador identifica y ejecuta automáticamente el manejador correspondiente.

Es útil en controladores, workers y cualquier otro componente que necesite ejecutar casos de uso.

## Controladores base

| Controlador | Descripción |
|---|---|
| `ControladorApi` | Proporciona funcionalidades comunes para los controladores, como el acceso al contexto de la petición (ID de usuario, organización y sesión), así como métodos para generar respuestas estructuradas hacia el cliente. |
| `ControladorAutenticado` | Controlador base para endpoints que requieren autenticación. Los controladores que lo heredan quedan protegidos mediante los mecanismos de autorización configurados. |

## Middlewares

| Middleware | Descripción |
|---|---|
| `GlobalExceptionMiddleware` | Centraliza el manejo de excepciones no controladas durante el procesamiento de las peticiones HTTP. Cuando ocurre una excepción, genera una respuesta HTTP con una estructura estandarizada que incluye los detalles del error. Esto evita tener que agregar bloques `try/catch` innecesarios en los controladores y casos de uso. |

## Contratos de aplicación

| Pieza | Uso |
|---|---|
| `ContextoOperacion` | Usuario, organización, sesión y roles tomados del token. Los casos de uso no leen `HttpContext`. |
| `Resultado<T>` / `ErrorOperacion` | Éxito o fallo de negocio (`NoEncontrado`, `Duplicado`, `Validacion`, `EstadoInvalido`, `NoAutorizado`). El controlador lo traduce con `Responder`. |
| `IUnitOfWork.SaveChangesAsync` | Persiste el caso de uso. No abre transacción propia. |
| `GuardiaDominio` | Valores requeridos, ids, textos y fechas. `Clabe` exige 18 dígitos. `LongitudMaxima` limita el texto. Lanza `ExcepcionDominio`. |
| `TextoLayoutBancario.Sanear` | Quita acentos, ñ y los signos `$ / - . ,` y recorta el texto. Lo usa el layout de Bajionet. |
| `ExcepcionDominio` | La captura `GlobalExceptionMiddleware`: validación responde 400 y regla de negocio 409. |

## Servicios

| Servicio | Descripción |
|---|---|
| `AutorizacionServicio` | Proporciona funcionalidades para comprobar los permisos del usuario antes de permitir determinadas operaciones. |
| `GeneradorJWT` | Genera tokens JWT a partir de la información proporcionada en su payload. |
| `GeneradorTokensRenovacion` | Genera tokens de renovación y proporciona funcionalidades para obtener su hash, utilizado para almacenarlos de forma segura. |
| `HasheadorDeContrasenas` | Permite generar y verificar hashes de contraseñas. Se utiliza principalmente durante el registro de usuarios y el inicio de sesión. |
| `UsuarioActual` | Proporciona acceso a la información del usuario autenticado y su organización actual, sin necesidad de acceder directamente al `HttpContext`. |

---

## Criterio de mantenimiento

Este documento es de uso compartido y debe mantenerse actualizado por todo el equipo.

Antes de desarrollar una funcionalidad que pueda ser reutilizable, consulta este catálogo para verificar si ya existe una solución. Si desarrollas un nuevo método, servicio, patrón o componente que pueda beneficiar a otros módulos, agrégalo aquí con una breve descripción de su propósito y uso.