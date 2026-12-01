using RSA_cryptography.Tests;

namespace RSA_cryptography
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            RSAKeyGeneratorTests.RunTests();
        }
    }
}
