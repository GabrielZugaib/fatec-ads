using System;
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
            bool iguais = string.Equals(txtPalavra1.Text, txtPalavra2.Text, StringComparison.Ordinal);
            MessageBox.Show(iguais ? "São iguais!" : "São diferentes!");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtPalavra2.Text = Frases.InserirNoMeio(txtPalavra2.Text, txtPalavra1.Text);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show(Frases.InserirNoMeio(txtPalavra1.Text, "**"));
        }
    }
}
