using AssistenciaTec.Model;
using AssistenciaTec.Repository;

namespace AssistenciaTec.View
{
    public partial class FrmTecnico : Form
    {
        private List<Tecnico> tecnicos = new List<Tecnico>();

        public FrmTecnico()
        {
            InitializeComponent();
            DesabilitarBotoesCancelarSalvar();
            CarregarGridTecnicos();
        }

        private void CarregarGridTecnicos()
        {
            TecnicoRepository tecnicoRepository = new TecnicoRepository();

            tecnicos = tecnicoRepository.ListarTodos();

            DatagridViewTecnicos.Columns.Clear();
            DatagridViewTecnicos.AutoGenerateColumns = false;

            DataGridViewTextBoxColumn colunaId = new DataGridViewTextBoxColumn();
            colunaId.DataPropertyName = "Id";
            colunaId.HeaderText = "Código";
            colunaId.Width = 80;
            DatagridViewTecnicos.Columns.Add(colunaId);

            DataGridViewTextBoxColumn colunaNome = new DataGridViewTextBoxColumn();
            colunaNome.DataPropertyName = "Nome";
            colunaNome.HeaderText = "Nome do técnico";
            colunaNome.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            DatagridViewTecnicos.Columns.Add(colunaNome);

            DatagridViewTecnicos.DataSource = tecnicos;
        }

        private void CarregarGridTecnicos(string nome)
        {
            TecnicoRepository tecnicoRepository = new TecnicoRepository();

            tecnicos = tecnicoRepository.ListarPorNome(nome);

            DatagridViewTecnicos.Columns.Clear();
            DatagridViewTecnicos.AutoGenerateColumns = false;

            DataGridViewTextBoxColumn colunaId = new DataGridViewTextBoxColumn();
            colunaId.DataPropertyName = "Id";
            colunaId.HeaderText = "Código";
            colunaId.Width = 80;
            DatagridViewTecnicos.Columns.Add(colunaId);

            DataGridViewTextBoxColumn colunaNome = new DataGridViewTextBoxColumn();
            colunaNome.DataPropertyName = "Nome";
            colunaNome.HeaderText = "Nome do técnico";
            colunaNome.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            DatagridViewTecnicos.Columns.Add(colunaNome);

            DatagridViewTecnicos.DataSource = tecnicos;
        }

        private void DesabilitarBotoesCancelarSalvar()
        {
            toolStripButtonNovo.Enabled = true;
            toolStripButtonEditar.Enabled = true;
            toolStripButtonExcluir.Enabled = true;
            toolStripButtonSalvar.Enabled = false;
            toolStripButtonCancelar.Enabled = false;
            GroupBoxDadosTecnico.Enabled = false;
        }

        private void HabilitarBotoesCancelarSalvar()
        {
            toolStripButtonNovo.Enabled = false;
            toolStripButtonEditar.Enabled = false;
            toolStripButtonExcluir.Enabled = false;
            toolStripButtonSalvar.Enabled = true;
            toolStripButtonCancelar.Enabled = true;
            GroupBoxDadosTecnico.Enabled = true;
        }

        private void toolStripButtonNovo_Click(object sender, EventArgs e)
        {
            HabilitarBotoesCancelarSalvar();
            LimparCampos();
        }

        private void LimparCampos()
        {
            TxtNome.Clear();
            TxtEmail.Clear();
            TxtEspecialidade.Clear();
            TxtTelefone.Clear();
            TxtEndereco.Clear();
            LabelId.Text = "";
        }

        private void toolStripButtonEditar_Click(object sender, EventArgs e)
        {
            HabilitarBotoesCancelarSalvar();
        }

        private void toolStripButtonCancelar_Click(object sender, EventArgs e)
        {
            DesabilitarBotoesCancelarSalvar();
        }

