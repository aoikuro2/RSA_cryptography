using System;
using System.Collections.Generic;

namespace RSA_cryptography
{
    // CONTRACT BETWEEN THE GUI AND THE TECHNICAL LEAD'S RSA IMPLEMENTATION.
    // Keep these class names and public property names stable unless Form1.cs is updated too.

    public interface IRsaEngine
    {
        RsaKeyMaterial GenerateKeys(string p, string q, string e);
        RsaOperationResult Encrypt(string plaintext, RsaKeyMaterial keys);
        RsaOperationResult Decrypt(string ciphertext, RsaKeyMaterial keys);
    }

    public sealed class RsaKeyMaterial
    {
        public string P { get; set; }
        public string Q { get; set; }
        public string E { get; set; }
        public string N { get; set; }
        public string Phi { get; set; }
        public string D { get; set; }
        public IList<RsaTraceStep> GenerationTrace { get; set; }

        public RsaKeyMaterial()
        {
            GenerationTrace = new List<RsaTraceStep>();
        }
    }

    public sealed class RsaOperationResult
    {
        // Output is the final ciphertext for Encrypt(), or recovered plaintext for Decrypt().
        public string Output { get; set; }
        public IList<RsaTraceStep> Trace { get; set; }

        public RsaOperationResult()
        {
            Trace = new List<RsaTraceStep>();
        }
    }

    public sealed class RsaTraceStep
    {
        public string Title { get; set; }
        public string Formula { get; set; }
        public string Explanation { get; set; }
    }

    // This placeholder lets the GUI compile and open before the RSA engine is ready.
    // The technical lead replaces it with a class such as RsaEngine : IRsaEngine.
    public sealed class PendingRsaEngine : IRsaEngine
    {
        public RsaKeyMaterial GenerateKeys(string p, string q, string e)
        {
            throw new NotImplementedException("GenerateKeys() has not been implemented by the technical lead.");
        }

        public RsaOperationResult Encrypt(string plaintext, RsaKeyMaterial keys)
        {
            throw new NotImplementedException("Encrypt() has not been implemented by the technical lead.");
        }

        public RsaOperationResult Decrypt(string ciphertext, RsaKeyMaterial keys)
        {
            throw new NotImplementedException("Decrypt() has not been implemented by the technical lead.");
        }
    }
}
