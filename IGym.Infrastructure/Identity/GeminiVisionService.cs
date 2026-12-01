using System.Net.Http.Json;
using System.Text.Json;
using IGym.Application.Common.Interfaces;
using Microsoft.Extensions.Options;

namespace IGym.Infrastructure.Identity;

public sealed class GeminiVisionService : IVisionService
{
    private readonly IHttpClientFactory _httpFactory;
    private readonly GeminiSettings _settings;

    private const string Prompt = """
        Sos un asistente que identifica equipamiento de gimnasio a partir de una foto.
        Mirá la imagen y respondé ÚNICAMENTE con uno de estos identificadores exactos
        (sin explicación, sin comillas, sin texto adicional):

        band, barbell, bodyweight, cable, dumbbell, ez-bar, kettlebell, lever, machine, other, sled, smith.

        Significado:
        - band: banda elástica
        - barbell: barra recta
        - bodyweight: sin equipo (peso corporal)
        - cable: polea / cable
        - dumbbell: mancuernas
        - ez-bar: barra Z (curva)
        - kettlebell: kettlebell
        - lever: máquina de palanca
        - machine: máquina de gimnasio genérica
        - other: otro / no identificable
        - sled: trineo
        - smith: máquina Smith

        Si no podés identificarlo, respondé "other".
        """;

    public GeminiVisionService(IHttpClientFactory httpFactory, IOptions<GeminiSettings> options)
    {
        _httpFactory = httpFactory;
        _settings = options.Value;
    }

    private const string ModeloRespaldo = "gemini-3.5-flash-lite";

    public async Task<string?> IdentificarEquipoAsync(
        byte[] imagen,
        string mimeType,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_settings.ApiKey))
        {
            throw new InvalidOperationException(
                "Configure Gemini:ApiKey mediante User Secrets o la variable de entorno Gemini__ApiKey.");
        }

        var mime = string.IsNullOrWhiteSpace(mimeType) ? "image/jpeg" : mimeType;
        var data = Convert.ToBase64String(imagen);

        // Intentamos primero con el modelo configurado; si falla (por ejemplo,
        // por alta demanda o porque dejó de existir), probamos con el modelo
        // de respaldo gratuito.
        var modelos = new List<string> { _settings.Model };

        if (!string.Equals(_settings.Model, ModeloRespaldo, StringComparison.OrdinalIgnoreCase))
        {
            modelos.Add(ModeloRespaldo);
        }

        Exception? ultimoError = null;

        foreach (var modelo in modelos)
        {
            try
            {
                return await LlamarGeminiAsync(modelo, mime, data, cancellationToken);
            }
            catch (Exception ex)
            {
                ultimoError = ex;
            }
        }

        throw ultimoError ?? new InvalidOperationException("No se pudo identificar el equipo.");
    }

    private async Task<string?> LlamarGeminiAsync(
        string modelo,
        string mimeType,
        string data,
        CancellationToken cancellationToken)
    {
        var url = $"{_settings.BaseUrl.TrimEnd('/')}/v1beta/models/{modelo}:generateContent?key={_settings.ApiKey}";

        var payload = new
        {
            contents = new[]
            {
                new
                {
                    parts = new object[]
                    {
                        new { text = Prompt },
                        new
                        {
                            inline_data = new
                            {
                                mime_type = mimeType,
                                data
                            }
                        }
                    }
                }
            },
            generationConfig = new
            {
                temperature = 0.0,
                maxOutputTokens = 16
            }
        };

        var client = _httpFactory.CreateClient();

        using var response = await client.PostAsJsonAsync(url, payload, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var detalle = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new HttpRequestException(
                $"Gemini ({modelo}) devolvió {(int)response.StatusCode}: {detalle}");
        }

        using var doc = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync(cancellationToken),
            cancellationToken: cancellationToken);

        var texto = doc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        return texto?.Trim().ToLowerInvariant();
    }
}
