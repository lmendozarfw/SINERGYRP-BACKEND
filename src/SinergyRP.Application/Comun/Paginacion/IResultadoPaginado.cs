public interface IResultadoPaginado<T>
{
    public ICollection<T> Elementos { get; set; }
    public int PaginaActual { get; set;}
    public int NumeroRegistros { get; set; }
    public int TotalRegistros { get; set; }
    public int TotalPaginas { get; set; }
}