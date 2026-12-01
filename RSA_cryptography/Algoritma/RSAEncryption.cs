
using System;
using System.Collections.Generic;
using System.Numerics;

namespace RSA_cryptography.Algorithms
{
    public static class RSAEncryption
    {
        public static BigInteger Encrypt(
            BigInteger message,
            RSAKey key,
            List<string> trace = null)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            if (message < 0 || message >= key.N)
            {
                throw new ArgumentException(
                    "Message must be between 0 and N - 1.");
            }

            trace?.Add("=== RSA ENCRYPTION ===");
            trace?.Add("Message (M) = " + message);
            trace?.Add("Public exponent (E) = " + key.E);
            trace?.Add("Modulus (N) = " + key.N);
            trace?.Add("Formula: C = M^E mod N");

            BigInteger ciphertext = ModularArithmetic.ModExp(
                message,
                key.E,
                key.N,
                trace
            );

            trace?.Add("Ciphertext (C) = " + ciphertext);

            return ciphertext;
        }
    }
}
