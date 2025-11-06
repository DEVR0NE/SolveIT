using SistemaLogin.Data; // <-- IMPORTANTE
using SistemaLogin.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting; // (Necessário se o designer ainda referenciar)

namespace SistemaLogin
{
    public partial class TelaPrincipal : Form
    {
        // Variável para guardar os dados do usuário logado
        private UsuarioLogado usuarioLogado;
        private byte[] novaFotoPerfil = null;
        private int _idChamadoParaAtribuir = -1; // <-- Guarda o ID do chamado para o painel de atribuição
        private bool isDataFiltroSelecionada = false; // <-- Flag para o calendário

        // --- CONSTANTES DE PLACEHOLDER ---
        private const string PlaceholderTitulo = "Título";
        private const string PlaceholderNomeSolicitante = "Nome";
        private const string PlaceholderPrioridade = "Selecione";
        private const string PlaceholderCategoria = "Selecione";
        private const string PlaceholderEmailContato = "seunome@suaempresa.com";
        private const string PlaceholderDescricao = "Escreva aqui a descrição";
        private const string PlaceholderArquivo = "Selecione o arquivo";
        private const string PlaceholderPerfilNomeUsuario = "Nome do Usuário";
        private const string PlaceholderPerfilNomeCompleto = "Nome Completo";
        private const string PlaceholderPerfilEmail = "E-mail";
        private const string PlaceholderPerfilTelefone = "11 9 9999-9999";
        private const string PlaceholderPerfilArea = "Help desk";
        private const string PlaceholderPerfilDataCadastro = "00/00/0000";

        public TelaPrincipal(UsuarioLogado usuario)
        {
            InitializeComponent();

            // 1. Guarda os dados do usuário
            this.usuarioLogado = usuario;

            // 2. CHAMA A LÓGICA DE PERMISSÕES
            SetupPermissoes();

            // 3. Configurações Iniciais da Tela
            dgvNovosChamados.AutoGenerateColumns = false;
            dgvChamadosAtribuidos.AutoGenerateColumns = false;

            SetupGridStyles(dgvNovosChamados);
            SetupGridStyles(dgvChamadosAtribuidos);

            // <-- Assina os eventos para ajustar as colunas DEPOIS de carregar
            dgvNovosChamados.DataBindingComplete += dgvNovosChamados_DataBindingComplete;
            dgvChamadosAtribuidos.DataBindingComplete += dgvChamadosAtribuidos_DataBindingComplete;

            // 4. Personalização
            lblBoasVindas.Text = "Olá, " + this.usuarioLogado.Nome.Split(' ')[0];

            // 5. Define view inicial e carrega dados
            MostrarPainel(pnlDashboard);
            CarregarChamadosNovos();
            CarregarChamadosAtribuidos();

            // 6. Configura os placeholders
            SetupAbrirChamadoPlaceholders();
            SetupPerfilPlaceholders();
        }

        // --- [INÍCIO DA LÓGICA DE PERMISSÃO] ---
        private void SetupPermissoes()
        {
            string role = this.usuarioLogado.Role.ToLower();
            dgvNovosChamados.EditMode = DataGridViewEditMode.EditOnEnter;

            // Lógica CORRETA (Admin vê "Selecione", Agente não vê nada na T1)
            switch (role)
            {
                case "admin":
                case "adm": // Admin
                    if (dgvNovosChamados.Columns["colAtribuirBotao"] != null) dgvNovosChamados.Columns["colAtribuirBotao"].Visible = true; // <-- MOSTRA O BOTÃO
                    if (dgvNovosChamados.Columns["colAtribuirCombo"] != null) dgvNovosChamados.Columns["colAtribuirCombo"].Visible = false; // <-- ESCONDE O COMBO
                    if (btnConfiguracoes != null) btnConfiguracoes.Visible = true;
                    if (pictureBox2 != null) pictureBox2.Visible = true;
                    dgvChamadosAtribuidos.Visible = true;
                    if (label4 != null) label4.Text = "Todos os Chamados";
                    break;

                case "agente": // Agente
                    if (dgvNovosChamados.Columns["colAtribuirBotao"] != null) dgvNovosChamados.Columns["colAtribuirBotao"].Visible = false; // Esconde o botão
                    if (dgvNovosChamados.Columns["colAtribuirCombo"] != null) dgvNovosChamados.Columns["colAtribuirCombo"].Visible = false; // Esconde o combo
                    if (btnConfiguracoes != null) btnConfiguracoes.Visible = false;
                    if (pictureBox2 != null) pictureBox2.Visible = false;
                    dgvChamadosAtribuidos.Visible = true;
                    if (label4 != null) label4.Text = "Meus Chamados";
                    break;

                default: // "usuario" ou qualquer outro
                    if (dgvNovosChamados.Columns["colAtribuirBotao"] != null) dgvNovosChamados.Columns["colAtribuirBotao"].Visible = false;
                    if (dgvNovosChamados.Columns["colAtribuirCombo"] != null) dgvNovosChamados.Columns["colAtribuirCombo"].Visible = false;
                    if (btnConfiguracoes != null) btnConfiguracoes.Visible = false;
                    if (pictureBox2 != null) pictureBox2.Visible = false;
                    dgvChamadosAtribuidos.Visible = false;
                    if (label4 != null) label4.Text = "Meus Chamados";
                    break;
            }
        }
        // --- [FIM DA LÓGICA DE PERMISSÃO] ---


