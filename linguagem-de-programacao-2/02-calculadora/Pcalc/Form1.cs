using System;
using System.Windows.Forms;

namespace Pcalc
{
    public partial class FormCalculadora : Form
    {
        public FormCalculadora()
        {
            InitializeComponent();
        }

        private void textBox1_Validated(object sender, EventArgs e)
        {
            AvisarSeInvalido(textnum1);
        }

        private void textBox2_Validated(object sender, EventArgs e)
        {
            AvisarSeInvalido(textnum2);
        }

        private void bmais_Click(object sender, EventArgs e)
        {
            double a, b;
            if (LerNumeros(out a, out b)) Mostrar(a + b);
        }

        private void bmenos_Click(object sender, EventArgs e)
        {
            double a, b;
            if (LerNumeros(out a, out b)) Mostrar(a - b);
        }

        private void bmult_Click(object sender, EventArgs e)
        {
            double a, b;
            if (LerNumeros(out a, out b)) Mostrar(a * b);
        }

        private void bdiv_Click(object sender, EventArgs e)
        {
            double a, b;
            if (!LerNumeros(out a, out b)) return;
            if (b == 0) // o zero só é proibido aqui; nas outras contas ele vale
            {
                MessageBox.Show("Não dá para dividir por zero!");
                textnum2.Focus();
                return;
            }
            Mostrar(a / b);
        }

        private void blimpar_Click(object sender, EventArgs e)
        {
            textnum1.Clear();
            textnum2.Clear();
            textresultado.Clear();
        }

        private void bsair_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Lê os campos na hora da conta: guardar em variável da classe fazia
        // a calculadora usar o número antigo depois de Limpar.
        private bool LerNumeros(out double a, out double b)
        {
            b = 0;
            return LerNumero(textnum1, "primeiro", out a) && LerNumero(textnum2, "segundo", out b);
        }

        private static bool LerNumero(TextBox campo, string qual, out double valor)
        {
            if (double.TryParse(campo.Text, out valor)) return true;
            MessageBox.Show("Digite o " + qual + " número!");
            campo.Focus();
            return false;
        }

        private static void AvisarSeInvalido(TextBox campo)
        {
            double valor;
            if (campo.Text != "" && !double.TryParse(campo.Text, out valor))
                MessageBox.Show("Por favor digite um número!");
        }

        private void Mostrar(double resultado)
        {
            textresultado.Text = resultado.ToString();
        }
    }
}
