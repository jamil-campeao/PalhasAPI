using PalhasAPI.Domain.Interfaces;

namespace PalhasAPI.Infrastructure.Services
{
    public class IAService : IIAService
    {
        public Task<string> EnviarMensagemAsync(string mensagem, string contexto, CancellationToken cancellationToken)
        {
            //TODO: Integrar aqui com algum LLM
            var resposta = $"[IA não configurada] Sua pergunta foi: '{mensagem}'";
            return Task.FromResult(resposta);
        }
    }
}
