using IGym.Application.Checkins.DTOs;
using IGym.Application.Common.Models;
using MediatR;

namespace IGym.Application.Checkins.RegistrarIngreso;

public sealed record RegistrarIngresoCommand(string Documento) : IRequest<Resultado<RegistrarIngresoResultadoDto>>;
