

namespace PalhasAPI.Domain.Entities
{
    public class Usuario
    {
        public Guid Id { get; private set; }
        public string Nome { get; private set; }
        public string Email { get; private set; }
        public string SenhaHash { get; private set; }
        public string Role { get; private set; }
        public DateTime CriadoEm { get; private set; }


        public Usuario(string nome, string email, string senhaHash, string role = "operador")
        {
            Id = Guid.NewGuid();
            Nome = nome;
            Email = email;
            SenhaHash = senhaHash;
            Role = role;
            CriadoEm = DateTime.UtcNow;
        }
    }

}