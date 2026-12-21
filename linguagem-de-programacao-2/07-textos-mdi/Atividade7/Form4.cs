using System;
using System.Windows.Forms;

namespace Atividade7
{
    /// <summary>Exercício 3: palíndromo, sem ligar para acento, espaço e pontuação.</summary>
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void btntestepalindromo_Click(object sender, EventArgs e)
        {
            string limpa = Textos.Normalizar(richTextBox1.Text);
            if (limpa == "")
                MessageBox.Show("Digite uma palavra ou frase!");
            else
                MessageBox.Show(limpa + (Textos.EhPalindromo(richTextBox1.Text) ? "\nÉ palíndromo!" : "\nNão é palíndromo!"));
        }
    }
}
