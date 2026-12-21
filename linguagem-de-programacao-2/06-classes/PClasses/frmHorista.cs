using System;
using System.Windows.Forms;

namespace PClasses
{
    public partial class frmHorista : Form
    {
        public frmHorista()
        {
            InitializeComponent();
        }

        private void btnInstMensal_Click(object sender, EventArgs e)
        {
            int matricula, faltas;
            double salarioHora, horas;
            DateTime entrada;
            if (!Leitura.Inteiro(txtmatricula, "Matrícula", out matricula) ||
                !Leitura.Numero(txtsalario, "Salário por hora", out salarioHora) ||
                !Leitura.Numero(txthora, "Número de horas", out horas) ||
                !Leitura.Data(txtdataentrada, "Data de entrada", out entrada) ||
                !Leitura.Inteiro(txtfalta, "Dias de falta", out faltas)) return;

            Horista horista = new Horista
            {
                Matricula = matricula,
                NomeEmpregado = txtnome.Text,
                DataEntradaEmpresa = entrada,
                SalarioHora = salarioHora,
                NumeroHora = horas, // faltava esta linha: o salário saía sempre 0
                DiasFalta = faltas
            };
            MessageBox.Show(horista.ToString());
        }
    }
}
