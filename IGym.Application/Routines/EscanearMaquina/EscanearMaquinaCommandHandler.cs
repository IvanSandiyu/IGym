using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Models;
using MediatR;

namespace IGym.Application.Routines.EscanearMaquina;

public sealed class EscanearMaquinaCommandHandler
    : IRequestHandler<EscanearMaquinaCommand, Resultado<EscanearMaquinaDto>>
{
    private static readonly Dictionary<string, string> NombresEquipo = new(StringComparer.OrdinalIgnoreCase)
    {
        ["band"] = "Banda elástica",
        ["barbell"] = "Barra",
        ["bodyweight"] = "Peso corporal",
        ["cable"] = "Polea / cable",
        ["dumbbell"] = "Mancuernas",
        ["ez-bar"] = "Barra Z",
        ["kettlebell"] = "Kettlebell",
        ["lever"] = "Máquina de palanca",
        ["machine"] = "Máquina de gimnasio",
        ["other"] = "Otro",
        ["sled"] = "Trineo",
        ["smith"] = "Máquina Smith",
    };

    private readonly IVisionService _vision;

    public EscanearMaquinaCommandHandler(IVisionService vision)
    {
        _vision = vision;
    }

    public async Task<Resultado<EscanearMaquinaDto>> Handle(
        EscanearMaquinaCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.ImagenBase64))
        {
            return Resultado<EscanearMaquinaDto>.Falla("La imagen es obligatoria.", 400);
        }

        byte[] bytes;

        try
        {
            var base64 = request.ImagenBase64;

            // Permite data URLs (data:image/jpeg;base64,...).
            var coma = base64.IndexOf(',');
            if (coma >= 0)
            {
                base64 = base64[(coma + 1)..];
            }

            bytes = Convert.FromBase64String(base64);
        }
        catch (FormatException)
        {
            return Resultado<EscanearMaquinaDto>.Falla("La imagen no es válida.", 400);
        }

        if (bytes.Length == 0 || bytes.Length > 5 * 1024 * 1024)
        {
            return Resultado<EscanearMaquinaDto>.Falla("La imagen debe pesar entre 1 byte y 5 MB.", 400);
        }

        var equipoCrudo = await _vision.IdentificarEquipoAsync(bytes, "image/jpeg", cancellationToken);

        var equipo = NormalizarEquipo(equipoCrudo);

        if (equipo is null || !NombresEquipo.TryGetValue(equipo, out var nombre))
        {
            return Resultado<EscanearMaquinaDto>.Falla(
                "No se pudo identificar la máquina. Probá con otra foto o más luz.",
                422);
        }

        return Resultado<EscanearMaquinaDto>.Ok(
            new EscanearMaquinaDto(equipo, nombre, null));
    }

    private static readonly Dictionary<string, string> Sinonimos = new(StringComparer.OrdinalIgnoreCase)
    {
        ["mancuerna"] = "dumbbell",
        ["mancuernas"] = "dumbbell",
        ["dumbbells"] = "dumbbell",
        ["barra"] = "barbell",
        ["barras"] = "barbell",
        ["polea"] = "cable",
        ["cables"] = "cable",
        ["kettlebells"] = "kettlebell",
        ["banda"] = "band",
        ["bandas"] = "band",
        ["elastico"] = "band",
        ["elástico"] = "band",
        ["maquina"] = "machine",
        ["máquina"] = "machine",
        ["maquinas"] = "machine",
        ["máquinas"] = "machine",
        ["smith"] = "smith",
        ["trineo"] = "sled",
        ["palanca"] = "lever",
        ["corporal"] = "bodyweight",
        ["peso corporal"] = "bodyweight",
        ["sin equipo"] = "bodyweight",
        ["barra z"] = "ez-bar",
        ["ez bar"] = "ez-bar",
        ["ezbar"] = "ez-bar",
        ["z"] = "ez-bar",
    };

    private static string? NormalizarEquipo(string? crudo)
    {
        if (string.IsNullOrWhiteSpace(crudo))
        {
            return null;
        }

        // Limpia puntuación y espacios; toma la primera palabra.
        var limpio = crudo.Trim().ToLowerInvariant();
        limpio = limpio.Trim('.', ',', ';', ':', '!', '?', '"', '\'', '(', ')', '[', ']');

        if (NombresEquipo.ContainsKey(limpio))
        {
            return limpio;
        }

        if (Sinonimos.TryGetValue(limpio, out var mapeado))
        {
            return mapeado;
        }

        // Si vino con varias palabras, probamos la primera y la frase completa.
        var primera = limpio.Split(new[] { ' ', ',', ';', ':' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
        if (primera is not null)
        {
            if (NombresEquipo.ContainsKey(primera))
            {
                return primera;
            }

            if (Sinonimos.TryGetValue(primera, out mapeado))
            {
                return mapeado;
            }
        }

        // Búsqueda por contención como último recurso.
        foreach (var clave in NombresEquipo.Keys)
        {
            if (limpio.Contains(clave, StringComparison.Ordinal))
            {
                return clave;
            }
        }

        foreach (var (clave, valor) in Sinonimos)
        {
            if (limpio.Contains(clave, StringComparison.Ordinal))
            {
                return valor;
            }
        }

        return null;
    }
}
