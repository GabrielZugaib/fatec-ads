using System;
using System.Windows.Forms;

namespace Atividade7
{
    /// <summary>Exercício 1: contagens numa frase de até 300 caracteres.</summary>
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            ATE300.MaxLength = 300;
        }

        private void btnEspacoBranco_Click(object sender, EventArgs e)
        {
            if (TemFrase()) MessageBox.Show("Espaços em branco na frase: " + Textos.ContarEspacos(ATE300.Text));
        }

        private void btnVezesR_Click(object sender, EventArgs e)
        {
            if (TemFrase()) MessageBox.Show("Letras 'R' na frase: " + Textos.ContarLetra(ATE300.Text, 'R'));
        }

        private void btnParLetras_Click(object sender, EventArgs e)
        {
            if (TemFrase()) MessageBox.Show("Pares de letras iguais seguidas: " + Textos.ContarParesIguais(ATE300.Text));
        }

        private bool TemFrase()
        {
            if (ATE300.Text != "") return true;
            MessageBox.Show("Digite uma frase na caixa de texto!");
            ATE300.Focus();
            return false;
        }
    }
}
