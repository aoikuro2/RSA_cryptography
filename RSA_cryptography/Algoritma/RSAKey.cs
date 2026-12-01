using System;
using System.Numerics;

namespace RSA_cryptography.Algorithms
{
    public class RSAKey
    {
        public BigInteger P { get; }
        public BigInteger Q { get; }
        public BigInteger N { get; }
        public BigInteger Phi { get; }
        public BigInteger E { get; }
        public BigInteger D { get; }

        public RSAKey(
            BigInteger p,
            BigInteger q,
            BigInteger e)
        {
            if (!PrimeGenerator.IsPrime(p))
                throw new ArgumentException("P must be prime.");

            if (!PrimeGenerator.IsPrime(q))
                throw new ArgumentException("Q must be prime.");

            if (p == q)
                throw new ArgumentException("P and Q must be different.");

            P = p;
            Q = q;
            N = P * Q;
            Phi = (P - 1) * (Q - 1);
            E = e;

            if (E <= 1 || E >= Phi)
                throw new ArgumentException("E must be between 1 and Phi.");

            if (ModularArithmetic.GCD(E, Phi) != 1)
                throw new ArgumentException(
                    "E and Phi must be coprime.");

            D = ModularArithmetic.ModInverse(E, Phi);
        }
    }
}
