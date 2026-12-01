
using System;
using System.Diagnostics;
using System.Numerics;
using RSA_cryptography.Algorithms;

namespace RSA_cryptography.Tests
{
    public static class PrimeGeneratorTests
    {
        public static void RunTests()
        {
            Debug.WriteLine("=== PRIME VALIDATION TESTS ===");

            // Test prime numbers
            Debug.Assert(PrimeGenerator.IsPrime(2));
            Debug.Assert(PrimeGenerator.IsPrime(3));
            Debug.Assert(PrimeGenerator.IsPrime(53));
            Debug.Assert(PrimeGenerator.IsPrime(61));

            // Test non-prime numbers
            Debug.Assert(!PrimeGenerator.IsPrime(1));
            Debug.Assert(!PrimeGenerator.IsPrime(0));
            Debug.Assert(!PrimeGenerator.IsPrime(4));
            Debug.Assert(!PrimeGenerator.IsPrime(9));
            Debug.Assert(!PrimeGenerator.IsPrime(15));
            Debug.Assert(!PrimeGenerator.IsPrime(100));

            Debug.WriteLine("Prime validation tests passed!");
        }
    }
}
