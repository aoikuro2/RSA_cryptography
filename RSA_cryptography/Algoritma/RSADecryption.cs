
using System;
using System.Collections.Generic;
using System.Numerics;

namespace RSA_cryptography.Algorithms
{
    public static class RSADecryption
    {
        public static BigInteger Decrypt(
            BigInteger ciphertext,
            RSAKey key,
            List<string> trace = null)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            if (ciphertext < 0 || ciphertext >= key.N)
            {
                throw new ArgumentException(
                    "Ciphertext must be between 0 and N - 1.");
            }

            trace?.Add("=== RSA DECRYPTION ===");
            trace?.Add("Ciphertext (C) = " + ciphertext);
            trace?.Add("Private exponent (D) = " + key.D);
            trace?.Add("Modulus (N) = " + key.N);
            trace?.Add("Formula: M = C^D mod N");

            BigInteger message = ModularArithmetic.ModExp(
                ciphertext,
                key.D,
                key.N,
                trace
            );

            trace?.Add("Decrypted message (M) = " + message);

            return message;
        }
    }
}
