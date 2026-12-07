
namespace PalhasAPI.Application.IA.DTOs
{
    public class RespostaIADto
    {
        public string Pergunta { get; set; } = string.Empty;
        public string Resposta { get; set; } = string.Empty;
        public DateTime RespondidoEm { get; set; }
    }
}
