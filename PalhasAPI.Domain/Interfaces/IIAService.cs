

namespace PalhasAPI.Domain.Interfaces
{
    public interface IIAService
    {
        Task<string> EnviarMensagemAsync(string mensagem, string contexto, CancellationToken cancellationToken);
    }
}
