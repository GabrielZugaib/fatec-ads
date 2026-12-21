using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PFerramenta
{
    public partial class frmsobre: Form
    {
        public frmsobre()
        {
            InitializeComponent();
        }

        private void btngabriel_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Gabriel Zugaib");
        }

        private void btnKaren_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Karen");
        }

        private void btnjulia_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Julia");
        }
    }
}
