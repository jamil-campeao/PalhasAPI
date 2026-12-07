

using PalhasAPI.Domain.Enum;

namespace PalhasAPI.Application.Financeiro.DTOs
{
    public class ContaFinanceiraDto
    {
        public Guid Id { get; set; }
        public string Descricao { get; set; }
        public decimal Valor { get; set; }
        public TipoConta Tipo { get; set; }
        public string TipoDescricao { get; set; }
        public DateTime Vencimento { get; set; }
        public DateTime? PagoEm { get; set; }
        public bool Pago { get; set; }
        public string? Categoria { get; set; }
        public DateTime CriadoEm { get; set; }
        public bool Vencida { get; set; }
    }
}