        // --- [INÍCIO DA LÓGICA DE CARREGAMENTO CORRIGIDA] ---
        private void CarregarChamadosNovos()
        {
            try
            {
                // Esta tabela é igual para todos (são os chamados não atribuídos)
                DataTable chamadosNovosDT = Database.BuscarChamadosNovos();
                var novosChamados = Database.ConverterDataTableParaLista(chamadosNovosDT);
                this.dgvNovosChamados.DataSource = novosChamados;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar os novos chamados: " + ex.Message, "Erro Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // [ATUALIZADO] Este método agora filtra por Role
        private void CarregarChamadosAtribuidos()
        {
            try
            {
                DataTable chamadosAtribuidosDT;
                string role = this.usuarioLogado.Role.ToLower();

                if (role == "admin" || role == "adm")
                {
                    // Admin vê TODOS os chamados atribuídos
                    chamadosAtribuidosDT = Database.BuscarChamadosAtribuidos();
                }
                else
                {
                    // Agentes (e Usuários) veem apenas os seus
                    chamadosAtribuidosDT = Database.BuscarChamadosAtribuidos(this.usuarioLogado.Nome);
                }

                var chamadosAtribuidos = Database.ConverterDataTableParaLista(chamadosAtribuidosDT);
                this.dgvChamadosAtribuidos.DataSource = chamadosAtribuidos;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar os chamados atribuídos: " + ex.Message, "Erro Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // --- [FIM DA LÓGICA DE CARREGAMENTO] ---


        #region Navegação entre Views (Painéis)
        private void MostrarPainel(Panel painelParaMostrar)
        {
            pnlDashboard.Visible = false;
            pnlAbrirChamado.Visible = false;
            pnlRelatorios.Visible = false;
            pnlTodosChamados.Visible = false;
            pnlConfiguracoes.Visible = false;
            pnlPerfil.Visible = false;

            if (pnlAtribuirChamado != null)
            {
                pnlAtribuirChamado.Visible = false;
            }
            if (pnlFiltros != null)
            {
                pnlFiltros.Visible = false;
            }

            if (painelParaMostrar != null)
            {
                painelParaMostrar.Visible = true;
            }
        }

        // Botão Home (label3)
        private void label3_Click(object sender, EventArgs e)
        {
            MostrarPainel(pnlDashboard);
            CarregarChamadosNovos();
            CarregarChamadosAtribuidos();
        }

        // Botão "Todos os Chamados" / "Meus Chamados" (label4)
        private void label4_Click(object sender, EventArgs e)
        {
            // Apenas mostra o painel. A lógica de carregar dados será feita pela Jamille.
            MostrarPainel(pnlTodosChamados);
        }

        // Botão Relatórios (label5)
        private void label5_Click(object sender, EventArgs e)
        {
            RelatoriosForm relatoriosForm = new RelatoriosForm();
            relatoriosForm.ShowDialog();
        }

        // Botão Configurações (btnConfiguracoes)
        private void btnConfiguracoes_Click(object sender, EventArgs e)
        {
            MostrarPainel(pnlConfiguracoes);
        }

        // Botão + Abrir Chamado (btnAbrirChamado)
        private void btnAbrirChamado_Click(object sender, EventArgs e)
        {
            MostrarPainel(pnlAbrirChamado);
        }

        // Ícone de Perfil (pictureBox5)
        private void pictureBox5_Click(object sender, EventArgs e)
        {
            MostrarPainel(pnlPerfil);
            PreencherCamposPerfil();
        }

        // Botão de Logout (adicionado)
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
            "Você tem certeza que deseja sair da sua conta?",
            "Confirmar Logout",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

            if (resultado == DialogResult.Yes)
            {
                Database.LimparToken(this.usuarioLogado.Email);
                Settings.Default.RememberMe = false;
                Settings.Default.RememberedEmail = "";
                Settings.Default.RememberedToken = "";
                Settings.Default.Save();
                Application.Restart();
            }
        }
        #endregion

        #region Lógica da Tela Abrir Chamado
        private void SetupAbrirChamadoPlaceholders() { /* ... */ }

        private void btnConfirmarChamado_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTituloChamado.Text) || txtTituloChamado.Text == PlaceholderTitulo)
            {
                MessageBox.Show("Por favor, preencha todos os campos com asterisco (*).", "Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Database.AbrirChamado(
                    txtTituloChamado.Text,
                    txtSolicitanteChamado.Text,
                    cmbPrioridadeChamado.Text,
                    cmbCategoriaChamado.Text,
                    txtEmailContato.Text,
                    txtDescricaoChamado.Text,
                    this.usuarioLogado.NomeEmpresa
                );

                LimparCamposAbrirChamado();
                CarregarChamadosNovos();
                string role = this.usuarioLogado.Role.ToLower();
                if (role == "agente" || role == "usuario")
                {
                    CarregarChamadosAtribuidos();
                }
                MostrarPainel(pnlDashboard);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro ao salvar o chamado: " + ex.Message, "Erro de Banco de Dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimparCamposAbrirChamado()
        {
            txtTituloChamado.Text = "";
            txtSolicitanteChamado.Text = "";
            cmbPrioridadeChamado.Text = "";
            cmbCategoriaChamado.Text = "";
            txtEmailContato.Text = "";
            txtDescricaoChamado.Text = "";
        }

        private void butaocancelar_Click(object sender, EventArgs e)
        {
            LimparCamposAbrirChamado();
            MostrarPainel(pnlDashboard);
        }

        private void pictureEscolhaArquivo_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                textBox4.Text = openFileDialog1.FileName;
            }
        }
        #endregion

