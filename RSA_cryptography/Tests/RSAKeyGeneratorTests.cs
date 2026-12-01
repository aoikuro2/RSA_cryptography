
using System;
using System.Diagnostics;
using System.Numerics;
using RSA_cryptography.Algorithms;

namespace RSA_cryptography.Tests
{
    public static class RSAKeyGeneratorTests
    {
        public static void RunTests()
        {
            Debug.WriteLine("=== RSA KEY GENERATOR TESTS ===");

            //Test valid key generation
            RSAKey key = RSAKeyGenerator.Generate(61, 53, 17);

            Debug.Assert(key.P == 61);
            Debug.Assert(key.Q == 53);
            Debug.Assert(key.N == 3233);
            Debug.Assert(key.Phi == 3120);
            Debug.Assert(key.E == 17);
            Debug.Assert(key.D == 2753);

            Debug.WriteLine("Valid key generation passed!");

            //Test invalid prime input
            bool invalidPrimeRejected = false;

            try
            {
                RSAKeyGenerator.Generate(60, 53, 17);
            }
            catch (ArgumentException)
            {
                invalidPrimeRejected = true;
            }

            Debug.Assert(invalidPrimeRejected);

            //Test invalid public exponent
            bool invalidExponentRejected = false;

            try
            {
                RSAKeyGenerator.Generate(61, 53, 12);
            }
            catch (ArgumentException)
            {
                invalidExponentRejected = true;
            }

            Debug.Assert(invalidExponentRejected);

            Debug.WriteLine("Invalid input tests passed!");
            Debug.WriteLine("ALL RSA KEY GENERATOR TESTS PASSED!");
        }
    }
}
