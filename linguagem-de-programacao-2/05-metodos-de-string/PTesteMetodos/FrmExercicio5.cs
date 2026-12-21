using System;
using System.Windows.Forms;

namespace PTesteMetodos
{
    public partial class FrmExercicio5 : Form
    {
        private readonly Random sorteio = new Random(); // um só: criar a cada clique repete o número

        public FrmExercicio5()
        {
            InitializeComponent();
        }

        private void btnSorteio_Click(object sender, EventArgs e)
        {
            int primeiro, ultimo;
            if (!int.TryParse(txtNumero1.Text, out primeiro))
                MessageBox.Show("Digite um primeiro número válido!");
            else if (!int.TryParse(txtNumero2.Text, out ultimo))
                MessageBox.Show("Digite um último número válido!");
            else if (primeiro > ultimo)
                MessageBox.Show("O primeiro número deve ser menor que o último!");
            else
                MessageBox.Show(Frases.Sortear(sorteio, primeiro, ultimo).ToString());
        }
    }
}
