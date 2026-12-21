using System;
using System.Data;
using System.Windows.Forms;

namespace PFerramenta
{
    public partial class frmFabricante : Form
    {
        private readonly BindingSource bnFabricante = new BindingSource();
        private bool incluindo;

        public frmFabricante()
        {
            InitializeComponent();
        }

        private void frmFabricante_Load(object sender, EventArgs e)
        {
            Tentar(delegate
            {
                Recarregar();
                dgvFabricante.DataSource = bnFabricante;
                bnvFabricante.BindingSource = bnFabricante;
                txtId.DataBindings.Add("Text", bnFabricante, "id");
                txtNome.DataBindings.Add("Text", bnFabricante, "nomefantasia");
            });
        }

        private void btnNovoRegistro_Click(object sender, EventArgs e)
        {
            tbFabricante.SelectTab(1);
            bnFabricante.AddNew();
            Editar(true);
            incluindo = true;
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            if (bnFabricante.Current == null) return;
            tbFabricante.SelectTab(1);
            Editar(true);
            incluindo = false;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            string texto = txtNome.Text.Trim();
            if (texto.Length < 2)
            {
                MessageBox.Show("Fabricante inválido: use pelo menos 2 letras.");
                txtNome.Focus();
                return;
            }

            Tentar(delegate
            {
                Fabricante registro = new Fabricante { NomeFantasia = texto };
                bool gravou;
                if (incluindo)
                {
                    gravou = registro.Salvar() > 0;
                }
                else
                {
                    registro.IdFabricante = IdAtual();
                    gravou = registro.Alterar() > 0;
                }

                MessageBox.Show(!gravou ? "Erro ao gravar!" : incluindo ? "Fabricante adicionado com sucesso!" : "Fabricante alterado com sucesso!");
                if (!gravou) return;
                Editar(false);
                Recarregar();
            });
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            bnFabricante.CancelEdit();
            Editar(false);
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (bnFabricante.Current == null) return;
            tbFabricante.SelectTab(1);
            if (MessageBox.Show("Confirma a exclusão?", "Excluir", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            Tentar(delegate
            {
                Fabricante registro = new Fabricante { IdFabricante = IdAtual() };
                MessageBox.Show(registro.Excluir() > 0 ? "Fabricante excluído com sucesso!" : "Erro ao excluir!");
                Recarregar();
            });
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private int IdAtual()
        {
            return Convert.ToInt32(((DataRowView)bnFabricante.Current)["id"]);
        }

        private void Recarregar()
        {
            bnFabricante.DataSource = new Fabricante().Listar();
        }

        // Liga e desliga os campos num lugar só; antes o bloco se repetia em cada botão e um deles ficou para trás.
        private void Editar(bool ligado)
        {
            txtNome.Enabled = ligado;
            btnSalvar.Enabled = ligado;
            btnCancelar.Enabled = ligado;
            btnNovoRegistro.Enabled = !ligado;
            btnAlterar.Enabled = !ligado;
            btnExcluir.Enabled = !ligado;
            dgvFabricante.Enabled = !ligado;
            bnvFabricante.Enabled = !ligado; // trocar de linha no meio da edição gravaria no registro errado
            if (ligado) txtNome.Focus();
        }

        private static void Tentar(Action acao)
        {
            try
            {
                acao();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Banco.Explicar(ex));
            }
        }
    }
}
