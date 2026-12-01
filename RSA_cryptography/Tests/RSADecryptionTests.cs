
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using RSA_cryptography.Algorithms;

namespace RSA_cryptography.Tests
{
    public static class RSADecryptionTests
    {
        public static void RunTests()
        {
            Debug.WriteLine("=== RSA DECRYPTION TESTS ===");

            RSAKey key = RSAKeyGenerator.Generate(61, 53, 17);

            //Encrypt
            BigInteger originalMessage = 65;

            BigInteger ciphertext = RSAEncryption.Encrypt(
                originalMessage, key);

            //Decrypt ct
            List<string> trace = new List<string>();

            BigInteger decryptedMessage = RSADecryption.Decrypt(
                ciphertext, key, trace);

            Debug.Assert(ciphertext == 2790);
            Debug.Assert(decryptedMessage == originalMessage);

            Debug.WriteLine("Original message: " + originalMessage);
            Debug.WriteLine("Ciphertext: " + ciphertext);
            Debug.WriteLine("Decrypted message: " + decryptedMessage);

            Debug.WriteLine("Encryption-decryption test passed!");

            //Verify trace
            Debug.Assert(trace.Count > 0);
            Debug.WriteLine("Trace generation test passed!");

            //Tes Invalid ct
            bool invalidCiphertextRejected = false;

            try
            {
                RSADecryption.Decrypt(key.N, key);
            }
            catch (ArgumentException)
            {
                invalidCiphertextRejected = true;
            }

            Debug.Assert(invalidCiphertextRejected);

            Debug.WriteLine("Invalid ciphertext test passed!");
            Debug.WriteLine("ALL RSA DECRYPTION TESTS PASSED!");
        }
    }
}