        private void toolStripButtonSalvar_Click(object sender, EventArgs e)
        {
            Tecnico tecnico = new Tecnico();

            errorProvider1.Clear();
            limparControlesPreenchidos();

            try
            {
                tecnico.Nome = TxtNome.Text;
                tecnico.Email = TxtEmail.Text;
                tecnico.Telefone = TxtTelefone.Text;
                tecnico.Especialidade = TxtEspecialidade.Text;
                tecnico.Endereco = TxtEndereco.Text;
            }
            catch (ArgumentException erro)
            {
                if (erro.ParamName == "Nome")
                {
                    errorProvider1.SetError(TxtNome, "Este campo é obrigatório");
                    TxtNome.BackColor = Color.Yellow;
                    LblErroNome.Visible = true;
                }
                else if (erro.ParamName == "Especialidade")
                {
                    errorProvider1.SetError(TxtEspecialidade, "Este campo é obrigatório");
                    TxtEspecialidade.BackColor = Color.Yellow;
                    LblErroEspecialidade.Visible = true;
                }
                else if (erro.ParamName == "Email")
                {
                    errorProvider1.SetError(TxtEmail, "Este campo é obrigatório ou inválido");
                    TxtEmail.BackColor = Color.Yellow;
                    LblErroEmail.Visible = true;
                }
                else if (erro.ParamName == "Telefone")
                {
                    errorProvider1.SetError(TxtTelefone, "Este campo é obrigatório ou inválido");
                    TxtTelefone.BackColor = Color.Yellow;
                    LblErroTelefone.Visible = true;
                }
                else if (erro.ParamName == "Endereco")
                {
                    errorProvider1.SetError(
                        TxtEndereco,
                        "Este campo é obrigatório"
                    );

                    TxtEndereco.BackColor = Color.Yellow;
                    LblErroEndereco.Visible = true;
                }


                return;
            }

            TecnicoRepository tecnicoRepository = new TecnicoRepository();

            if (LabelId.Text == String.Empty)
            {
                var tecnicoId = tecnicoRepository.Salvar(tecnico);

                LabelId.Text = tecnicoId.ToString();

                MessageBox.Show(
                    "Técnico cadastrado com sucesso!",
                    "Cadastro de técnico",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            else
            {
                tecnico.Id = int.Parse(LabelId.Text);

                tecnicoRepository.Atualizar(tecnico);

                MessageBox.Show(
                    "Técnico atualizado com sucesso!",
                    "Atualização de técnico",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }

            DesabilitarBotoesCancelarSalvar();
            CarregarGridTecnicos();
        }

        private void limparControlesPreenchidos()
        {
            TxtNome.BackColor = Color.White;
            TxtEmail.BackColor = Color.White;
            TxtTelefone.BackColor = Color.White;
            TxtEspecialidade.BackColor = Color.White;
            TxtEndereco.BackColor = Color.White;

            LblErroNome.Visible = false;
            LblErroEmail.Visible = false;
            LblErroTelefone.Visible = false;
            LblErroEspecialidade.Visible = false;
            LblErroEndereco.Visible = false;
        }

        private void DatagridViewTecnicos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ExibirDetalhesDoTecnico(e);
        }

        private void DatagridViewTecnicos_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            ExibirDetalhesDoTecnico(e);
        }

        private void ExibirDetalhesDoTecnico(DataGridViewCellEventArgs e)
        {
            var linha = e.RowIndex;

            if (linha == -1)
                linha = 0;

            var linhaSelecionada = DatagridViewTecnicos.Rows[linha];

            var tecnicoSelecionado = linhaSelecionada.DataBoundItem as Tecnico;

            if (tecnicoSelecionado == null)
                return;

            LabelId.Text = tecnicoSelecionado.Id.ToString();
            TxtNome.Text = tecnicoSelecionado.Nome;
            TxtEmail.Text = tecnicoSelecionado.Email;
            TxtTelefone.Text = tecnicoSelecionado.Telefone;
            TxtEspecialidade.Text = tecnicoSelecionado.Especialidade;
            TxtEndereco.Text = tecnicoSelecionado.Endereco;
        }

        private void toolStripButtonExcluir_Click(object sender, EventArgs e)
        {
            var resposta = MessageBox.Show(
                "Confirma a exclusão do técnico selecionado?",
                "Exclusão de técnico",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resposta == DialogResult.Yes)
            {
                var tecnicoRepository = new TecnicoRepository();

                var idSelecionado = int.Parse(LabelId.Text);

                var excluidos = tecnicoRepository.Excluir(idSelecionado);

                if (excluidos > 0)
                {
                    MessageBox.Show(
                        "Técnico excluído com sucesso!",
                        "Exclusão de técnico",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    CarregarGridTecnicos();
                }
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CarregarGridTecnicos(TxtBuscarPorNome.Text);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}