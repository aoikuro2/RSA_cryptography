namespace RSA_cryptography
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            RSA_cryptography.Tests.PrimeGeneratorTests.RunTests();
        }
    }
}
