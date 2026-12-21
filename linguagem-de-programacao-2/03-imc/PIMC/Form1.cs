using System;
using System.Windows.Forms;

namespace PIMC
{
    public partial class IMC : Form
    {
        public IMC()
        {
            InitializeComponent();
        }

        private void mskbx1_Validated(object sender, EventArgs e)
        {
            double peso;
            if (Preenchido(mskbx1) && !Ler(mskbx1, out peso))
                MessageBox.Show("Digite um peso válido!");
        }

        private void mskbx2_Validated(object sender, EventArgs e)
        {
            double altura;
            if (Preenchido(mskbx2) && !Ler(mskbx2, out altura))
                MessageBox.Show("Digite uma altura válida!");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double peso, altura;
            if (!Ler(mskbx1, out peso))
            {
                MessageBox.Show("Digite um peso válido!");
                mskbx1.Focus();
                return;
            }
            if (!Ler(mskbx2, out altura))
            {
                MessageBox.Show("Digite uma altura válida!");
                mskbx2.Focus();
                return;
            }

            double imc = CalculadoraImc.Calcular(peso, altura);
            txtboximc.Text = imc.ToString("N1");
            MessageBox.Show("Classificação: " + CalculadoraImc.Classificar(imc));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            mskbx1.Clear();
            mskbx2.Clear();
            txtboximc.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        private static bool Preenchido(MaskedTextBox campo)
        {
            return campo.MaskedTextProvider.AssignedEditPositionCount > 0;
        }

        // A máscara devolve espaço nas posições vazias ("75 ,00"), por isso o Replace.
        private static bool Ler(MaskedTextBox campo, out double valor)
        {
            return double.TryParse(campo.Text.Replace(" ", ""), out valor) && valor > 0;
        }
    }
}
