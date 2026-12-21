using System;
using System.Windows.Forms;

namespace PTesteMetodos
{
    public partial class FrmExercicio3 : Form
    {
        public FrmExercicio3()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox2.Text = Frases.RemoverOcorrencias(textBox2.Text, textBox1.Text);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show(Frases.Inverter(textBox1.Text));
        }
    }
}
