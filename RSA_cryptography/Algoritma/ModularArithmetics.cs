
using System;
using System.Collections.Generic;
using System.Numerics;

namespace RSA_cryptography.Algorithms
{
    public static class ModularArithmetic
    {
        // 1. Euclidean Algorithm
        public static BigInteger GCD(BigInteger a, BigInteger b)
        {
            a = BigInteger.Abs(a);
            b = BigInteger.Abs(b);

            while (b != 0)
            {
                BigInteger temp = b;
                b = a % b;
                a = temp;
            }

            return a;
        }

        // 2. Extended Euclidean Algorithm
        public static BigInteger ExtendedGCD(
            BigInteger a,
            BigInteger b,
            out BigInteger x,
            out BigInteger y)
        {
            if (b == 0)
            {
                x = 1;
                y = 0;
                return a;
            }

            BigInteger gcd = ExtendedGCD(
                b,
                a % b,
                out BigInteger x1,
                out BigInteger y1
            );

            x = y1;
            y = x1 - (a / b) * y1;

            return gcd;
        }

        // 3. Modular Inverse
        public static BigInteger ModInverse(
            BigInteger e,
            BigInteger phi)
        {
            if (phi <= 1)
                throw new ArgumentException("Phi must be greater than 1.");

            BigInteger gcd = ExtendedGCD(
                e,
                phi,
                out BigInteger x,
                out BigInteger y
            );

            if (gcd != 1)
                throw new ArgumentException(
                    "Modular inverse does not exist."
                );

            return (x % phi + phi) % phi;
        }

        // 4. Modular Exponentiation
        // Square-and-Multiply Algorithm
        public static BigInteger ModExp(
            BigInteger baseValue,
            BigInteger exponent,
            BigInteger modulus,
            List<string> trace = null)
        {
            if (modulus <= 0)
                throw new ArgumentException("Modulus must be positive.");

            if (exponent < 0)
                throw new ArgumentException("Exponent cannot be negative.");

            BigInteger result = 1 % modulus;

            baseValue = ((baseValue % modulus) + modulus) % modulus;

            trace?.Add("Initial result = " + result);
            trace?.Add("Initial base = " + baseValue);
            trace?.Add("Initial exponent = " + exponent);

            while (exponent > 0)
            {
                if (exponent % 2 == 1)
                {
                    result = (result * baseValue) % modulus;

                    trace?.Add(
                        "Multiply: result = " + result
                    );
                }

                baseValue = (baseValue * baseValue) % modulus;
                exponent /= 2;

                trace?.Add(
                    "Square base = " + baseValue +
                    ", exponent = " + exponent
                );
            }

            trace?.Add("Final result = " + result);

            return result;
        }
    }
}
