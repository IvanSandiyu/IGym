using System.Security.Cryptography;
using IGym.Application.Common.Interfaces;

namespace IGym.Infrastructure.Identity;

/// <summary>
/// Hash de contraseñas con PBKDF2-SHA256. No requiere dependencias externas.
/// Formato: PBKDF2$iteraciones$saltBase64$hashBase64
/// </summary>
public sealed class PasswordHasherServicio : IPasswordHasher
{
    private const int Iteraciones = 600_000;
    private const int TamanoSalt = 16;
    private const int TamanoHash = 32;

    public string Hashear(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("La contraseña no puede estar vacía.", nameof(password));
        }

        var salt = RandomNumberGenerator.GetBytes(TamanoSalt);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            Iteraciones,
            HashAlgorithmName.SHA256,
            TamanoHash);

        return $"PBKDF2${Iteraciones}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public bool Verificar(string password, string hash)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(hash))
        {
            return false;
        }

        var partes = hash.Split('$');
        if (partes.Length != 4 ||
            partes[0] != "PBKDF2" ||
            !int.TryParse(partes[1], out var iteraciones) ||
            iteraciones <= 0)
        {
            return false;
        }

        try
        {
            var salt = Convert.FromBase64String(partes[2]);
            var hashEsperado = Convert.FromBase64String(partes[3]);

            var hashCalculado = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                iteraciones,
                HashAlgorithmName.SHA256,
                hashEsperado.Length);

            return CryptographicOperations.FixedTimeEquals(hashCalculado, hashEsperado);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    public string HashFalso => _hashFalso;

    public bool NecesitaRehash(string hash)
    {
        if (string.IsNullOrWhiteSpace(hash))
        {
            return true;
        }

        var partes = hash.Split('$');
        if (partes.Length != 4 ||
            partes[0] != "PBKDF2" ||
            !int.TryParse(partes[1], out var iteraciones))
        {
            return true;
        }

        return iteraciones < Iteraciones;
    }

    /// <summary>
    /// Hash falso usado para igualar los tiempos de respuesta cuando el usuario no existe.
    /// Se calcula una sola vez al cargar la clase.
    /// </summary>
    private static readonly string _hashFalso = new PasswordHasherServicio().Hashear("dummy-para-tiempo-constante");
}
