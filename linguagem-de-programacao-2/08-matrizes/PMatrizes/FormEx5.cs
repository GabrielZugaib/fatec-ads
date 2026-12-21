using System;
using System.Windows.Forms;

namespace PMatrizes
{
    /// <summary>Corrige a prova de 3 alunos com 10 questões de A a E.</summary>
    public partial class FormEx5 : Form
    {
        private const string Gabarito = "ABCDEABCDE";
        private const int Alunos = 3;

        public FormEx5()
        {
            InitializeComponent();
        }

        private void btnVerificarNotas_Click(object sender, EventArgs e)
        {
            listboxNotas.Items.Clear();
            char[,] respostas = new char[Alunos, Gabarito.Length];
            for (int i = 0; i < Alunos; i++)
            {
                int acertos = 0;
                for (int j = 0; j < Gabarito.Length; j++)
                {
                    if (!LerResposta(i + 1, j + 1, out respostas[i, j])) return;
                    if (respostas[i, j] == Gabarito[j]) acertos++;
                }
                listboxNotas.Items.Add("Aluno " + (i + 1) + ": " + acertos + " acertos");
            }
        }

        private static bool LerResposta(int aluno, int questao, out char resposta)
        {
            resposta = ' ';
            while (true)
            {
                string texto = Entrada.Texto("Aluno " + aluno + ", questão " + questao + ":", "Entrada de resposta");
                if (texto == null) return false;
                texto = texto.ToUpperInvariant();
                if (texto.Length == 1 && "ABCDE".Contains(texto))
                {
                    resposta = texto[0];
                    return true;
                }
                MessageBox.Show("Resposta inválida! Deve ser A, B, C, D ou E.");
            }
        }
    }
}
