
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using System.Text;

using RSA_cryptography.Algorithms;

namespace RSA_cryptography
{
    public sealed class RsaEngine : IRsaEngine
    {
        public RsaKeyMaterial GenerateKeys(
            string p, string q, string e)
        {
            BigInteger primeP = BigInteger.Parse(
                p, CultureInfo.InvariantCulture);

            BigInteger primeQ = BigInteger.Parse(
                q, CultureInfo.InvariantCulture);

            BigInteger publicExponent = BigInteger.Parse(
                e, CultureInfo.InvariantCulture);

            RSAKey key = RSAKeyGenerator.Generate(
                primeP, primeQ, publicExponent);

            RsaKeyMaterial material = new RsaKeyMaterial
            {
                P = key.P.ToString(),
                Q = key.Q.ToString(),
                E = key.E.ToString(),
                N = key.N.ToString(),
                Phi = key.Phi.ToString(),
                D = key.D.ToString()
            };

            material.GenerationTrace.Add(new RsaTraceStep
            {
                Title = "Prime numbers",
                Formula = "p = " + key.P + ", q = " + key.Q,
                Explanation = "Both input values have been validated as distinct prime numbers."
            });

            material.GenerationTrace.Add(new RsaTraceStep
            {
                Title = "Calculate modulus",
                Formula = "n = p × q = " + key.P + " × " + key.Q + " = " + key.N,
                Explanation = "The modulus is used in both public and private key operations."
            });

            material.GenerationTrace.Add(new RsaTraceStep
            {
                Title = "Calculate Euler's totient",
                Formula = "φ(n) = (p - 1)(q - 1) = " + key.Phi,
                Explanation = "This value is used to calculate the private exponent."
            });

            material.GenerationTrace.Add(new RsaTraceStep
            {
                Title = "Validate public exponent",
                Formula = "gcd(e, φ(n)) = " +
                    ModularArithmetic.GCD(key.E, key.Phi),
                Explanation = "The public exponent must be coprime with φ(n)."
            });

            material.GenerationTrace.Add(new RsaTraceStep
            {
                Title = "Calculate private exponent",
                Formula = "d = e⁻¹ mod φ(n) = " + key.D,
                Explanation = "The private exponent is the modular inverse of e modulo φ(n)."
            });

            return material;
        }

        public RsaOperationResult Encrypt(
            string plaintext, RsaKeyMaterial keys)
        {
            if (keys == null)
                throw new ArgumentNullException(nameof(keys));

            if (plaintext == null)
                throw new ArgumentNullException(nameof(plaintext));

            RSAKey key = RebuildKey(keys);

            
            if (key.N <= 255)
                throw new ArgumentException(
                    "The modulus must be greater than 255 for byte-based encoding.");

            byte[] bytes = Encoding.UTF8.GetBytes(plaintext);

            List<string> ciphertextBlocks = new List<string>();
            RsaOperationResult result = new RsaOperationResult();

            for (int i = 0; i < bytes.Length; i++)
            {
                BigInteger message = bytes[i];
                List<string> calculationTrace = new List<string>();

                BigInteger encrypted = RSAEncryption.Encrypt(
                    message, key, calculationTrace);

                ciphertextBlocks.Add(
                    encrypted.ToString(CultureInfo.InvariantCulture));

                
                if (i == 0)
                {
                    result.Trace.Add(new RsaTraceStep
                    {
                        Title = "Plaintext encoding",
                        Formula = "M = " + message,
                        Explanation = "The first UTF-8 byte is converted into an integer."
                    });

                    AddCalculationTrace(
                        result.Trace, calculationTrace);
                }
            }

            result.Output = String.Join(" ", ciphertextBlocks);

            result.Trace.Add(new RsaTraceStep
            {
                Title = "Encryption completed",
                Formula = "C = " + result.Output,
                Explanation = "Ciphertext blocks are represented as decimal numbers separated by spaces."
            });

            return result;
        }

        public RsaOperationResult Decrypt(
            string ciphertext, RsaKeyMaterial keys)
        {
            if (keys == null)
                throw new ArgumentNullException(nameof(keys));

            if (ciphertext == null)
                throw new ArgumentNullException(nameof(ciphertext));

            RSAKey key = RebuildKey(keys);

            if (key.N <= 255)
                throw new ArgumentException(
                    "The modulus must be greater than 255 for byte-based encoding.");

            string[] blocks = ciphertext.Split(
                new char[] { ' ', '\r', '\n', '\t', ',' },
                StringSplitOptions.RemoveEmptyEntries);

            List<byte> decryptedBytes = new List<byte>();
            RsaOperationResult result = new RsaOperationResult();

            for (int i = 0; i < blocks.Length; i++)
            {
                BigInteger encrypted;

                if (!BigInteger.TryParse(
                    blocks[i],
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out encrypted))
                {
                    throw new FormatException(
                        "Invalid ciphertext block: " + blocks[i]);
                }

                List<string> calculationTrace = new List<string>();

                BigInteger decrypted = RSADecryption.Decrypt(
                    encrypted, key, calculationTrace);

                if (decrypted < 0 || decrypted > 255)
                {
                    throw new FormatException(
                        "Decrypted block is outside the valid byte range.");
                }

                decryptedBytes.Add((byte)decrypted);

                
                if (i == 0)
                {
                    AddCalculationTrace(
                        result.Trace, calculationTrace);
                }
            }

            try
            {
                result.Output = new UTF8Encoding(false, true)
                    .GetString(decryptedBytes.ToArray());
            }
            catch (DecoderFallbackException)
            {
                throw new FormatException(
                    "Decrypted bytes are not valid UTF-8 text.");
            }

            result.Trace.Add(new RsaTraceStep
            {
                Title = "Decryption completed",
                Formula = "M = C^d mod n",
                Explanation = "The recovered numerical blocks have been converted back into UTF-8 text."
            });

            return result;
        }

        private static RSAKey RebuildKey(RsaKeyMaterial keys)
        {
            BigInteger p = BigInteger.Parse(
                keys.P, CultureInfo.InvariantCulture);

            BigInteger q = BigInteger.Parse(
                keys.Q, CultureInfo.InvariantCulture);

            BigInteger e = BigInteger.Parse(
                keys.E, CultureInfo.InvariantCulture);

            return RSAKeyGenerator.Generate(p, q, e);
        }

        private static void AddCalculationTrace(
            IList<RsaTraceStep> destination,
            List<string> calculationTrace)
        {
            for (int i = 0; i < calculationTrace.Count; i++)
            {
                destination.Add(new RsaTraceStep
                {
                    Title = "Calculation step " + (i + 1),
                    Formula = calculationTrace[i],
                    Explanation = "Part of the repeated-squaring modular exponentiation process."
                });
            }
        }
    }
}
