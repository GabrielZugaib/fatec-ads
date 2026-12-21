using System;
using System.Windows.Forms;

namespace Atividade7
{
    /// <summary>Exercício 2: H = 1 + 1/2 + ... + 1/N.</summary>
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            int numero;
            if (!int.TryParse(txtnumeroN.Text, out numero) || numero <= 0)
            {
                MessageBox.Show("Digite um número inteiro maior que 0!");
                txtnumeroN.Focus();
                return;
            }
            MessageBox.Show("O número H é: " + Textos.SomaHarmonica(numero).ToString("F2"));
        }
    }
}
