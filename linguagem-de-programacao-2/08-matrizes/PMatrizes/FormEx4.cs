using System;
using System.Windows.Forms;

namespace PMatrizes
{
    /// <summary>Tamanho de 10 nomes, sem contar os espaços.</summary>
    public partial class FormEx4 : Form
    {
        public FormEx4()
        {
            InitializeComponent();
        }

        private void btnNomes_Click(object sender, EventArgs e)
        {
            listboxNomes.Items.Clear();
            for (int i = 0; i < 10; i++)
            {
                string nome = Entrada.Texto("Digite o nome " + (i + 1) + " de 10", "Entrada de dados");
                if (nome == null) return;
                listboxNomes.Items.Add("Nome " + nome + ", tamanho " + nome.Replace(" ", "").Length);
            }
        }
    }
}
