namespace IGym.Infrastructure.Identity;

public sealed class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = string.Empty;

    public string Issuer { get; set; } = "IGym.Api";

    public string Audience { get; set; } = "IGym.Clientes";

    public int ExpiraMinutos { get; set; } = 120;
}
