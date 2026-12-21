using System;
using System.Windows.Forms;

namespace PClasses
{
    public partial class formmensalista : Form
    {
        public formmensalista()
        {
            InitializeComponent();
        }

        // Cria com o construtor vazio e preenche pelas propriedades.
        private void btnInstMensal_Click(object sender, EventArgs e)
        {
            int matricula;
            double salario;
            DateTime entrada;
            if (!LerCampos(out matricula, out salario, out entrada)) return;

            Mensalista mensalista = new Mensalista();
            mensalista.Matricula = matricula;
            mensalista.NomeEmpregado = txtnome.Text;
            mensalista.DataEntradaEmpresa = entrada;
            mensalista.SalarioMensal = salario;
            MessageBox.Show(mensalista.ToString());
        }

        // Cria já preenchido, pelo construtor com parâmetros.
        private void btnIntMensalPara_Click(object sender, EventArgs e)
        {
            int matricula;
            double salario;
            DateTime entrada;
            if (!LerCampos(out matricula, out salario, out entrada)) return;

            Mensalista mensalista = new Mensalista(matricula, txtnome.Text, entrada, salario);
            MessageBox.Show(mensalista + "\nEmpresa: " + Empregado.Empresa);
        }

        private bool LerCampos(out int matricula, out double salario, out DateTime entrada)
        {
            salario = 0;
            entrada = DateTime.MinValue;
            return Leitura.Inteiro(txtmatricula, "Matrícula", out matricula) &&
                   Leitura.Numero(txtsalario, "Salário", out salario) &&
                   Leitura.Data(txtdataentrada, "Data de entrada", out entrada);
        }
    }
}
