using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Sql;
using System.Data.SqlClient;

namespace PFerramenta
{
    public partial class frmPrincipal : Form
    {
        public static SqlConnection conexao;
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void sAIRToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                conexao = new SqlConnection("Data Source=SEU_SERVIDOR;Initial Catalog=LP2;Persist Security Info=True;User ID=SEU_USUARIO;Password = SUA_SENHA");
                conexao.Open();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erro de banco de dados=  /" + ex.Message);


            }
            catch (Exception ex)
            {

                MessageBox.Show("Outros Erros= /" + ex.Message);
            }


        }

        private void cATEGORIASToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<frmCategoria>().Count() > 0)
            {
                Application.OpenForms["frmCategoria"].BringToFront();

            }
            else
            {
                frmCategoria frmCategoria = new frmCategoria();
                frmCategoria.MdiParent = this;
                frmCategoria.WindowState = FormWindowState.Maximized;
                frmCategoria.Show();
            }
        }

        private void fABRICANTESToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (Application.OpenForms.OfType<frmFabricante>().Count() > 0)
            {
                Application.OpenForms["frmFabricante"].BringToFront();

            }
            else
            {
                frmFabricante frmFabricante = new frmFabricante();
                frmFabricante.MdiParent = this;
                frmFabricante.WindowState = FormWindowState.Maximized;
                frmFabricante.Show();
            }
        }

        private void fERRAMENTASToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<frmFerramenta>().Count() > 0)
            {
                Application.OpenForms["frmFerramenta"].BringToFront();

            }
            else
            {
                frmFerramenta frmFerramenta = new frmFerramenta();
                frmFerramenta.MdiParent = this;
                frmFerramenta.WindowState = FormWindowState.Maximized;
                frmFerramenta.Show();

            }
        }

        private void iNTEGRANTESToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<frmsobre>().Count() > 0)
            {
                Application.OpenForms["frmsobre"].BringToFront();

            }
            else
            {
                frmsobre frmsobre = new frmsobre();
                frmsobre.MdiParent = this;
                frmsobre.WindowState = FormWindowState.Maximized;
                frmsobre .Show();

            }

        }
    }
}