        #region Lógica da Tela Meu Perfil
        private void SetupPerfilPlaceholders()
        {
            txtPerfilNomeUsuario.Enter += txtPerfilNomeUsuario_Enter;
            txtPerfilNomeUsuario.Leave += txtPerfilNomeUsuario_Leave;
            txtPerfilNomeCompleto.Enter += txtPerfilNomeCompleto_Enter;
            txtPerfilNomeCompleto.Leave += txtPerfilNomeCompleto_Leave;
            txtPerfilEmail.Enter += txtPerfilEmail_Enter;
            txtPerfilEmail.Leave += txtPerfilEmail_Leave;
            txtPerfilTelefone.Enter += txtPerfilTelefone_Enter;
            txtPerfilTelefone.Leave += txtPerfilTelefone_Leave;
            txtPerfilArea.Enter += txtPerfilArea_Enter;
            txtPerfilArea.Leave += txtPerfilArea_Leave;
            txtPerfilDataCadastro.Enter += txtPerfilDataCadastro_Enter;
            txtPerfilDataCadastro.Leave += txtPerfilDataCadastro_Leave;
            PreencherCamposPerfil();
        }

        private void PreencherCamposPerfil()
        {
            lblBoasVindas1.Text = this.usuarioLogado.Nome;
            txtPerfilNomeUsuario.Text = this.usuarioLogado.Nome.Split(' ')[0];
            txtPerfilNomeCompleto.Text = this.usuarioLogado.Nome;
            txtPerfilEmail.Text = this.usuarioLogado.Email;
            txtPerfilTelefone.Text = this.usuarioLogado.Telefone;
            txtPerfilArea.Text = "Help Desk";
            txtPerfilDataCadastro.Text = this.usuarioLogado.DataCadastro.ToString("dd/MM/yyyy");

            this.novaFotoPerfil = this.usuarioLogado.FotoPerfil;
            Image fotoAtual = BytesParaImagem(this.novaFotoPerfil);
            if (fotoAtual != null)
            {
                picPerfilFoto.Image = fotoAtual;
            }

            txtPerfilNomeUsuario_Leave(null, null);
            txtPerfilNomeCompleto_Leave(null, null);
            txtPerfilEmail_Leave(null, null);
            txtPerfilTelefone_Leave(null, null);
            txtPerfilArea_Leave(null, null);
            txtPerfilDataCadastro_Leave(null, null);
        }

        // --- Eventos Enter/Leave ---
        private void txtPerfilNomeUsuario_Enter(object sender, EventArgs e) { if (txtPerfilNomeUsuario.Text == PlaceholderPerfilNomeUsuario) { txtPerfilNomeUsuario.Text = ""; txtPerfilNomeUsuario.ForeColor = Color.Black; } }
        private void txtPerfilNomeUsuario_Leave(object sender, EventArgs e) { if (string.IsNullOrWhiteSpace(txtPerfilNomeUsuario.Text)) { txtPerfilNomeUsuario.Text = PlaceholderPerfilNomeUsuario; txtPerfilNomeUsuario.ForeColor = Color.Gray; } }
        private void txtPerfilNomeCompleto_Enter(object sender, EventArgs e) { if (txtPerfilNomeCompleto.Text == PlaceholderPerfilNomeCompleto) { txtPerfilNomeCompleto.Text = ""; txtPerfilNomeCompleto.ForeColor = Color.Black; } }
        private void txtPerfilNomeCompleto_Leave(object sender, EventArgs e) { if (string.IsNullOrWhiteSpace(txtPerfilNomeCompleto.Text)) { txtPerfilNomeCompleto.Text = PlaceholderPerfilNomeCompleto; txtPerfilNomeCompleto.ForeColor = Color.Gray; } }
        private void txtPerfilEmail_Enter(object sender, EventArgs e) { if (txtPerfilEmail.Text == PlaceholderPerfilEmail) { txtPerfilEmail.Text = ""; txtPerfilEmail.ForeColor = Color.Black; } }
        private void txtPerfilEmail_Leave(object sender, EventArgs e) { if (string.IsNullOrWhiteSpace(txtPerfilEmail.Text)) { txtPerfilEmail.Text = PlaceholderPerfilEmail; txtPerfilEmail.ForeColor = Color.Gray; } }
        private void txtPerfilTelefone_Enter(object sender, EventArgs e) { if (txtPerfilTelefone.Text == PlaceholderPerfilTelefone) { txtPerfilTelefone.Text = ""; txtPerfilTelefone.ForeColor = Color.Black; } }
        private void txtPerfilTelefone_Leave(object sender, EventArgs e) { if (string.IsNullOrWhiteSpace(txtPerfilTelefone.Text)) { txtPerfilTelefone.Text = PlaceholderPerfilTelefone; txtPerfilTelefone.ForeColor = Color.Gray; } }
        private void txtPerfilArea_Enter(object sender, EventArgs e) { if (txtPerfilArea.Text == PlaceholderPerfilArea) { txtPerfilArea.Text = ""; txtPerfilArea.ForeColor = Color.Black; } }
        private void txtPerfilArea_Leave(object sender, EventArgs e) { if (string.IsNullOrWhiteSpace(txtPerfilArea.Text)) { txtPerfilArea.Text = PlaceholderPerfilArea; txtPerfilArea.ForeColor = Color.Gray; } }
        private void txtPerfilDataCadastro_Enter(object sender, EventArgs e) { if (txtPerfilDataCadastro.Text == PlaceholderPerfilDataCadastro) { txtPerfilDataCadastro.Text = ""; txtPerfilDataCadastro.ForeColor = Color.Black; } }
        private void txtPerfilDataCadastro_Leave(object sender, EventArgs e) { if (string.IsNullOrWhiteSpace(txtPerfilDataCadastro.Text)) { txtPerfilDataCadastro.Text = PlaceholderPerfilDataCadastro; txtPerfilDataCadastro.ForeColor = Color.Gray; } }

