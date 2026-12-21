using System;
using System.Linq;
using System.Windows.Forms;

namespace PFerramenta
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        // Testa o banco na abertura, para o aviso aparecer uma vez só e com a causa.
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                new Categoria().Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Banco.Explicar(ex), "Banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void cATEGORIASToolStripMenuItem_Click(object sender, EventArgs e) { AbrirFilho<frmCategoria>(); }
        private void fABRICANTESToolStripMenuItem_Click(object sender, EventArgs e) { AbrirFilho<frmFabricante>(); }
        private void fERRAMENTASToolStripMenuItem_Click(object sender, EventArgs e) { AbrirFilho<frmFerramenta>(); }
        private void iNTEGRANTESToolStripMenuItem_Click(object sender, EventArgs e) { AbrirFilho<frmsobre>(); }

        private void sAIRToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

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
