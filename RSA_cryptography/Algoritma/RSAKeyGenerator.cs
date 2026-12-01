
using System;
using System.Numerics;

namespace RSA_cryptography.Algorithms
{
    public static class RSAKeyGenerator
    {
        public static RSAKey Generate(
            BigInteger p,
            BigInteger q,
            BigInteger e)
        {
            return new RSAKey(p, q, e);
        }
    }
}
