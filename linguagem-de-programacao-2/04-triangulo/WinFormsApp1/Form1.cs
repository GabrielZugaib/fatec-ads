using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnverificar_Click(object sender, EventArgs e)
        {
            double a, b, c;
            if (!Ler(txtbm1, out a) || !Ler(txtbm2, out b) || !Ler(txtbm3, out c)) return;

            string tipo = Triangulo.Classificar(a, b, c);
            if (tipo == null)
            {
                MessageBox.Show("Esses lados não formam um triângulo: cada lado tem de ser menor que a soma dos outros dois.");
                txtbm1.Focus();
                return;
            }
            MessageBox.Show("Triângulo " + tipo + "!");
        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            txtbm1.Clear();
            txtbm2.Clear();
            txtbm3.Clear();
            txtbm1.Focus();
        }

        private void btnsair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtbm1_Validated(object sender, EventArgs e) { AvisarSeInvalido(txtbm1); }
        private void txtbm2_Validated(object sender, EventArgs e) { AvisarSeInvalido(txtbm2); }
        private void txtbm3_Validated(object sender, EventArgs e) { AvisarSeInvalido(txtbm3); }

        private static bool Ler(TextBox campo, out double valor)
        {
            if (double.TryParse(campo.Text, out valor) && valor > 0) return true;
            MessageBox.Show("Digite um número maior que zero!");
            campo.Focus();
            return false;
        }

        private static void AvisarSeInvalido(TextBox campo)
        {
            double valor;
            if (campo.Text != "" && !(double.TryParse(campo.Text, out valor) && valor > 0))
                MessageBox.Show("Digite um número maior que zero!");
        }
    }
}
