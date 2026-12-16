
using MediatR;
using PalhasAPI.Application.Auth.DTOs;
using PalhasAPI.Infrastructure.Repositories;
using PalhasAPI.Domain.Exceptions;
using PalhasAPI.Domain.Entities;

namespace PalhasAPI.Application.Auth.Commands.CriarUsuario
{
    public class CriarUsuarioHandler : IRequestHandler<CriarUsuarioCommand, UsuarioDto>
    {
        private readonly IUsuarioRepository _repository;

        public CriarUsuarioHandler(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public async Task<UsuarioDto> Handle(CriarUsuarioCommand request, CancellationToken cancellationToken)
        {
            var emailExiste = await _repository.ExisteEmailAsync(request.Email, cancellationToken);

            if (emailExiste)
            {
                throw new BusinessException("Já existe um usuário com este e-mail!");
            }

            var senhaHash = BCrypt.Net.BCrypt.HashPassword(request.Senha);

            var usuario = new Usuario(request.Nome, request.Email, senhaHash, request.Role);

            await _repository.AddAsync(usuario, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return new UsuarioDto
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Role = usuario.Role
            };
        }
    }
}
