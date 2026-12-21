using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<FrmExercício2>().Count() > 0)
            {
                Application.OpenForms["FrmExercício2"].BringToFront();
            }
            else
            {
                FrmExercício2 frm2 = new FrmExercício2();
                frm2.MdiParent = this;
                frm2.WindowState = FormWindowState.Maximized;
                frm2.Show();
            }
        }

        private void exercício3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<FrmExercicio3>().Count() > 0)
            {
                Application.OpenForms["FrmExercício3"].BringToFront();
            }
            else
            {
                FrmExercicio3 frm3 = new FrmExercicio3();
                frm3.MdiParent = this;
                frm3.WindowState = FormWindowState.Maximized;
                frm3.Show();
            }
        }

        private void exercício4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<FrmExercicio4>().Count() > 0)
            {
                Application.OpenForms["FrmExercício4"].BringToFront();
            }
            else
            {
                FrmExercicio4 frm4 = new FrmExercicio4();
                frm4.MdiParent = this;
                frm4.WindowState = FormWindowState.Maximized;
                frm4.Show();
            }
        }

        private void exercício5ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<FrmExercicio5>().Count() > 0)
            {
                Application.OpenForms["FrmExercício5"].BringToFront();
            }
            else
            {
                FrmExercicio5 frm5 = new FrmExercicio5();
                frm5.MdiParent = this;
                frm5.WindowState = FormWindowState.Maximized;
                frm5.Show();
            }
        }
    }
}
