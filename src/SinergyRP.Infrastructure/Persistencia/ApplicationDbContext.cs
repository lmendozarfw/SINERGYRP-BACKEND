using Microsoft.EntityFrameworkCore;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Domain.Entidades.Seguridad;

namespace SinergyRP.Infrastructure.Persistencia;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}

    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<ProveedorUnidadNegocio> ProveedoresUnidadesNegocio => Set<ProveedorUnidadNegocio>();
    public DbSet<DomicilioProveedor> DomiciliosProveedor => Set<DomicilioProveedor>();
    public DbSet<ContactoProveedor> ContactosProveedor => Set<ContactoProveedor>();
    public DbSet<CuentaBancariaProveedor> CuentasBancariasProveedor => Set<CuentaBancariaProveedor>();
    public DbSet<PagoRecurrente> PagosRecurrentes => Set<PagoRecurrente>();
    public DbSet<OrdenCompra> OrdenesCompra => Set<OrdenCompra>();
    public DbSet<OrdenCompraPartida> OrdenesCompraPartidas => Set<OrdenCompraPartida>();
    public DbSet<RecepcionCompra> RecepcionesCompra => Set<RecepcionCompra>();
    public DbSet<RecepcionCompraPartida> RecepcionesCompraPartidas => Set<RecepcionCompraPartida>();
    public DbSet<FacturaProveedor> FacturasProveedor => Set<FacturaProveedor>();
    public DbSet<ProgramacionPago> ProgramacionesPago => Set<ProgramacionPago>();
    public DbSet<ProgramacionPagoDetalle> ProgramacionesPagoDetalle => Set<ProgramacionPagoDetalle>();
    public DbSet<PagoProveedor> PagosProveedor => Set<PagoProveedor>();
    public DbSet<AplicacionPagoProveedor> AplicacionesPagoProveedor => Set<AplicacionPagoProveedor>();

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<ClienteUnidadNegocio> ClientesUnidadesNegocio => Set<ClienteUnidadNegocio>();
    public DbSet<DomicilioCliente> DomiciliosCliente => Set<DomicilioCliente>();
    public DbSet<ContactoCliente> ContactosCliente => Set<ContactoCliente>();
    public DbSet<CuentaBancariaCliente> CuentasBancariasCliente => Set<CuentaBancariaCliente>();
    public DbSet<DocumentoCobro> DocumentosCobro => Set<DocumentoCobro>();
    public DbSet<ProgramacionCobro> ProgramacionesCobro => Set<ProgramacionCobro>();
    public DbSet<ProgramacionCobroDetalle> ProgramacionesCobroDetalle => Set<ProgramacionCobroDetalle>();
    public DbSet<CobroCliente> CobrosCliente => Set<CobroCliente>();
    public DbSet<AplicacionCobroCliente> AplicacionesCobroCliente => Set<AplicacionCobroCliente>();
    public DbSet<ConfiguracionCxc> ConfiguracionesCxc => Set<ConfiguracionCxc>();
    public DbSet<ConceptoMovimientoCxc> ConceptosMovimientoCxc => Set<ConceptoMovimientoCxc>();
    public DbSet<ClasificacionCliente> ClasificacionesCliente => Set<ClasificacionCliente>();
    public DbSet<DocumentoCxcPartidaProductoPunto> DocumentosCxcPartidaProductoPuntos => Set<DocumentoCxcPartidaProductoPunto>();

    public DbSet<Moneda> Monedas => Set<Moneda>();
    public DbSet<CuentaBancariaOrganizacion> CuentasBancariasOrganizacion => Set<CuentaBancariaOrganizacion>();
    public DbSet<TipoCambio> TiposCambio => Set<TipoCambio>();
    public DbSet<Pais> Paises => Set<Pais>();
    public DbSet<Estado> Estados => Set<Estado>();
    public DbSet<Municipio> Municipios => Set<Municipio>();
    public DbSet<EmisorFiscal> EmisoresFiscales => Set<EmisorFiscal>();
    public DbSet<FormaPagoSat> FormasPagoSat => Set<FormaPagoSat>();
    public DbSet<MetodoPagoSat> MetodosPagoSat => Set<MetodoPagoSat>();
    public DbSet<ImpuestoSat> ImpuestosSat => Set<ImpuestoSat>();
    public DbSet<TipoFactorSat> TiposFactorSat => Set<TipoFactorSat>();
    public DbSet<TasaCuotaSat> TasasCuotasSat => Set<TasaCuotaSat>();
    public DbSet<UsoCfdiSat> UsosCfdiSat => Set<UsoCfdiSat>();
    public DbSet<UnidadMedidaSat> UnidadesMedidaSat => Set<UnidadMedidaSat>();
    public DbSet<ProductoServicioSat> ProductosServiciosSat => Set<ProductoServicioSat>();
    public DbSet<TipoRelacionCfdiSat> TiposRelacionCfdiSat => Set<TipoRelacionCfdiSat>();
    public DbSet<RegimenFiscal> RegimenesFiscales => Set<RegimenFiscal>();
    public DbSet<SerieFolio> SeriesFolios => Set<SerieFolio>();
    public DbSet<Organizacion> Organizaciones => Set<Organizacion>();
    public DbSet<UnidadNegocio> UnidadesNegocio => Set<UnidadNegocio>();
    public DbSet<Permiso> Permisos => Set<Permiso>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<RolPermiso> PermisosRol => Set<RolPermiso>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<UsuarioOrganizacion> OrganizacionesUsuario => Set<UsuarioOrganizacion>();
    public DbSet<UsuarioOrganizacionPermiso> PermisosUsuarioOrganizacion => Set<UsuarioOrganizacionPermiso>();
    public DbSet<UsuarioOrganizacionRol> RolesUsuarioOrganizacion => Set<UsuarioOrganizacionRol>();
    public DbSet<TokenRenovacion> TokensRenovacion => Set<TokenRenovacion>(); // Eliminar
    public DbSet<Sesion> Sesiones => Set<Sesion>();
    public DbSet<RestriccionAcceso> RestriccionesAcceso => Set<RestriccionAcceso>();
    public DbSet<RestriccionAccesoExcepcion> ExcepcionesRestriccionAcceso => Set<RestriccionAccesoExcepcion>();
    public DbSet<RestriccionAccesoUsuario> RestriccionesAccesoUsuarios => Set<RestriccionAccesoUsuario>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
