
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

        public RsaOperationResult Encrypt(string plaintext, RsaKeyMaterial keys)
        {
            if (keys == null)
                throw new ArgumentNullException(nameof(keys));

            if (plaintext == null)
                throw new ArgumentNullException(nameof(plaintext));

            RSAKey key = RebuildKey(keys);

            int k = GetModulusLength(key.N);
            int maxBlockSize = k - 11;

            if (maxBlockSize < 1)
                throw new ArgumentException(
                    "RSA modulus is too small for PKCS#1 v1.5 padding.");

            byte[] message = Encoding.UTF8.GetBytes(plaintext);

            List<string> ciphertextBlocks = new List<string>();
            RsaOperationResult result = new RsaOperationResult();

            for (int i = 0; i < message.Length; i += maxBlockSize)
            {
                int length = Math.Min(maxBlockSize, message.Length - i);

                byte[] messageBlock = new byte[length];
                Array.Copy(message, i, messageBlock, 0, length);

                byte[] paddedBlock = RSAPadding.Pad(messageBlock, k);

                BigInteger paddedMessage = new BigInteger(
                    paddedBlock, isUnsigned: true, isBigEndian: true);

                BigInteger encrypted = RSAEncryption.Encrypt(paddedMessage, key);

                ciphertextBlocks.Add(
                    encrypted.ToString(CultureInfo.InvariantCulture));

                if (i == 0)
                {
                    result.Trace.Add(new RsaTraceStep
                    {
                        Title = "PKCS#1 v1.5 Padding",
                        Formula = "EM = 00 || 02 || PS || 00 || M",
                        Explanation =
                            "The first plaintext block is encoded with PKCS#1 v1.5 padding. " +
                            "PS contains random non-zero bytes and has at least 8 bytes."
                    });

                    result.Trace.Add(new RsaTraceStep
                    {
                        Title = "RSA Encryption",
                        Formula = "C = EM^e mod n",
                        Explanation =
                            "The padded message is converted into an integer and encrypted."
                    });
                }
            }

            result.Output = string.Join(" ", ciphertextBlocks);

            result.Trace.Add(new RsaTraceStep
            {
                Title = "Encryption Completed",
                Formula = "C = EM^e mod n",
                Explanation = "All plaintext blocks have been encrypted."
            });

            return result;
        }


        public RsaOperationResult Decrypt(string ciphertext, RsaKeyMaterial keys)
        {
            if (keys == null)
                throw new ArgumentNullException(nameof(keys));

            if (ciphertext == null)
                throw new ArgumentNullException(nameof(ciphertext));

            RSAKey key = RebuildKey(keys);

            int k = GetModulusLength(key.N);

            if (k < 11)
                throw new ArgumentException(
                    "RSA modulus is too small for PKCS#1 v1.5 padding.");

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
                    throw new FormatException("Invalid ciphertext block.");
                }

                BigInteger decrypted = RSADecryption.Decrypt(encrypted, key);

                byte[] paddedBlock = decrypted.ToByteArray(
                    isUnsigned: true,
                    isBigEndian: true);

                // Restore leading zero bytes to the modulus length.
                if (paddedBlock.Length > k)
                    throw new FormatException("Invalid decrypted block.");

                byte[] fixedBlock = new byte[k];

                Array.Copy(
                    paddedBlock, 0,
                    fixedBlock, k - paddedBlock.Length,
                    paddedBlock.Length);

                byte[] messageBlock = RSAPadding.Unpad(fixedBlock);

                decryptedBytes.AddRange(messageBlock);

                if (i == 0)
                {
                    result.Trace.Add(new RsaTraceStep
                    {
                        Title = "RSA Decryption",
                        Formula = "EM = C^d mod n",
                        Explanation =
                            "The ciphertext block is decrypted using the private exponent."
                    });

                    result.Trace.Add(new RsaTraceStep
                    {
                        Title = "Remove PKCS#1 v1.5 Padding",
                        Formula = "M = Unpad(EM)",
                        Explanation =
                            "The padding structure is checked and removed to recover the original message block."
                    });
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
                    "Decrypted data is not valid UTF-8 text.");
            }

            result.Trace.Add(new RsaTraceStep
            {
                Title = "Decryption Completed",
                Formula = "Plaintext = UTF8Decode(M)",
                Explanation = "All decrypted blocks have been combined and decoded."
            });

            return result;
        }


        private static int GetModulusLength(BigInteger n)
        {
            byte[] bytes = n.ToByteArray(isUnsigned: true, isBigEndian: true);
            return bytes.Length;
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
