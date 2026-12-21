using System;
using System.Data;
using System.Windows.Forms;

namespace PFerramenta
{
    public partial class frmFerramenta : Form
    {
        private readonly BindingSource bnFerramenta = new BindingSource();
        private bool incluindo;

        public frmFerramenta()
        {
            InitializeComponent();
        }

        private void frmFerramenta_Load(object sender, EventArgs e)
        {
            Tentar(delegate
            {
                Recarregar();
                dgvFerramenta.DataSource = bnFerramenta;
                bnvFerramenta.BindingSource = bnFerramenta;

                cbxCategoria.DataSource = new Categoria().Listar();
                cbxCategoria.DisplayMember = "descricao";
                cbxCategoria.ValueMember = "id";
                cbxFabricante.DataSource = new Fabricante().Listar();
                cbxFabricante.DisplayMember = "nomefantasia";
                cbxFabricante.ValueMember = "id";

                txtIdFerramenta.DataBindings.Add("Text", bnFerramenta, "id");
                txtNome.DataBindings.Add("Text", bnFerramenta, "nome");
                cbxDistribuicao.DataBindings.Add("SelectedItem", bnFerramenta, "distribuicao");
                dtpCadastro.DataBindings.Add("Value", bnFerramenta, "dtcadastro", true);
                txtSiteOficial.DataBindings.Add("Text", bnFerramenta, "siteoficial");
                cbxCategoria.DataBindings.Add("SelectedValue", bnFerramenta, "idcategoria");
                cbxFabricante.DataBindings.Add("SelectedValue", bnFerramenta, "idfabricante");
            });
        }

        private void btnNovoRegistro_Click(object sender, EventArgs e)
        {
            if (cbxCategoria.Items.Count == 0 || cbxFabricante.Items.Count == 0)
            {
                MessageBox.Show("Cadastre antes pelo menos uma categoria e um fabricante.");
                return;
            }
            tbFerramenta.SelectTab(1);
            bnFerramenta.AddNew();
            Editar(true);
            cbxCategoria.SelectedIndex = 0;
            cbxFabricante.SelectedIndex = 0;
            cbxDistribuicao.SelectedIndex = 0;
            dtpCadastro.Value = DateTime.Today;
            incluindo = true;
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            if (bnFerramenta.Current == null) return;
            tbFerramenta.SelectTab(1);
            Editar(true);
            incluindo = false;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            string erro = Validar();
            if (erro != null)
            {
                MessageBox.Show(erro);
                return;
            }

            Tentar(delegate
            {
                Ferramenta registro = new Ferramenta
                {
                    Nome = txtNome.Text.Trim(),
                    Distribuicao = Convert.ToChar(cbxDistribuicao.SelectedItem),
                    DtCadastro = dtpCadastro.Value,
                    SiteOficial = txtSiteOficial.Text.Trim(),
                    IdCategoria = Convert.ToInt32(cbxCategoria.SelectedValue),
                    IdFabricante = Convert.ToInt32(cbxFabricante.SelectedValue)
                };

                bool gravou;
                if (incluindo)
                {
                    gravou = registro.Salvar() > 0;
                }
                else
                {
                    registro.IdFerramenta = IdAtual();
                    gravou = registro.Alterar() > 0;
                }

                MessageBox.Show(!gravou ? "Erro ao gravar!"
                    : incluindo ? "Ferramenta adicionada com sucesso!" : "Ferramenta alterada com sucesso!");
                if (!gravou) return;
                Editar(false); // na alteração isto faltava, e os botões ficavam travados
                Recarregar();
            });
        }

        private string Validar()
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text)) return "Nome inválido!";
            if (cbxDistribuicao.SelectedIndex == -1) return "Distribuição inválida!";
            if (txtSiteOficial.Text.Trim().Length < 8) return "Site oficial inválido!";
            // Só na inclusão: conferir também na alteração impedia editar qualquer ferramenta de ontem para trás.
            if (incluindo && dtpCadastro.Value.Date < DateTime.Today) return "Data inválida: não pode ser antes de hoje.";
            if (cbxCategoria.SelectedIndex == -1) return "Categoria inválida!";
            if (cbxFabricante.SelectedIndex == -1) return "Fabricante inválido!";
            return null;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            bnFerramenta.CancelEdit();
            Editar(false);
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (bnFerramenta.Current == null) return;
            tbFerramenta.SelectTab(1);
            if (MessageBox.Show("Confirma a exclusão?", "Excluir", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            Tentar(delegate
            {
                Ferramenta registro = new Ferramenta { IdFerramenta = IdAtual() };
                MessageBox.Show(registro.Excluir() > 0 ? "Ferramenta excluída com sucesso!" : "Erro ao excluir!");
                Recarregar();
            });
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private int IdAtual()
        {
            return Convert.ToInt32(((DataRowView)bnFerramenta.Current)["id"]);
        }

        private void Recarregar()
        {
            bnFerramenta.DataSource = new Ferramenta().Listar();
        }

        private void Editar(bool ligado)
        {
            txtNome.Enabled = ligado;
            txtSiteOficial.Enabled = ligado;
            cbxDistribuicao.Enabled = ligado;
            dtpCadastro.Enabled = ligado;
            cbxCategoria.Enabled = ligado;
            cbxFabricante.Enabled = ligado;
            btnSalvar.Enabled = ligado;
            btnCancelar.Enabled = ligado;
            btnNovoRegistro.Enabled = !ligado;
            btnAlterar.Enabled = !ligado;
            btnExcluir.Enabled = !ligado;
            dgvFerramenta.Enabled = !ligado;
            bnvFerramenta.Enabled = !ligado;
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
