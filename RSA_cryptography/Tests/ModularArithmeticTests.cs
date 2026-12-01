
using System;
using System.Collections.Generic;
using System.Numerics;
using RSA_cryptography.Algorithms;
using System.Diagnostics;


namespace RSA_cryptography.Tests
{
    public static class ModularArithmeticTests
    {
        public static void RunTests()
        {
            // Test 1: GCD
            BigInteger gcd = ModularArithmetic.GCD(3120, 17);
            Debug.WriteLine("GCD: " + gcd);

            // Test 2: Modular inverse
            BigInteger inverse =
                ModularArithmetic.ModInverse(17, 3120);

            Debug.WriteLine("Modular inverse: " + inverse);

            // Test 3: Encryption
            List<string> encryptionTrace = new List<string>();

            BigInteger encrypted = ModularArithmetic.ModExp(
                65, 17, 3233, encryptionTrace
            );

            Debug.WriteLine("Encrypted: " + encrypted);

            // Test 4: Decryption
            BigInteger decrypted = ModularArithmetic.ModExp(
                encrypted, inverse, 3233
            );

            Debug.WriteLine("Decrypted: " + decrypted);

            // Verify
            if (gcd != 1 ||
                inverse != 2753 ||
                encrypted != 2790 ||
                decrypted != 65)
            {
                throw new Exception("RSA mathematical test failed.");
            }

            Debug.WriteLine("ALL TESTS PASSED!");

            Debug.WriteLine("\nEncryption trace:");

            foreach (string step in encryptionTrace)
            {
                Debug.WriteLine(step);
            }
        }
    }
}
