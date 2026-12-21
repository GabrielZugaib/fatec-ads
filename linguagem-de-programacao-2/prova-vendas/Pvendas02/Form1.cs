using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace Pvendas02
{
    /// <summary>Lê as vendas de 2 meses por 4 semanas e mostra os totais.</summary>
    public partial class Form1 : Form
    {
        private const int Meses = 2, Semanas = 4;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnverificar_Click(object sender, EventArgs e)
        {
            double[,] valores = new double[Meses, Semanas];
            for (int i = 0; i < Meses; i++)
                for (int j = 0; j < Semanas; j++)
                    if (!LerValor(i + 1, j + 1, out valores[i, j])) return; // Cancelar sai da leitura

            listboxtotal.Items.Clear();
            double totalGeral = 0;
            for (int i = 0; i < Meses; i++)
            {
                double totalMes = 0; // tem de nascer dentro do laço: foi este o erro da prova
                for (int j = 0; j < Semanas; j++)
                {
                    listboxtotal.Items.Add("Mês " + (i + 1) + " - Semana " + (j + 1) + ": " + valores[i, j].ToString("N2"));
                    totalMes += valores[i, j];
                }
                listboxtotal.Items.Add(">> Total Mês: " + totalMes.ToString("N2"));
                listboxtotal.Items.Add("----------------------");
                totalGeral += totalMes;
            }
            listboxtotal.Items.Add(">> Total Geral: " + totalGeral.ToString("N2"));
        }

        private static bool LerValor(int mes, int semana, out double valor)
        {
            while (true)
            {
                string texto = Interaction.InputBox("Digite o valor do mês " + mes + " - Semana " + semana + ":");
                if (texto == "") { valor = 0; return false; }
                if (double.TryParse(texto, out valor) && valor >= 0) return true;
                MessageBox.Show("Valor inválido: digite um número maior ou igual a zero!");
            }
        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            listboxtotal.Items.Clear();
        }

        private void btnfechar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
