using System;
using System.Linq;
using System.Windows.Forms;

namespace PTesteMetodos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void copiarCtrlCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("TECLOU CTRL + C");
        }

        private void colarCtrlVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("TECLOU CTRL + V");
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e) { AbrirFilho<FrmExercício2>(); }
        private void exercício3ToolStripMenuItem_Click(object sender, EventArgs e) { AbrirFilho<FrmExercicio3>(); }
        private void exercício4ToolStripMenuItem_Click(object sender, EventArgs e) { AbrirFilho<FrmExercicio4>(); }
        private void exercício5ToolStripMenuItem_Click(object sender, EventArgs e) { AbrirFilho<FrmExercicio5>(); }

        // Procura pelo tipo, não pelo nome em texto: OpenForms["FrmExercício3"] devolvia
        // null, porque a classe se chama FrmExercicio3, e o segundo clique derrubava o programa.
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
