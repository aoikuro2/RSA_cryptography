
using System;
using System.Numerics;

namespace RSA_cryptography.Algorithms
{
    public static class PrimeGenerator
    {

        public static bool IsPrime(BigInteger number)
        {
            if (number < 2)
                return false;
                     
            if (number == 2)
                return true;

            if (number % 2 == 0)
                return false;

            for (BigInteger i = 3; i * i <= number; i += 2)
            {
                if (number % i == 0)
                    return false;
            }

            return true;
        }
    }
}
