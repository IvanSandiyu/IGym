using IGym.Application.Auth.DTOs;
using IGym.Application.Common.Models;
using MediatR;

namespace IGym.Application.Portal.LoginSocio;

public sealed record LoginSocioCommand(string Documento, string Password) : IRequest<Resultado<LoginResponse>>;
