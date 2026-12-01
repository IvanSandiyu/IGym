namespace IGym.Api.Realtime;

/// <summary>
/// Evento que se envía a los clientes conectados cada vez que se procesa un
/// intento de ingreso (autorizado o rechazado).
/// </summary>
public sealed record IngresoRegistradoEvento(
    int IngresoId,
    bool Autorizado,
    string DocumentoIngresado,
    int? SocioId,
    string? Socio,
    DateTime FechaHoraUtc,
    string Mensaje);
