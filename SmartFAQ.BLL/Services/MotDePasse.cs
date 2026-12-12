using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SmartFAQ.BLL.Services
{
    public class MotDePasse
    {
        private const int TailleSel = 16;

        private const int TailleHash = 32;

        private const int Iterations = 100000;

        public static (byte[] hash, byte[] sel)
            Hacher(string motDePasse)
        {
            byte[] sel =
                RandomNumberGenerator.GetBytes(
                    TailleSel);

            using var pbkdf2 =
                new Rfc2898DeriveBytes(
                    motDePasse,
                    sel,
                    Iterations,
                    HashAlgorithmName.SHA256);

            byte[] hash =
                pbkdf2.GetBytes(
                    TailleHash);

            return (hash, sel);
        }

        public static bool Verifier(
            string motDePasse,
            byte[] hashAttendu,
            byte[] sel)
        {
            using var pbkdf2 =
                new Rfc2898DeriveBytes(
                    motDePasse,
                    sel,
                    Iterations,
                    HashAlgorithmName.SHA256);

            byte[] hashCalcule =
                pbkdf2.GetBytes(
                    TailleHash);

            return CryptographicOperations
                .FixedTimeEquals(
                    hashCalcule,
                    hashAttendu);
        }
    }
}
