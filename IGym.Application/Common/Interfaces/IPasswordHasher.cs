namespace IGym.Application.Common.Interfaces;

public interface IPasswordHasher
{
    string Hashear(string password);

    bool Verificar(string password, string hash);

    bool NecesitaRehash(string hash);

    /// <summary>
    /// Hash falso para igualar los tiempos de respuesta cuando el usuario no existe.
    /// </summary>
    string HashFalso { get; }
}
