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
    public partial class FrmExercício2 : Form
    {
        public FrmExercício2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (String.Compare(txtPalavra1.Text, txtPalavra2.Text) == 0)
                MessageBox.Show("São iguais!");
            else
                MessageBox.Show("São Diferentes!");

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int meio = txtPalavra2.Text.Length / 2;

            string stgNova = txtPalavra2.Text.Substring(0, meio) + txtPalavra1.Text + txtPalavra2.Text.Substring(meio);
            txtPalavra2.Text = stgNova;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int meio = txtPalavra1.Text.Length / 2;

            string novaStg = txtPalavra1.Text.Insert(meio, "**");
            MessageBox.Show( novaStg);
        }
    }
}
