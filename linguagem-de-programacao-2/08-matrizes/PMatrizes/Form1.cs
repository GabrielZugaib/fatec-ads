using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;

namespace PMatrizes
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Ex. 1: até 20 números, mostrados de trás para a frente.
        private void button1_Click(object sender, EventArgs e)
        {
            List<int> numeros = new List<int>();
            while (numeros.Count < 20)
            {
                int numero;
                string texto = Entrada.Texto("Digite o número " + (numeros.Count + 1) + " de 20", "Entrada de dados");
                if (texto == null) break; // Cancelar mostra só o que já foi digitado
                if (int.TryParse(texto, out numero)) numeros.Add(numero);
                else MessageBox.Show("Digite número válido!");
            }
            if (numeros.Count == 0) return;
            numeros.Reverse();
            MessageBox.Show(string.Join("\n", numeros), "REVERSO");
        }

        // Ex. 2: ArrayList com remoção pelo valor.
        private void btnex2_Click(object sender, EventArgs e)
        {
            ArrayList alunos = new ArrayList
            {
                "Ana", "André", "Beatriz", "Camila", "João",
                "Joana", "Otávio", "Marcelo", "Pedro", "Thais"
            };
            alunos.Remove("Otávio");
            MessageBox.Show(string.Join("\n", alunos.ToArray()), "Alunos");
        }

        // Ex. 3: matriz 20 x 3 com as notas e a média de cada aluno.
        private void btnex3_Click(object sender, EventArgs e)
        {
            const int Alunos = 20, Notas = 3;
            double[,] notas = new double[Alunos, Notas];
            string resumo = "";
            for (int i = 0; i < Alunos; i++)
            {
                double soma = 0;
                for (int j = 0; j < Notas; j++)
                {
                    if (!Entrada.Nota("Digite a " + (j + 1) + "ª nota do aluno " + (i + 1) + ".", out notas[i, j]))
                    {
                        if (resumo != "") MessageBox.Show(resumo, "Médias (incompleto)");
                        return;
                    }
                    soma += notas[i, j];
                }
                resumo += "Aluno " + (i + 1) + ": média " + (soma / Notas).ToString("N2") + "\n";
            }
            MessageBox.Show(resumo, "Médias");
        }

        private void btnex4_Click(object sender, EventArgs e)
        {
            new FormEx4().Show();
        }

        private void btnEx5_Click(object sender, EventArgs e)
        {
            new FormEx5().Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Close();
        }
    }
}
