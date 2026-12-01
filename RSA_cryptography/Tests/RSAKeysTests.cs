
using System.Diagnostics;
using System.Numerics;
using RSA_cryptography.Algorithms;

namespace RSA_cryptography.Tests
{
    public static class RSAKeyTests
    {
        public static void RunTests()
        {
            Debug.WriteLine("=== RSA KEY TESTS ===");

            RSAKey key = new RSAKey(61, 53, 17);

            Debug.Assert(key.N == 3233);
            Debug.Assert(key.Phi == 3120);
            Debug.Assert(key.D == 2753);

            Debug.WriteLine("N: " + key.N);
            Debug.WriteLine("Phi: " + key.Phi);
            Debug.WriteLine("E: " + key.E);
            Debug.WriteLine("D: " + key.D);

            Debug.WriteLine("RSA key tests passed!");
        }
    }
}
