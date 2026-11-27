using IGym.Application.Common.Models;
using IGym.Application.Members.DTOs;
using MediatR;

namespace IGym.Application.Members.ObtenerSocioPorDocumento;

public sealed record ObtenerSocioPorDocumentoQuery(string Documento) : IRequest<Resultado<SocioDto>>;
