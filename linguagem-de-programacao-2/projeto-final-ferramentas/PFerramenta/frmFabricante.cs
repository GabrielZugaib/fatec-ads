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
    public partial class frmFabricante : Form
    {

        private BindingSource bnFabricante = new BindingSource();
        private bool bInclusao = false;
        private DataSet dsFabricante = new DataSet();

        public frmFabricante()
        {
            InitializeComponent();
        }

        private void frmFabricante_Load(object sender, EventArgs e)
        {

            try
            {
                Fabricante RegCat = new Fabricante();
                dsFabricante.Tables.Add(RegCat.Listar());
                bnFabricante.DataSource = dsFabricante.Tables["FABRICANTE"];
                dgvFabricante.DataSource = bnFabricante;
                bnvFabricante.BindingSource = bnFabricante;

                txtId.DataBindings.Add("TEXT", bnFabricante, "id");
                txtNome.DataBindings.Add("TEXT", bnFabricante, "NOMEFANTASIA");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnNovoRegistro_Click(object sender, EventArgs e)
        {
            if (tbFabricante.SelectedIndex == 0)
            {
                tbFabricante.SelectTab(1);
            }

            bnFabricante.AddNew();
            txtNome.Enabled = true;
            txtNome.Focus();
            btnSalvar.Enabled = true;
            btnAlterar.Enabled = false;
            btnNovoRegistro.Enabled = false;
            btnExcluir.Enabled = false;
            btnCancelar.Enabled = true;
            bInclusao = true;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (txtNome.Text == "" || (txtNome.Text.Replace(" ", "").Length < 5))
            {
                MessageBox.Show("Fabricante Inválida!");
            }
            else
            {
                Fabricante RegFab = new Fabricante();
                RegFab.IdFabricante = Convert.ToInt32(txtId.Text);
                RegFab.NomeFantasia  = txtNome.Text;
                if (bInclusao)
                {
                    if (RegFab.Salvar() > 0)
                    {
                        MessageBox.Show("Fabricante adicionada com sucesso!");

                        txtId.Enabled = false;
                        txtNome.Enabled = false;
                        btnSalvar.Enabled = false;
                        btnAlterar.Enabled = true;
                        btnNovoRegistro.Enabled = true;
                        btnExcluir.Enabled = true;
                        btnCancelar.Enabled = false;
                        bInclusao = false;

                        dsFabricante.Tables.Clear();
                        dsFabricante.Tables.Add(RegFab.Listar());
                        bnFabricante.DataSource = dsFabricante.Tables["Fabricante"];

                    }
                    else
                    {
                        MessageBox.Show("Erro ao gravar Fabricante!");
                    }

                }
                else
                {
                    if (RegFab.Alterar() > 0)
                    {
                        MessageBox.Show("Fabricante adicionada com sucesso!");

                        txtId.Enabled = false;
                        txtNome.Enabled = false;
                        btnSalvar.Enabled = false;
                        btnAlterar.Enabled = true;
                        btnNovoRegistro.Enabled = true;
                        btnExcluir.Enabled = true;
                        btnCancelar.Enabled = false;

                        dsFabricante.Tables.Clear();
                        dsFabricante.Tables.Add(RegFab.Listar());
                        bnFabricante.DataSource = dsFabricante.Tables["Fabricante"];

                    }
                    else
                    {
                        MessageBox.Show("Erro ao alterar Fabricante!");
                    }

                }
            }
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            if (tbFabricante.SelectedIndex == 0)
            {
                tbFabricante.SelectTab(1);
            }
            
            txtNome.Enabled = true;
            txtNome.Focus();
            btnSalvar.Enabled = true;
            btnAlterar.Enabled = false;
            btnNovoRegistro.Enabled = false;
            btnExcluir.Enabled = false;
            btnCancelar.Enabled = true;
            bInclusao = false;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            bnFabricante.CancelEdit();
            txtNome.Enabled = false;
            btnSalvar.Enabled = false;
            btnAlterar.Enabled = true;
            btnNovoRegistro.Enabled = true;
            btnExcluir.Enabled = true;
            btnCancelar.Enabled = false;
            bInclusao = false;
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (tbFabricante.SelectedIndex == 0)

            {
                tbFabricante.SelectTab(1);

            }

            if (MessageBox.Show("Confima exclusão?", "Yes or No", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {

                Fabricante RegCat = new Fabricante();
                RegCat.IdFabricante = Convert.ToInt16(txtId.Text);

                if (RegCat.Excluir() > 0)
                {
                    MessageBox.Show("Fabricante excluída com sucesso!");

                    Fabricante R = new Fabricante();
                    dsFabricante.Tables.Clear();
                    dsFabricante.Tables.Add(R.Listar());
                    bnFabricante.DataSource = dsFabricante.Tables["Fabricante"];
                }
                else
                {
                    MessageBox.Show("Erro ao excluir Fabricante!");
                }
            }

        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void bnvFabricante_RefreshItems(object sender, EventArgs e)
        {

        }
    }
}
