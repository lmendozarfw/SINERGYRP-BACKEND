namespace SinergyRP.Application.Comun.Paginacion;

public class ResultadoPaginado<T> : IResultadoPaginado<T>
{
    public ICollection<T> Elementos { get; set; }
    public int PaginaActual { get; set; }
    public int NumeroRegistros { get; set; }
    public int TotalRegistros { get; set; }
    public int TotalPaginas { get; set; }
    public bool TienePaginaAnterior => PaginaActual > 1;
    public bool TienePaginasSiguientes => PaginaActual < TotalPaginas;
    public ResultadoPaginado(ICollection<T> elementos, int paginaActual, int numeroRegistros, int totalRegistros, int totalPaginas)
    {
        Elementos = elementos;
        PaginaActual = paginaActual >= 1 ? paginaActual : throw new ArgumentException($"La página actual no debe ser menor a uno.");
        NumeroRegistros = numeroRegistros >= 0 ? numeroRegistros : throw new ArgumentException($"El número de registros no debe ser menor a cero.");
        TotalRegistros = totalRegistros >= 0 ? totalRegistros : throw new ArgumentException($"El número total de registros no debe ser menor a cero.");
        TotalPaginas = totalPaginas >= 0 ? totalPaginas : throw new ArgumentException($"El número de páginas no debe ser menor a cero.");
    }
}
