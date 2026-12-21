using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Atividade7
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void btnsalariobruto_Click(object sender, EventArgs e)
        {
           
            Double producao;
            Double salario, gratificacao, salarioBruto;

            if(string.IsNullOrEmpty(txtmatricula.Text) || string.IsNullOrEmpty(txtnome.Text))
            {
                MessageBox.Show("Digite informações em todos os campos!");
                return;
            }

            if (!Double.TryParse(txtproducao.Text, out producao))
            {
                MessageBox.Show("Digite valor de produção válido");
            }
            if (!Double.TryParse(txtsalario.Text, out salario))
            {
                MessageBox.Show("Digite valor de salário válido");
            }
            if (!Double.TryParse(txtgratificacao.Text, out gratificacao))
            {
                MessageBox.Show("Digite valor de gratificação válido");
            }

           
            int B = producao >= 100 ? 1 : 0;
            int C = producao >= 120 ? 1 : 0;
            int D = producao >= 150 ? 1 : 0;

           
            salarioBruto = salario + salario * ((0.05 * B) + 0.1 * C + 0.1 * D) + gratificacao;

         
            if (salarioBruto > 7000)
            {
                if (producao < 150 || gratificacao <= 0)
                {
                    salarioBruto = 7000;
                }
            }

            MessageBox.Show("O salário bruto final é: " + salarioBruto.ToString());
        }
    }
    
}
