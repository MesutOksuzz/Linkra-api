using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;
using Linkra.Application.Common.Interfaces;

namespace Linkra.Infrastructure.Security;

public class Argon2PasswordHasher : IPasswordHasher
{
    private const int SaltSize = 16;         // 128 bit
    private const int HashSize = 32;         // 256 bit
    private const int MemorySizeKb = 65536;  // 64 MB
    private const int Iterations = 3;
    private const int Parallelism = 1;

    public string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Compute(password, salt, MemorySizeKb, Iterations, Parallelism, HashSize);

        return $"argon2id$m={MemorySizeKb},t={Iterations},p={Parallelism}" +
               $"${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public bool Verify(string password, string passwordHash)
    {
        var parts = passwordHash.Split('$');
        if (parts.Length != 4 || parts[0] != "argon2id")
            return false;

        var settings = parts[1]
            .Split(',')
            .Select(x => x.Split('='))
            .ToDictionary(x => x[0], x => int.Parse(x[1]));

        var salt = Convert.FromBase64String(parts[2]);
        var expectedHash = Convert.FromBase64String(parts[3]);

        var actualHash = Compute(password, salt, settings["m"], settings["t"], settings["p"], expectedHash.Length);

        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }

    private static byte[] Compute(string password, byte[] salt, int memorySizeKb, int iterations, int parallelism, int hashSize)
    {
        using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
        {
            Salt = salt,
            MemorySize = memorySizeKb,
            Iterations = iterations,
            DegreeOfParallelism = parallelism
        };

        return argon2.GetBytes(hashSize);
    }
}