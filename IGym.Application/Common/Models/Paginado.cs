namespace IGym.Application.Common.Models;

public sealed record Paginado<T>(
    IReadOnlyList<T> Items,
    int Total,
    int Pagina,
    int TamanoPagina)
{
    public int TotalPaginas => TamanoPagina <= 0
        ? 0
        : (int)Math.Ceiling(Total / (double)TamanoPagina);

    public bool HayPaginaSiguiente => Pagina < TotalPaginas;
}
