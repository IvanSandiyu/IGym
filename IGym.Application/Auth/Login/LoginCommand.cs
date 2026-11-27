using IGym.Application.Auth.DTOs;
using IGym.Application.Common.Models;
using MediatR;

namespace IGym.Application.Auth.Login;

public sealed record LoginCommand(string NombreUsuario, string Password) : IRequest<Resultado<LoginResponse>>;
