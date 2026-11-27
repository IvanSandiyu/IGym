using IGym.Application.Common.Models;
using IGym.Application.Reports.DTOs;
using MediatR;

namespace IGym.Application.Reports.ResumenGeneral;

public sealed record ObtenerResumenGeneralQuery : IRequest<Resultado<ResumenGeneralDto>>;
