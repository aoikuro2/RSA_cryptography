
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using RSA_cryptography.Algorithms;

namespace RSA_cryptography.Tests
{
    public static class RSAEncryptionTests
    {
        public static void RunTests()
        {
            Debug.WriteLine("=== RSA ENCRYPTION TESTS ===");

            RSAKey key = RSAKeyGenerator.Generate(61, 53, 17);


            BigInteger message = 65;

            List<string> trace = new List<string>();

            BigInteger encrypted = RSAEncryption.Encrypt(
                message, key, trace);

            Debug.Assert(encrypted == 2790);

            Debug.WriteLine("Message: " + message);
            Debug.WriteLine("Encrypted: " + encrypted);
            Debug.WriteLine("Encryption test passed!");


            Debug.Assert(trace.Count > 0);
            Debug.WriteLine("Trace generation test passed!");


            bool invalidMessageRejected = false;

            try
            {
                RSAEncryption.Encrypt(key.N, key);
            }
            catch (ArgumentException)
            {
                invalidMessageRejected = true;
            }

            Debug.Assert(invalidMessageRejected);
            Debug.WriteLine("Invalid message test passed!");

            Debug.WriteLine("ALL RSA ENCRYPTION TESTS PASSED!");
        }
    }
}
