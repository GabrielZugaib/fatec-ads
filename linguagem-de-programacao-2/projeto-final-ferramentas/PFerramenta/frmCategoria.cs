using System;
using System.Data;
using System.Windows.Forms;

namespace PFerramenta
{
    public partial class frmCategoria : Form
    {
        private readonly BindingSource bnCategoria = new BindingSource();
        private bool incluindo;

        public frmCategoria()
        {
            InitializeComponent();
        }

        private void frmCategoria_Load(object sender, EventArgs e)
        {
            Tentar(delegate
            {
                Recarregar();
                dgvCategoria.DataSource = bnCategoria;
                bnvCategoria.BindingSource = bnCategoria;
                txtId.DataBindings.Add("Text", bnCategoria, "id");
                txtDescricao.DataBindings.Add("Text", bnCategoria, "descricao");
            });
        }

        private void btnNovoRegistro_Click(object sender, EventArgs e)
        {
            tbCategoria.SelectTab(1);
            bnCategoria.AddNew();
            Editar(true);
            incluindo = true;
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            if (bnCategoria.Current == null) return;
            tbCategoria.SelectTab(1);
            Editar(true);
            incluindo = false;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            string texto = txtDescricao.Text.Trim();
            if (texto.Length < 5)
            {
                MessageBox.Show("Categoria inválida: use pelo menos 5 letras.");
                txtDescricao.Focus();
                return;
            }

            Tentar(delegate
            {
                Categoria registro = new Categoria { Descricao = texto };
                bool gravou;
                if (incluindo)
                {
                    gravou = registro.Salvar() > 0;
                }
                else
                {
                    registro.IdCategoria = IdAtual();
                    gravou = registro.Alterar() > 0;
                }

                MessageBox.Show(!gravou ? "Erro ao gravar!" : incluindo ? "Categoria adicionada com sucesso!" : "Categoria alterada com sucesso!");
                if (!gravou) return;
                Editar(false);
                Recarregar();
            });
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            bnCategoria.CancelEdit();
            Editar(false);
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (bnCategoria.Current == null) return;
            tbCategoria.SelectTab(1);
            if (MessageBox.Show("Confirma a exclusão?", "Excluir", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            Tentar(delegate
            {
                Categoria registro = new Categoria { IdCategoria = IdAtual() };
                MessageBox.Show(registro.Excluir() > 0 ? "Categoria excluída com sucesso!" : "Erro ao excluir!");
                Recarregar();
            });
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private int IdAtual()
        {
            return Convert.ToInt32(((DataRowView)bnCategoria.Current)["id"]);
        }

        private void Recarregar()
        {
            bnCategoria.DataSource = new Categoria().Listar();
        }

        // Liga e desliga os campos num lugar só; antes o bloco se repetia em cada botão e um deles ficou para trás.
        private void Editar(bool ligado)
        {
            txtDescricao.Enabled = ligado;
            btnSalvar.Enabled = ligado;
            btnCancelar.Enabled = ligado;
            btnNovoRegistro.Enabled = !ligado;
            btnAlterar.Enabled = !ligado;
            btnExcluir.Enabled = !ligado;
            dgvCategoria.Enabled = !ligado;
            bnvCategoria.Enabled = !ligado; // trocar de linha no meio da edição gravaria no registro errado
            if (ligado) txtDescricao.Focus();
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