        // --- Botão Confirmar (Salvar) ---
        private void btnPerfilConfirmar_Click(object sender, EventArgs e)
        {
            try
            {
                string novoNome = txtPerfilNomeCompleto.Text;
                string novoTelefone = txtPerfilTelefone.Text;
                if (novoTelefone == PlaceholderPerfilTelefone) novoTelefone = "";

                Database.AtualizarPerfilUsuario(
                    this.usuarioLogado.Email,
                    novoNome,
                    novoTelefone,
                    this.novaFotoPerfil
                );

                this.usuarioLogado.Nome = novoNome;
                this.usuarioLogado.Telefone = novoTelefone;
                this.usuarioLogado.FotoPerfil = this.novaFotoPerfil;

                lblBoasVindas.Text = "Olá, " + this.usuarioLogado.Nome.Split(' ')[0];
                MessageBox.Show("Perfil atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MostrarPainel(pnlDashboard);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar as alterações do perfil: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- Botão Cancelar ---
        private void btnPerfilCancelar_Click(object sender, EventArgs e)
        {
            PreencherCamposPerfil();
            MostrarPainel(pnlDashboard);
        }
        #endregion

        #region Estilos e Eventos de Grid

        private void SetupGridStyles(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(224, 224, 224);
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToResizeRows = false;
            dgv.RowTemplate.Height = 40;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.DefaultCellStyle.Padding = new Padding(5, 0, 5, 0);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 242, 255);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersHeight = 35;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 248);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(64, 64, 64);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.RowsDefaultCellStyle.BackColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 252, 252);
        }

        // Evento para pintar as TAGS de prioridade da TABELA 1
        private void dgvNovosChamados_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvNovosChamados.Columns[e.ColumnIndex].Name == "colprioridade")
            {
                e.Handled = true;
                e.PaintBackground(e.CellBounds, true);
                if (e.Value == null) return;

                string valor = e.Value.ToString();
                Color corTag = Color.Transparent;
                Color corTexto = Color.White;

                switch (valor.ToLower())
                {
                    case "urgente": corTag = Color.FromArgb(220, 53, 69); break;
                    case "alta": corTag = Color.FromArgb(255, 160, 0); break;
                    case "média": corTag = Color.FromArgb(255, 220, 0); corTexto = Color.Black; break;
                    case "baixa": corTag = Color.FromArgb(40, 167, 69); break;
                    default:
                        TextRenderer.DrawText(e.Graphics, valor, e.CellStyle.Font, e.CellBounds, e.CellStyle.ForeColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                        return;
                }

                int tagWidth = 70;
                int tagHeight = 22;
                Rectangle tagRect = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - tagWidth) / 2, e.CellBounds.Y + (e.CellBounds.Height - tagHeight) / 2, tagWidth, tagHeight);
                using (Brush tagBrush = new SolidBrush(corTag)) { e.Graphics.FillRectangle(tagBrush, tagRect); }
                TextRenderer.DrawText(e.Graphics, valor, e.CellStyle.Font, tagRect, corTexto, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        // Evento para pintar as TAGS da TABELA 2
        private void dgvChamadosAtribuidos_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvChamadosAtribuidos.Columns[e.ColumnIndex].Name == "colPrioridade2")
            {
                e.Handled = true;
                e.PaintBackground(e.CellBounds, true);
                if (e.Value == null) return;

                string valor = e.Value.ToString();
                Color corTag = Color.Transparent;
                Color corTexto = Color.White;

                switch (valor.ToLower())
                {
                    case "urgente": corTag = Color.FromArgb(220, 53, 69); break;
                    case "alta": corTag = Color.FromArgb(255, 160, 0); break;
                    case "média": corTag = Color.FromArgb(255, 220, 0); corTexto = Color.Black; break;
                    case "baixa": corTag = Color.FromArgb(40, 167, 69); break;
                    default:
                        TextRenderer.DrawText(e.Graphics, valor, e.CellStyle.Font, e.CellBounds, e.CellStyle.ForeColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                        return;
                }

                int tagWidth = 70;
                int tagHeight = 22;
                Rectangle tagRect = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - tagWidth) / 2, e.CellBounds.Y + (e.CellBounds.Height - tagHeight) / 2, tagWidth, tagHeight);
                using (Brush tagBrush = new SolidBrush(corTag)) { e.Graphics.FillRectangle(tagBrush, tagRect); }
                TextRenderer.DrawText(e.Graphics, valor, e.CellStyle.Font, tagRect, corTexto, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }


