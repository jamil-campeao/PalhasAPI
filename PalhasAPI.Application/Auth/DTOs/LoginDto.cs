
namespace PalhasAPI.Application.Auth.DTOs
{
    public class LoginDto
    {
        public string Token { get; set; } = string.Empty;
        public UsuarioDto Usuario { get; set; } = new();
        public DateTime ExpiramEm { get; set; }
    }
}
