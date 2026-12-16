using MediatR;
using PalhasAPI.Application.Auth.DTOs;
using PalhasAPI.Domain.Interfaces;
using PalhasAPI.Infrastructure.Repositories;
using PalhasAPI.Domain.Exceptions;

namespace PalhasAPI.Application.Auth.Commands.Login
{
    public class LoginHandler : IRequestHandler<LoginCommand, LoginDto>
    {
        private readonly IUsuarioRepository _repository;
        private readonly IJwtService _jwtService;

        public LoginHandler(IUsuarioRepository repository, IJwtService jwtService)
        {
            _repository = repository;
            _jwtService = jwtService;
        }

        public async Task<LoginDto> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var usuario = await _repository.GetByEmailAsync(request.Email, cancellationToken) ?? throw new BusinessException("E-mail ou senha inválidos");

            var senhaValida = BCrypt.Net.BCrypt.Verify(request.Senha, usuario.SenhaHash);

            if (!senhaValida)
            {
                throw new BusinessException("E-mail ou senha inválidos");
            }

            var token = _jwtService.GerarToken(usuario);

            return new LoginDto
            {
                Token = token,
                Usuario = new UsuarioDto
                {
                    Id = usuario.Id,
                    Nome = usuario.Nome,
                    Email = usuario.Email,
                    Role = usuario.Role
                },
                ExpiramEm = DateTime.UtcNow.AddHours(8)
            };
        }
    }
}
