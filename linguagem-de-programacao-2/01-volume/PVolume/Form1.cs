using System;
using System.Windows.Forms;

namespace PVolume
{
    /// <summary>Volume do cilindro: PI * raio² * altura.</summary>
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtRaio_Validated(object sender, EventArgs e)
        {
            AvisarSeInvalido(txtRaio, "Raio");
        }

        private void txtAltura_Validated(object sender, EventArgs e)
        {
            AvisarSeInvalido(txtAltura, "Altura");
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double raio, altura;
            if (!LerPositivo(txtRaio, out raio))
            {
                MessageBox.Show("Raio inválido");
                txtRaio.Focus();
            }
            else if (!LerPositivo(txtAltura, out altura))
            {
                MessageBox.Show("Altura inválida");
                txtAltura.Focus();
            }
            else
            {
                double volume = Math.PI * Math.Pow(raio, 2) * altura;
                txtVolume.Text = volume.ToString("N2");
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtRaio.Clear();
            txtAltura.Clear();
            txtVolume.Clear();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private static bool LerPositivo(TextBox campo, out double valor)
        {
            return double.TryParse(campo.Text, out valor) && valor > 0;
        }

        // Campo vazio não avisa: senão o usuário leva a mensagem só por clicar em Limpar ou Sair.
        private static void AvisarSeInvalido(TextBox campo, string nome)
        {
            double valor;
            if (campo.Text != "" && !LerPositivo(campo, out valor))
                MessageBox.Show(nome + " deve ser maior que 0");
        }
    }
}
