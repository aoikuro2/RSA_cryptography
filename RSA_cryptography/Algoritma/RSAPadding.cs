
using System;
using System.Numerics;
using System.Security.Cryptography;

namespace RSA_cryptography.Algorithms
{
    public static class RSAPadding
    {
        // PKCS#1 v1.5 encryption padding:
        // EM = 00 || 02 || PS || 00 || M

        public static byte[] Pad(byte[] message, int modulusLength)
        {
            if (message == null)
                throw new ArgumentNullException(nameof(message));

            if (modulusLength < 11)
                throw new ArgumentException(
                    "RSA modulus must be at least 11 bytes.");

            int paddingLength = modulusLength - message.Length - 3;

            if (paddingLength < 8)
                throw new ArgumentException(
                    "Message is too long for PKCS#1 v1.5 padding.");

            byte[] encoded = new byte[modulusLength];

            encoded[0] = 0x00;
            encoded[1] = 0x02;

            // Generate non-zero random padding bytes.
            using (RandomNumberGenerator rng =
                   RandomNumberGenerator.Create())
            {
                byte[] padding = new byte[paddingLength];

                for (int i = 0; i < paddingLength; i++)
                {
                    byte value;

                    do
                    {
                        byte[] randomByte = new byte[1];
                        rng.GetBytes(randomByte);
                        value = randomByte[0];
                    }
                    while (value == 0);

                    
                    padding[i] = value;
                }

                Array.Copy(padding, 0, encoded, 2, paddingLength);
            }

            encoded[2 + paddingLength] = 0x00;

            Array.Copy(
                message, 0,
                encoded, 3 + paddingLength,
                message.Length);

            return encoded;
        }

        public static byte[] Unpad(byte[] encoded)
        {
            if (encoded == null || encoded.Length < 11)
                throw new FormatException("Invalid padded message.");

            if (encoded[0] != 0x00 || encoded[1] != 0x02)
                throw new FormatException("Invalid PKCS#1 v1.5 padding.");

            int separator = -1;

            for (int i = 2; i < encoded.Length; i++)
            {
                if (encoded[i] == 0x00)
                {
                    separator = i;
                    break;
                }
            }

            if (separator < 10)
                throw new FormatException("Invalid PKCS#1 v1.5 padding.");

            byte[] message = new byte[encoded.Length - separator - 1];

            Array.Copy(
                encoded, separator + 1,
                message, 0,
                message.Length);

            return message;
        }
    }
}
