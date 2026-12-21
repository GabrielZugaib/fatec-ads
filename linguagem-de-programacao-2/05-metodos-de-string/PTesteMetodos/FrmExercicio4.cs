using System;
using System.Windows.Forms;

namespace PTesteMetodos
{
    public partial class FrmExercicio4 : Form
    {
        public FrmExercicio4()
        {
            InitializeComponent();
        }

        private void btnNum_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Caracteres numéricos: " + Frases.ContarNumericos(rchtxtFrase.Text));
        }

        private void btnBlank_Click(object sender, EventArgs e)
        {
            int posicao = Frases.PrimeiroEspaco(rchtxtFrase.Text);
            MessageBox.Show(posicao == 0
                ? "A frase não tem espaço em branco."
                : "O primeiro espaço em branco fica na posição " + posicao + ".");
        }

        private void btnAlfa_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Letras: " + Frases.ContarLetras(rchtxtFrase.Text));
        }
    }
}
