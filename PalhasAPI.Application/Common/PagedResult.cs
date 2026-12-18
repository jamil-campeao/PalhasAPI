

namespace PalhasAPI.Application.Common
{
    public class PagedResult<T>
    {
        public List<T> Itens { get; set; } = [];
        public int TotalItens { get; set; }
        public int Pagina { get; set; }
        public int TamanhoPagina { get; set; }
        public int TotalPaginas => (int)Math.Ceiling((double)TotalItens / TamanhoPagina);
        public bool TemProxima => Pagina < TotalPaginas;
        public bool TemAnterior => Pagina > 1;
    }
}
