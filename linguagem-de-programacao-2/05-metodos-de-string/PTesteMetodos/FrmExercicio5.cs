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
    public partial class FrmExercicio5 : Form
    {
        public FrmExercicio5()
        {
            InitializeComponent();
        }
        private void btnSorteio_Click(object sender, EventArgs e)
        {
            int numero1;
            int numero2;

            if (!int.TryParse(txtNumero1.Text, out numero1))
                MessageBox.Show("Digite o primeiro número válido!");

            if (!int.TryParse(txtNumero2.Text, out numero2))
                MessageBox.Show("Digite o último número válido!");

            if (numero1 > numero2)
                MessageBox.Show("Primeiro número deve ser menor que último número!");

            Random ObjSorteio = new Random();
            int numeroSorteio = ObjSorteio.Next(numero1, numero2);
            MessageBox.Show(numeroSorteio.ToString());

        }
    }
}
