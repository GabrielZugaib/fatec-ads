using System;
using System.Windows.Forms;

namespace Atividade7
{
    /// <summary>Exercício 4: salário bruto com adicional por produção.</summary>
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void btnsalariobruto_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtmatricula.Text) || string.IsNullOrWhiteSpace(txtnome.Text))
            {
                MessageBox.Show("Digite informações em todos os campos!");
                return;
            }

            double producao, salario, gratificacao;
            if (!Ler(txtproducao, "produção", out producao) ||
                !Ler(txtsalario, "salário", out salario) ||
                !Ler(txtgratificacao, "gratificação", out gratificacao)) return; // antes avisava e calculava mesmo assim

            double bruto = FolhaProducao.SalarioBruto(salario, producao, gratificacao);
            MessageBox.Show("O salário bruto final é: " + bruto.ToString("C2"));
        }

        private static bool Ler(TextBox campo, string nome, out double valor)
        {
            if (double.TryParse(campo.Text, out valor) && valor >= 0) return true;
            MessageBox.Show("Digite um valor de " + nome + " válido!");
            campo.Focus();
            return false;
        }
    }
}
