
using PalhasAPI.Domain.Entities;

namespace PalhasAPI.Domain.Interfaces
{
    public interface IJwtService
    {
        string GerarToken(Usuario usuario);
    }
}
