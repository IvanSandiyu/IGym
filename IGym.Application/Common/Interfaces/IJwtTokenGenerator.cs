using IGym.Domain.Entities;

namespace IGym.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    (string Token, DateTime ExpiraUtc) Generar(Usuario usuario);
}
