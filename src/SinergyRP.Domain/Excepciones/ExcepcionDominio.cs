namespace SinergyRP.Domain.Excepciones;

public sealed class ExcepcionDominio : Exception
{
    public TipoErrorDominio Tipo { get; }
    public string? Campo { get; }

    public ExcepcionDominio(string mensaje, TipoErrorDominio tipo = TipoErrorDominio.Validacion, string? campo = null)
        : base(mensaje)
    {
        Tipo = tipo;
        Campo = campo;
    }
}
