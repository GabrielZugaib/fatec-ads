using System;
using System.Linq;
using System.Windows.Forms;

namespace Atividade7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void exercicio1ToolStripMenuItem_Click(object sender, EventArgs e) { AbrirFilho<Form2>(); }
        private void exercicio2ToolStripMenuItem_Click(object sender, EventArgs e) { AbrirFilho<Form3>(); }
        private void exercicio3ToolStripMenuItem_Click(object sender, EventArgs e) { AbrirFilho<Form4>(); }
        private void exercicio4ToolStripMenuItem_Click(object sender, EventArgs e) { AbrirFilho<Form5>(); }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Um método no lugar do mesmo bloco copiado 4 vezes: traz para a frente se já está aberto, senão cria.
        private void AbrirFilho<T>() where T : Form, new()
        {
            T aberto = MdiChildren.OfType<T>().FirstOrDefault();
            if (aberto != null)
            {
                aberto.Activate();
                return;
            }
            T novo = new T();
            novo.MdiParent = this;
            novo.WindowState = FormWindowState.Maximized;
            novo.Show();
        }
    }
}