        // Evento disparado DEPOIS que a Tabela 1 (Novos Chamados) é preenchida
        private void dgvNovosChamados_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            try
            {
                // Colunas com Largura FIXA
                if (dgvNovosChamados.Columns["colId"] != null)
                {
                    dgvNovosChamados.Columns["colId"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;
                    dgvNovosChamados.Columns["colId"].Width = 60;
                }
                if (dgvNovosChamados.Columns["colprioridade"] != null)
                {
                    dgvNovosChamados.Columns["colprioridade"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;
                    dgvNovosChamados.Columns["colprioridade"].Width = 100;
                }
                if (dgvNovosChamados.Columns["colStatus"] != null)
                {
                    dgvNovosChamados.Columns["colStatus"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;
                    dgvNovosChamados.Columns["colStatus"].Width = 100;
                }
                if (dgvNovosChamados.Columns["colData"] != null)
                {
                    dgvNovosChamados.Columns["colData"].DataPropertyName = "Data";
                    dgvNovosChamados.Columns["colData"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;
                    dgvNovosChamados.Columns["colData"].Width = 100;
                    dgvNovosChamados.Columns["colData"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                // --- [INÍCIO DA CORREÇÃO] ---
                // Coluna de AÇÃO (Botão)
                if (dgvNovosChamados.Columns["colAtribuirBotao"] != null)
                {
                    DataGridViewButtonColumn btnColumn = dgvNovosChamados.Columns["colAtribuirBotao"] as DataGridViewButtonColumn;
                    if (btnColumn != null)
                    {
                        btnColumn.DataPropertyName = null;
                        btnColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;

                        string role = this.usuarioLogado.Role.ToLower();
                        if (role == "admin" || role == "adm")
                        {
                            btnColumn.Text = "Selecione"; // Texto do Admin
                            btnColumn.Width = 100;
                        }
                        else if (role == "agente")
                        {
                            btnColumn.Text = "Pegar"; // Texto do Agente
                            btnColumn.Width = 90;
                        }
                        btnColumn.UseColumnTextForButtonValue = true;
                    }
                }

                // Coluna do ADMIN (ComboBox) - Garantir que está limpa
                if (dgvNovosChamados.Columns["colAtribuirCombo"] != null)
                {
                    dgvNovosChamados.Columns["colAtribuirCombo"].DataPropertyName = null;
                }
                // --- [FIM DA CORREÇÃO] ---


                // Colunas com Largura FLEXÍVEL (Fill)
                if (dgvNovosChamados.Columns["colTitulo"] != null)
                {
                    dgvNovosChamados.Columns["colTitulo"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
                if (dgvNovosChamados.Columns["colCategoria"] != null)
                {
                    dgvNovosChamados.Columns["colCategoria"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
                if (dgvNovosChamados.Columns["colEmpresa"] != null)
                {
                    dgvNovosChamados.Columns["colEmpresa"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
                if (dgvNovosChamados.Columns["colSolicitante"] != null)
                {
                    dgvNovosChamados.Columns["colSolicitante"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao ajustar colunas de Novos Chamados: " + ex.Message);
            }
        }

        // Evento disparado DEPOIS que a Tabela 2 (Chamados Atribuídos) é preenchida
        private void dgvChamadosAtribuidos_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            try
            {
                // Colunas com Largura FIXA
                if (dgvChamadosAtribuidos.Columns["colId2"] != null)
                {
                    dgvChamadosAtribuidos.Columns["colId2"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;
                    dgvChamadosAtribuidos.Columns["colId2"].Width = 60;
                }
                if (dgvChamadosAtribuidos.Columns["colPrioridade2"] != null)
                {
                    dgvChamadosAtribuidos.Columns["colPrioridade2"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;
                    dgvChamadosAtribuidos.Columns["colPrioridade2"].Width = 100;
                }
                if (dgvChamadosAtribuidos.Columns["colStatus2"] != null)
                {
                    dgvChamadosAtribuidos.Columns["colStatus2"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;
                    dgvChamadosAtribuidos.Columns["colStatus2"].Width = 100;
                }
                if (dgvChamadosAtribuidos.Columns["colData2"] != null)
                {
                    dgvChamadosAtribuidos.Columns["colData2"].DataPropertyName = "Data";
                    dgvChamadosAtribuidos.Columns["colData2"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;
                    dgvChamadosAtribuidos.Columns["colData2"].Width = 100;
                    dgvChamadosAtribuidos.Columns["colData2"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                // Colunas com Largura FLEXÍVEL (Fill)
                if (dgvChamadosAtribuidos.Columns["colTitulo2"] != null)
                {
                    dgvChamadosAtribuidos.Columns["colTitulo2"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
                if (dgvChamadosAtribuidos.Columns["colCategoria2"] != null)
                {
                    dgvChamadosAtribuidos.Columns["colCategoria2"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
                if (dgvChamadosAtribuidos.Columns["colEmpresa2"] != null)
                {
                    dgvChamadosAtribuidos.Columns["colEmpresa2"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
                if (dgvChamadosAtribuidos.Columns["colSolicitante2"] != null)
                {
                    dgvChamadosAtribuidos.Columns["colSolicitante2"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }

                // Coluna "Quem Atuou" 
                if (dgvChamadosAtribuidos.Columns["colAtribuicao2"] != null)
                {
                    dgvChamadosAtribuidos.Columns["colAtribuicao2"].DataPropertyName = "AtribuidoA";
                    dgvChamadosAtribuidos.Columns["colAtribuicao2"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvChamadosAtribuidos.Columns["colAtribuicao2"].HeaderText = "Quem Atuou";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao ajustar colunas de Chamados Atribuídos: " + ex.Message);
            }
        }

        #endregion

        #region Lógica de Atribuição

        // --- [MÉTODO ATUALIZADO] ---
        // Evento de clique para as colunas de Ação (Admin) e para a Linha inteira (Agente)
        private void dgvNovosChamados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Ignora cliques no cabeçalho

            string role = this.usuarioLogado.Role.ToLower();

            // --- LÓGICA DO ADMIN (clicar no Botão "Selecione") ---
            if ((role == "admin" || role == "adm") && dgvNovosChamados.Columns[e.ColumnIndex].Name == "colAtribuirBotao")
            {
                try
                {
                    var listaChamados = (List<Data.Chamado>)dgvNovosChamados.DataSource;
                    Data.Chamado chamadoClicado = listaChamados[e.RowIndex];
                    _idChamadoParaAtribuir = chamadoClicado.ID;

                    txtAtribuirTitulo.Text = chamadoClicado.Titulo;
                    txtAtribuirSolicitante.Text = chamadoClicado.Solicitante;
                    txtAtribuirDescricao.Text = chamadoClicado.Descricao;

                    CarregarProfissionaisNoPainel();
                    lstAtribuirProfissional.ClearSelected();
                    cmbAtribuirStatus.SelectedIndex = -1;
                    cmbAtribuirStatus.Text = "Selecione";

                    pnlAtribuirChamado.Visible = true;
                    pnlAtribuirChamado.BringToFront();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao abrir o painel de atribuição. Verifique os controles 'pnlAtribuirChamado', etc.\n\nErro: " + ex.Message);
                }
            }
            // --- LÓGICA DO AGENTE (clicar em qualquer célula da linha) ---
            else if (role == "agente")
            {
                // Ignora cliques em colunas que não existem
                if (e.ColumnIndex < 0) return;

                // Pega os dados da linha clicada
                int idDoChamado = Convert.ToInt32(dgvNovosChamados.Rows[e.RowIndex].Cells["colId"].Value);
                string tituloChamado = dgvNovosChamados.Rows[e.RowIndex].Cells["colTitulo"].Value.ToString();
                string nomeDoAgente = this.usuarioLogado.Nome;

                DialogResult confirma = MessageBox.Show(
                    $"Você deseja atribuir o chamado #{idDoChamado} ({tituloChamado}) para você mesmo?",
                    "Confirmar Atribuição",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirma == DialogResult.Yes)
                {
                    try
                    {
                        Database.AtribuirChamado(idDoChamado, nomeDoAgente, "Em andamento");
                        CarregarChamadosNovos();       // Tira o chamado da tabela de cima
                        CarregarChamadosAtribuidos();  // Adiciona o chamado na tabela de baixo
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao atribuir o chamado: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        // --- [FIM DA ATUALIZAÇÃO] ---


        // Carrega os profissionais na ListBox do painel
        private void CarregarProfissionaisNoPainel()
        {
            try
            {
                DataTable dtProfissionais = Database.BuscarProfissionais();
                lstAtribuirProfissional.DataSource = null;
                lstAtribuirProfissional.Items.Clear();
                lstAtribuirProfissional.DataSource = dtProfissionais;
                lstAtribuirProfissional.DisplayMember = "Nome";
                lstAtribuirProfissional.ValueMember = "Nome";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar a lista de profissionais. Verifique se o método 'Database.BuscarProfissionais()' existe e está correto.\n\nErro: " + ex.Message);
            }
        }

        // Botão Aplicar do painel de atribuição
        private void btnAtribuirAplicar_Click(object sender, EventArgs e)
        {
            // 1. Validação
            if (lstAtribuirProfissional.SelectedItem == null)
            {
                MessageBox.Show("Por favor, selecione um profissional.", "Campo Obrigatório", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbAtribuirStatus.SelectedItem == null || cmbAtribuirStatus.Text == "Selecione")
            {
                MessageBox.Show("Por favor, selecione um status.", "Campo Obrigatório", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2. Pega os dados
                string profissionalSelecionado = lstAtribuirProfissional.Text;
                string novoStatus = cmbAtribuirStatus.Text;
                int idChamado = _idChamadoParaAtribuir; // Pega o ID que guardamos

                // 3. Chama o banco de dados
                Database.AtribuirChamado(idChamado, profissionalSelecionado, novoStatus);

                // 4. Atualiza as telas
                CarregarChamadosNovos();
                CarregarChamadosAtribuidos();

                // 5. Fecha o painel
                LimparEFecharPainelAtribuir();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao aplicar a atribuição: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Botão Cancelar do painel de atribuição
        private void btnAtribuirCancelar_Click(object sender, EventArgs e)
        {
            LimparEFecharPainelAtribuir();
        }

        // Helper para limpar e fechar o painel
        private void LimparEFecharPainelAtribuir()
        {
            _idChamadoParaAtribuir = -1;
            txtAtribuirTitulo.Text = "";
            txtAtribuirSolicitante.Text = "";
            txtAtribuirDescricao.Text = "";
            lstAtribuirProfissional.DataSource = null;
            lstAtribuirProfissional.Items.Clear();
            cmbAtribuirStatus.SelectedIndex = -1;
            cmbAtribuirStatus.Text = "Selecione";

            // Apenas esconde o painel
            pnlAtribuirChamado.Visible = false;
        }

        // Evento para o COMBOBOX (para Admins)
        private void dgvNovosChamados_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // Esta lógica foi movida para o dgvNovosChamados_CellClick
        }

        #endregion

        #region Eventos Vazios (Compatibilidade)
        private void TelaPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult resultado = MessageBox.Show(
                    "Você tem certeza que deseja sair?",
                    "Confirmar saída",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );
                if (resultado == DialogResult.Yes) { Application.Exit(); }
                else { e.Cancel = true; }
            }
        }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void TelaPrincipal_Load(object sender, EventArgs e) { }
        private void roundedButton1_Click(object sender, EventArgs e) { }
        private void pnlAbrirChamado_Paint(object sender, PaintEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
        private void label10_Click(object sender, EventArgs e) { }
        private void label11_Click(object sender, EventArgs e) { }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void txtTituloChamado_TextChanged(object sender, EventArgs e) { }
        private void txtPerfilDataCadastro_TextChanged(object sender, EventArgs e) { }
        private void label12_Click(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void panel3_Paint(object sender, PaintEventArgs e) { }
        private void panel6_Paint(object sender, PaintEventArgs e) { }
        private void pnlRelatorios_Paint(object sender, PaintEventArgs e) { }

        // --- [INÍCIO DA CORREÇÃO] ---
        // Agora, o clique no PictureBox (ícone) chama o evento do controle que está embaixo dele.
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            // Chama o clique do btnConfiguracoes
            if (btnConfiguracoes != null)
                btnConfiguracoes_Click(sender, e);
        }
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            // Chama o clique do btnAbrirChamado
            if (btnAbrirChamado != null)
                btnAbrirChamado_Click(sender, e);
        }
        private void pictureBox9_Click(object sender, EventArgs e)
        {
            // Chama o clique do lblFiltros
            if (lblFiltros != null)
                lblFiltros_Click(sender, e);
        }
        // --- [FIM DA CORREÇÃO] ---

        private void dgvNovosChamados_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void openFileDialog1_FileOk(object sender, CancelEventArgs e) { }
        private void label13_Click(object sender, EventArgs e) { }
        private void lblBoasVindas_Click(object sender, EventArgs e) { }
        private void pnlPerfil_Paint(object sender, PaintEventArgs e) { }
        private void lblBoasVindas1_Click(object sender, EventArgs e) { }


        #endregion

        #region Correções Finais (BytesParaImagem, etc.)
        // 1. ADICIONADO MÉTODO 'BytesParaImagem'
        private Image BytesParaImagem(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return null;
            using (var ms = new MemoryStream(bytes))
            {
                return Image.FromStream(ms);
            }
        }

        // 2. CORRIGIDO O NOME DO EVENTO PARA BATER COM O DESIGNER
        private void picPerfilFoto_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Selecionar Foto de Perfil";
            openFileDialog1.Filter = "Arquivos de Imagem|*.jpg;*.jpeg;*.png;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string filePath = openFileDialog1.FileName;
                    this.novaFotoPerfil = File.ReadAllBytes(filePath);

                    using (var ms = new MemoryStream(this.novaFotoPerfil))
                    {
                        picPerfilFoto.Image = Image.FromStream(ms);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao carregar a imagem: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.novaFotoPerfil = this.usuarioLogado.FotoPerfil;
                    picPerfilFoto.Image = BytesParaImagem(this.novaFotoPerfil);
                }
            }
        }
        #endregion

        // --- [INÍCIO DA LÓGICA DE FILTROS (COM CALENDÁRIO)] ---
        #region Lógica de Filtros

        // Método auxiliar para carregar os ComboBoxes de filtro
        private void CarregarComboBoxFiltro(ComboBox cmb, string coluna)
        {
            try
            {
                // Busca os valores únicos do banco de dados
                DataTable dtValores = Database.BuscarValoresUnicos(coluna);

                // Cria um "DataRow" artificial para a opção "Selecione"
                DataRow dr = dtValores.NewRow();
                dr[coluna] = "Selecione";
                dtValores.Rows.InsertAt(dr, 0); // Insere no topo da lista

                // Configura o ComboBox
                cmb.DataSource = dtValores;
                cmb.DisplayMember = coluna;
                cmb.ValueMember = coluna;
                cmb.SelectedIndex = 0; // Deixa "Selecione" como padrão
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar filtro {coluna}: {ex.Message}");
            }
        }

        // Evento de clique do Label "Filtros" (assumindo o nome lblFiltros)
        private void lblFiltros_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Carrega as opções em todos os ComboBoxes
                CarregarComboBoxFiltro(cmbFiltroPrioridade, "Prioridade");
                CarregarComboBoxFiltro(cmbFiltroCategoria, "Categoria");
                CarregarComboBoxFiltro(cmbFiltroSolicitante, "Solicitante");
                CarregarComboBoxFiltro(cmbFiltroStatus, "Status");
                CarregarComboBoxFiltro(cmbFiltroEmpresa, "NomeEmpresa");
                CarregarComboBoxFiltro(cmbFiltroQuemAtuou, "AtribuidoA");

                // Reseta o calendário para o placeholder
                isDataFiltroSelecionada = false;
                dtpFiltroData.CustomFormat = "Insira as datas";
                dtpFiltroData.Value = DateTime.Now;

                // 2. Mostra o painel de filtros por cima de tudo
                pnlFiltros.Visible = true;
                pnlFiltros.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao abrir o painel de filtros. Verifique se os controles (pnlFiltros, cmb...) foram criados no Designer.\n\nErro: " + ex.Message);
            }
        }

        // Evento do botão "Aplicar"
        private void btnFiltroAplicar_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Pega os valores selecionados (ou string vazia se for "Selecione")
                string prioridade = (cmbFiltroPrioridade.SelectedIndex > 0) ? cmbFiltroPrioridade.Text : "";
                string categoria = (cmbFiltroCategoria.SelectedIndex > 0) ? cmbFiltroCategoria.Text : "";
                string solicitante = (cmbFiltroSolicitante.SelectedIndex > 0) ? cmbFiltroSolicitante.Text : "";
                string status = (cmbFiltroStatus.SelectedIndex > 0) ? cmbFiltroStatus.Text : "";
                string empresa = (cmbFiltroEmpresa.SelectedIndex > 0) ? cmbFiltroEmpresa.Text : "";
                string quemAtuou = (cmbFiltroQuemAtuou.SelectedIndex > 0) ? cmbFiltroQuemAtuou.Text : "";

                DateTime? data = null;
                if (isDataFiltroSelecionada)
                {
                    data = dtpFiltroData.Value;
                }

                // 2. Busca no banco com os filtros
                DataTable dtFiltrado = Database.BuscarChamadosAtribuidosFiltrados(
                    prioridade, categoria, solicitante, status, empresa, quemAtuou, data);

                // 3. Atualiza a tabela de baixo
                dgvChamadosAtribuidos.DataSource = Database.ConverterDataTableParaLista(dtFiltrado);

                // 4. Esconde o painel
                pnlFiltros.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao aplicar filtros: " + ex.Message);
            }
        }

        // Evento do botão "Limpar"
        private void btnFiltroLimpar_Click(object sender, EventArgs e)
        {
            // 1. Limpa todas as seleções
            cmbFiltroPrioridade.SelectedIndex = 0;
            cmbFiltroCategoria.SelectedIndex = 0;
            cmbFiltroSolicitante.SelectedIndex = 0;
            cmbFiltroStatus.SelectedIndex = 0;
            cmbFiltroEmpresa.SelectedIndex = 0;
            cmbFiltroQuemAtuou.SelectedIndex = 0;

            // Reseta o calendário
            isDataFiltroSelecionada = false;
            dtpFiltroData.CustomFormat = "Insira as datas";
            dtpFiltroData.Value = DateTime.Now;

            // 2. Recarrega a lista original de chamados
            CarregarChamadosAtribuidos();

            // 3. Esconde o painel
            pnlFiltros.Visible = false;
        }

        // --- [NOVOS EVENTOS PARA O CALENDÁRIO] ---

        // (Verifique se este nome 'dtpFiltroData_ValueChanged' é o mesmo que o Designer criou)
        private void dtpFiltroData_ValueChanged(object sender, EventArgs e)
        {
            // Quando o usuário escolhe uma data, marca que ele selecionou
            // e muda o formato para mostrar a data.
            isDataFiltroSelecionada = true;
            dtpFiltroData.CustomFormat = "dd/MM/yyyy";
        }

        // (Verifique se este nome 'dtpFiltroData_Enter' é o mesmo que o Designer criou)
        private void dtpFiltroData_Enter(object sender, EventArgs e)
        {
            // Quando o usuário clica, muda para o formato de data
            // (Isso faz o calendário aparecer corretamente)
            dtpFiltroData.CustomFormat = "dd/MM/yyyy";
        }

        #endregion
        // --- [FIM DA NOVA LÓGICA DE FILTROS] ---
    }
}