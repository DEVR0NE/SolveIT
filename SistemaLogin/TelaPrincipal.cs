using SistemaLogin.Data;
using SistemaLogin.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions; // <-- NECESSÁRIO
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace SistemaLogin
{
    public partial class TelaPrincipal : Form
    {
        private UsuarioLogado usuarioLogado;
        private byte[] novaFotoPerfil = null;
        private int _idChamadoParaAtribuir = -1;
        private bool isDataFiltroSelecionada = false;
        private bool isDataFiltroEncSelecionada = false; // (Para o filtro do usuário)

        // --- CONSTANTES DE PLACEHOLDER ---
        private const string PlaceholderTitulo = "Título";
        private const string PlaceholderNomeSolicitante = "Nome";
        private const string PlaceholderPrioridade = "Selecione";
        private const string PlaceholderCategoria = "Selecione";
        private const string PlaceholderEmailContato = "seunome@suaempresa.com";
        private const string PlaceholderDescricao = "Escreva aqui a descrição";
        private const string PlaceholderArquivo = "Selecione o arquivo";
        private const string PlaceholderPerfilNomeUsuario = "Nome de Usuário (Login)";
        private const string PlaceholderPerfilNomeCompleto = "Nome Completo";
        private const string PlaceholderPerfilEmail = "E-mail";
        private const string PlaceholderPerfilTelefone = "11 9 9999-9999";
        private const string PlaceholderPerfilArea = "Help desk";
        private const string PlaceholderPerfilDataCadastro = "00/00/0000";

        public TelaPrincipal(UsuarioLogado usuario)
        {
            InitializeComponent();

            this.usuarioLogado = usuario;

            SetupPermissoes();

            dgvNovosChamados.AutoGenerateColumns = false;
            dgvChamadosAtribuidos.AutoGenerateColumns = false;

            SetupGridStyles(dgvNovosChamados);
            SetupGridStyles(dgvChamadosAtribuidos);

            dgvNovosChamados.DataBindingComplete += dgvNovosChamados_DataBindingComplete;
            dgvChamadosAtribuidos.DataBindingComplete += dgvChamadosAtribuidos_DataBindingComplete;

            lblBoasVindas.Text = "Olá, " + this.usuarioLogado.Nome.Split(' ')[0];

            // --- CARREGAMENTO CORRIGIDO ---
            // A lógica de qual painel mostrar já está no SetupPermissoes
            MostrarPainel(pnlDashboard);
            CarregarChamadosNovos(); // (Agora chama o método certo baseado no role)
            CarregarChamadosAtribuidos(); // (Agora chama o método certo baseado no role)
            // --- FIM DA CORREÇÃO ---

            SetupAbrirChamadoPlaceholders();
            SetupPerfilPlaceholders();
        }

        #region Permissões, Carregamento e Navegação

        // --- MÉTODO 'SetupPermissoes' ATUALIZADO ---
        private void SetupPermissoes()
        {
            string role = this.usuarioLogado.Role.ToLower();
            dgvNovosChamados.EditMode = DataGridViewEditMode.EditOnEnter;

            // Pega os novos controles (se existirem)
            Label lblTituloUsuario = this.Controls.Find("lblTituloUsuario", true).FirstOrDefault() as Label;
            Panel pnlFiltrosUsuario = this.Controls.Find("pnlFiltrosUsuario", true).FirstOrDefault() as Panel;

            // --- [MUDANÇA] Referenciando os Labels que você mencionou ---
            Label lblGrid1Titulo = label6; // O seu "Novos Chamados"
            Label lblGrid2Titulo = label13; // O seu "Chamados Atribuidos"
            // --- FIM DA MUDANÇA ---

            switch (role)
            {
                case "admin":
                case "adm": // Admin
                    if (lblTituloUsuario != null) lblTituloUsuario.Visible = false;
                    if (pnlFiltrosUsuario != null) pnlFiltrosUsuario.Visible = false;
                    if (lblGrid1Titulo != null) lblGrid1Titulo.Text = "Novos Chamados";
                    if (lblGrid2Titulo != null) lblGrid2Titulo.Text = "Chamados Atribuidos";
                    if (lblFiltros != null) lblFiltros.Visible = true;
                    if (pictureBox9 != null) pictureBox9.Visible = true;

                    if (dgvNovosChamados.Columns["colAtribuirBotao"] != null) dgvNovosChamados.Columns["colAtribuirBotao"].Visible = true;
                    if (dgvNovosChamados.Columns["colAtribuirCombo"] != null) dgvNovosChamados.Columns["colAtribuirCombo"].Visible = false;
                    if (btnConfiguracoes != null) btnConfiguracoes.Visible = true;
                    if (pictureBox2 != null) pictureBox2.Visible = true;
                    dgvChamadosAtribuidos.Visible = true;
                    if (label3 != null) label3.Text = "Home";
                    if (label4 != null) { label4.Text = "Todos os Chamados"; label4.Visible = true; }
                    if (label5 != null) label5.Visible = true;
                    break;

                case "agente": // Agente
                    if (lblTituloUsuario != null) lblTituloUsuario.Visible = false;
                    if (pnlFiltrosUsuario != null) pnlFiltrosUsuario.Visible = false;
                    if (lblGrid1Titulo != null) lblGrid1Titulo.Text = "Novos Chamados";
                    if (lblGrid2Titulo != null) lblGrid2Titulo.Text = "Meus Chamados";
                    if (lblFiltros != null) lblFiltros.Visible = true;
                    if (pictureBox9 != null) pictureBox9.Visible = true;

                    if (dgvNovosChamados.Columns["colAtribuirBotao"] != null) dgvNovosChamados.Columns["colAtribuirBotao"].Visible = false;
                    if (dgvNovosChamados.Columns["colAtribuirCombo"] != null) dgvNovosChamados.Columns["colAtribuirCombo"].Visible = false;
                    if (btnConfiguracoes != null) btnConfiguracoes.Visible = false;
                    if (pictureBox2 != null) pictureBox2.Visible = false;
                    dgvChamadosAtribuidos.Visible = true;
                    if (label3 != null) label3.Text = "Home";
                    if (label4 != null) { label4.Text = "Meus Chamados"; label4.Visible = true; }
                    if (label5 != null) label5.Visible = true;
                    break;

                default: // "usuario"
                    // Esconde a navegação de Admin/Agente
                    if (label3 != null) label3.Text = "Minhas Solicitações"; // Renomeia o "Home"
                    if (label4 != null) label4.Visible = false; // Esconde "Meus/Todos Chamados"
                    if (label5 != null) label5.Visible = false; // Esconde "Relatórios"
                    if (btnConfiguracoes != null) btnConfiguracoes.Visible = false;
                    if (pictureBox2 != null) pictureBox2.Visible = false;

                    // Mostra a UI de Usuário
                    if (lblTituloUsuario != null) lblTituloUsuario.Visible = true; // (Opcional, se você criou)
                    if (pnlFiltrosUsuario != null) pnlFiltrosUsuario.Visible = true; // (Opcional, se você criou)
                    if (lblFiltros != null) lblFiltros.Visible = true;
                    if (pictureBox9 != null) pictureBox9.Visible = true;

                    // --- A CORREÇÃO QUE VOCÊ PEDIU ---
                    if (lblGrid1Titulo != null) lblGrid1Titulo.Text = "Minhas Solicitações";
                    if (lblGrid2Titulo != null) lblGrid2Titulo.Text = "Encerrados";
                    // --- FIM DA CORREÇÃO ---

                    dgvChamadosAtribuidos.Visible = true;

                    if (dgvNovosChamados.Columns["colAtribuirBotao"] != null) dgvNovosChamados.Columns["colAtribuirBotao"].Visible = false;
                    if (dgvNovosChamados.Columns["colAtribuirCombo"] != null) dgvNovosChamados.Columns["colAtribuirCombo"].Visible = false;
                    break;
            }
        }

        // --- MÉTODO 'CarregarChamadosNovos' ATUALIZADO ---
        private void CarregarChamadosNovos()
        {
            try
            {
                DataTable chamadosDT;
                string role = this.usuarioLogado.Role.ToLower();

                if (role == "usuario")
                {
                    // --- CORREÇÃO AQUI ---
                    // Usuário vê suas solicitações ATIVAS
                    chamadosDT = Database.BuscarMinhasSolicitacoes(this.usuarioLogado.Nome);
                }
                else
                {
                    // Admin/Agente veem chamados NÃO ATRIBUÍDOS
                    chamadosDT = Database.BuscarChamadosNovos();
                }

                var novosChamados = Database.ConverterDataTableParaLista(chamadosDT);
                this.dgvNovosChamados.DataSource = novosChamados;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar a primeira grade de chamados: " + ex.Message, "Erro Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- MÉTODO 'CarregarChamadosAtribuidos' ATUALIZADO ---
        private void CarregarChamadosAtribuidos()
        {
            try
            {
                DataTable chamadosAtribuidosDT;
                string role = this.usuarioLogado.Role.ToLower();

                if (role == "admin" || role == "adm")
                {
                    chamadosAtribuidosDT = Database.BuscarChamadosAtribuidos();
                }
                else if (role == "agente")
                {
                    chamadosAtribuidosDT = Database.BuscarChamadosAtribuidos(this.usuarioLogado.Nome);
                }
                else // (role == "usuario")
                {
                    // --- CORREÇÃO AQUI ---
                    chamadosAtribuidosDT = Database.BuscarMeusEncerrados(this.usuarioLogado.Nome);
                }

                var chamadosAtribuidos = Database.ConverterDataTableParaLista(chamadosAtribuidosDT);
                this.dgvChamadosAtribuidos.DataSource = chamadosAtribuidos;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar a segunda grade de chamados: " + ex.Message, "Erro Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Navegação entre Views (Painéis)
        private void MostrarPainel(Panel painelParaMostrar)
        {
            pnlDashboard.Visible = false;
            pnlAbrirChamado.Visible = false;
            pnlRelatorios.Visible = false;
            pnlTodosChamados.Visible = false;
            pnlConfiguracoes.Visible = false;
            pnlPerfil.Visible = false;

            if (pnlAtribuirChamado != null) pnlAtribuirChamado.Visible = false;
            if (pnlFiltros != null) pnlFiltros.Visible = false;

            if (pnlFiltrosEncerrados != null) pnlFiltrosEncerrados.Visible = false;

            if (painelParaMostrar != null)
            {
                painelParaMostrar.Visible = true;
            }
        }

        private void label3_Click(object sender, EventArgs e) // Home / Minhas Solicitações
        {
            MostrarPainel(pnlDashboard);
            CarregarChamadosNovos();
            CarregarChamadosAtribuidos();
        }

        private void label4_Click(object sender, EventArgs e) // Todos Chamados / Meus Chamados
        {
            MostrarPainel(pnlTodosChamados);
        }

        private void label5_Click(object sender, EventArgs e) // Relatórios
        {
            RelatoriosForm relatoriosForm = new RelatoriosForm();
            relatoriosForm.ShowDialog();
        }

        private void btnConfiguracoes_Click(object sender, EventArgs e)
        {
            MostrarPainel(pnlConfiguracoes);
        }

        // --- MÉTODO 'btnAbrirChamado_Click' ATUALIZADO ---
        private void btnAbrirChamado_Click(object sender, EventArgs e)
        {
            // --- CORREÇÃO AQUI ---
            // Limpa os campos e define o solicitante antes de mostrar o painel
            LimparCamposAbrirChamado();

            // Define o nome do solicitante automaticamente e o bloqueia
            txtSolicitanteChamado.Text = this.usuarioLogado.Nome;
            txtSolicitanteChamado.ForeColor = Color.Black;
            txtSolicitanteChamado.ReadOnly = true;

            // Define o email de contato automaticamente
            txtEmailContato.Text = this.usuarioLogado.Email;
            txtEmailContato.ForeColor = Color.Black;
            // --- FIM DA CORREÇÃO ---

            MostrarPainel(pnlAbrirChamado);
        }

        private void pictureBox5_Click(object sender, EventArgs e) // Perfil
        {
            MostrarPainel(pnlPerfil);
            PreencherCamposPerfil();
        }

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
        #endregion

        #region Lógica da Tela Abrir Chamado

        private void SetupAbrirChamadoPlaceholders() { /* ... */ }

        // --- MÉTODO 'btnConfirmarChamado_Click' ATUALIZADO ---
        private void btnConfirmarChamado_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTituloChamado.Text) || txtTituloChamado.Text == PlaceholderTitulo)
            {
                MessageBox.Show("Por favor, preencha todos os campos com asterisco (*).", "Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // --- CORREÇÃO AQUI ---
                // Garante que o nome do solicitante salvo é o do usuário logado,
                // e não o que estava no textbox (apesar de agora estar bloqueado).
                string solicitanteNome = this.usuarioLogado.Nome;
                // --- FIM DA CORREÇÃO ---

                Database.AbrirChamado(
                    txtTituloChamado.Text,
                    solicitanteNome, // <-- USA A VARIÁVEL CORRIGIDA
                    cmbPrioridadeChamado.Text,
                    cmbCategoriaChamado.Text,
                    txtEmailContato.Text,
                    txtDescricaoChamado.Text,
                    this.usuarioLogado.NomeEmpresa
                );

                LimparCamposAbrirChamado();
                CarregarChamadosNovos();
                CarregarChamadosAtribuidos();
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

        #region Lógica da Tela Meu Perfil (ATUALIZADA)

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

            if (lblPlaceholderFoto != null)
            {
                lblPlaceholderFoto.Click += picPerfilFoto_Click;
            }

            PreencherCamposPerfil();
        }

        private void PreencherCamposPerfil()
        {
            lblBoasVindas1.Text = this.usuarioLogado.Nome;

            txtPerfilNomeUsuario.Text = this.usuarioLogado.Login;
            if (string.IsNullOrWhiteSpace(txtPerfilNomeUsuario.Text))
            {
                txtPerfilNomeUsuario.Text = PlaceholderPerfilNomeUsuario;
                txtPerfilNomeUsuario.ForeColor = Color.Gray;
            }

            txtPerfilNomeCompleto.Text = this.usuarioLogado.Nome;
            txtPerfilEmail.Text = this.usuarioLogado.Email;

            txtPerfilTelefone.Text = this.usuarioLogado.Telefone;
            if (string.IsNullOrWhiteSpace(txtPerfilTelefone.Text))
            {
                txtPerfilTelefone.Text = PlaceholderPerfilTelefone;
                txtPerfilTelefone.ForeColor = Color.Gray;
            }

            string role = this.usuarioLogado.Role.ToLower();
            if (role == "admin" || role == "adm" || role == "agente")
            {
                txtPerfilArea.Text = "Help Desk";
            }
            else
            {
                txtPerfilArea.Text = "Usuário";
            }

            txtPerfilDataCadastro.Text = this.usuarioLogado.DataCadastro.ToString("dd/MM/yyyy");

            txtPerfilNomeUsuario.ReadOnly = false;
            txtPerfilEmail.ReadOnly = true;

            this.novaFotoPerfil = this.usuarioLogado.FotoPerfil;
            Image fotoAtual = BytesParaImagem(this.novaFotoPerfil);

            if (fotoAtual != null)
            {
                picPerfilFoto.Image = fotoAtual;
                if (lblPlaceholderFoto != null) lblPlaceholderFoto.Visible = false;
            }
            else
            {
                picPerfilFoto.Image = null;
                if (lblPlaceholderFoto != null) lblPlaceholderFoto.Visible = true;
            }

            if (lblPerfilCargo != null)
            {
                lblPerfilCargo.ForeColor = Color.White;
                lblPerfilCargo.Visible = true;
                switch (role)
                {
                    case "admin":
                    case "adm":
                        lblPerfilCargo.Text = "Administrador";
                        lblPerfilCargo.BackColor = Color.FromArgb(0, 122, 204);
                        break;
                    case "agente":
                        lblPerfilCargo.Text = "Agente";
                        lblPerfilCargo.BackColor = Color.FromArgb(40, 167, 69);
                        break;
                    default:
                        lblPerfilCargo.Text = "Usuário";
                        lblPerfilCargo.BackColor = Color.FromArgb(108, 117, 125);
                        break;
                }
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


        private void btnPerfilConfirmar_Click(object sender, EventArgs e)
        {
            try
            {
                string novoNome = txtPerfilNomeCompleto.Text;
                string novoTelefone = txtPerfilTelefone.Text;
                if (novoTelefone == PlaceholderPerfilTelefone) novoTelefone = "";

                string novoLogin = txtPerfilNomeUsuario.Text.Trim();

                if (string.IsNullOrWhiteSpace(novoLogin) || novoLogin == PlaceholderPerfilNomeUsuario)
                {
                    MessageBox.Show("O campo 'Nome de Usuário (Login)' não pode ficar vazio.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (novoLogin.Length < 3)
                {
                    MessageBox.Show("O 'Nome de Usuário (Login)' deve ter pelo menos 3 caracteres.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                novoLogin = Regex.Replace(novoLogin.ToLower(), @"[^a-z0-9_.-]+", "");
                txtPerfilNomeUsuario.Text = novoLogin;


                Database.AtualizarPerfilUsuario(
                    this.usuarioLogado.Email,
                    novoNome,
                    novoTelefone,
                    this.novaFotoPerfil,
                    novoLogin
                );

                this.usuarioLogado.Nome = novoNome;
                this.usuarioLogado.Telefone = novoTelefone;
                this.usuarioLogado.FotoPerfil = this.novaFotoPerfil;
                this.usuarioLogado.Login = novoLogin;

                lblBoasVindas.Text = "Olá, " + this.usuarioLogado.Nome.Split(' ')[0];
                MessageBox.Show("Perfil atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MostrarPainel(pnlDashboard);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Login"))
                {
                    MessageBox.Show(ex.Message, "Erro ao Salvar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Erro ao salvar as alterações do perfil: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnPerfilCancelar_Click(object sender, EventArgs e)
        {
            PreencherCamposPerfil();
            MostrarPainel(pnlDashboard);
        }
        #endregion

        #region Estilos e Eventos de Grid (ATUALIZADO)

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
                    case "media":
                    case "média":
                        corTag = Color.FromArgb(255, 220, 0); corTexto = Color.Black; break;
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
                    case "media":
                    case "média":
                        corTag = Color.FromArgb(255, 220, 0); corTexto = Color.Black; break;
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

        // --- MÉTODO 'DataBindingComplete' (Grid 1) ATUALIZADO ---
        private void dgvNovosChamados_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            try
            {
                string role = this.usuarioLogado.Role.ToLower();

                // --- [CORREÇÃO] Lógica de layout separada por Role ---

                if (role == "usuario")
                {
                    // --- 1. LAYOUT DO USUÁRIO (Baseado na imagem 174d48.png) ---

                    // Colunas de Largura Fixa
                    if (dgvNovosChamados.Columns["colId"] != null) { dgvNovosChamados.Columns["colId"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet; dgvNovosChamados.Columns["colId"].Width = 50; }
                    if (dgvNovosChamados.Columns["colprioridade"] != null) { dgvNovosChamados.Columns["colprioridade"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet; dgvNovosChamados.Columns["colprioridade"].Width = 100; }
                    if (dgvNovosChamados.Columns["colStatus"] != null) { dgvNovosChamados.Columns["colStatus"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet; dgvNovosChamados.Columns["colStatus"].Width = 100; }
                    if (dgvNovosChamados.Columns["colData"] != null) { dgvNovosChamados.Columns["colData"].DataPropertyName = "Data"; dgvNovosChamados.Columns["colData"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet; dgvNovosChamados.Columns["colData"].Width = 90; dgvNovosChamados.Columns["colData"].DefaultCellStyle.Format = "dd/MM/yyyy"; }

                    // Colunas de Preenchimento (Fill)
                    if (dgvNovosChamados.Columns["colTitulo"] != null) { dgvNovosChamados.Columns["colTitulo"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; }
                    if (dgvNovosChamados.Columns["colCategoria"] != null) { dgvNovosChamados.Columns["colCategoria"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; }

                    // Colunas Ocultas para o Usuário
                    if (dgvNovosChamados.Columns["colEmpresa"] != null) dgvNovosChamados.Columns["colEmpresa"].Visible = false;
                    if (dgvNovosChamados.Columns["colSolicitante"] != null) dgvNovosChamados.Columns["colSolicitante"].Visible = false;
                    if (dgvNovosChamados.Columns["colQuemAtuou1"] != null) dgvNovosChamados.Columns["colQuemAtuou1"].Visible = false;
                    if (dgvNovosChamados.Columns["colAtribuirBotao"] != null) dgvNovosChamados.Columns["colAtribuirBotao"].Visible = false;
                }
                else // (role == "admin" || role == "agente")
                {
                    // --- 2. LAYOUT DO ADMIN/AGENTE (Baseado na imagem 15f7e5.png) ---

                    // Colunas de Largura Fixa
                    if (dgvNovosChamados.Columns["colId"] != null) { dgvNovosChamados.Columns["colId"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet; dgvNovosChamados.Columns["colId"].Width = 50; }
                    if (dgvNovosChamados.Columns["colprioridade"] != null) { dgvNovosChamados.Columns["colprioridade"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet; dgvNovosChamados.Columns["colprioridade"].Width = 100; }
                    if (dgvNovosChamados.Columns["colStatus"] != null) { dgvNovosChamados.Columns["colStatus"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet; dgvNovosChamados.Columns["colStatus"].Width = 100; }
                    if (dgvNovosChamados.Columns["colData"] != null) { dgvNovosChamados.Columns["colData"].DataPropertyName = "Data"; dgvNovosChamados.Columns["colData"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet; dgvNovosChamados.Columns["colData"].Width = 90; dgvNovosChamados.Columns["colData"].DefaultCellStyle.Format = "dd/MM/yyyy"; }

                    // Botão de Ação (fixo)
                    if (dgvNovosChamados.Columns["colAtribuirBotao"] != null)
                    {
                        dgvNovosChamados.Columns["colAtribuirBotao"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;
                        DataGridViewButtonColumn btnColumn = dgvNovosChamados.Columns["colAtribuirBotao"] as DataGridViewButtonColumn;
                        if (btnColumn != null)
                        {
                            if (role == "admin" || role == "adm") { btnColumn.Text = "Selecione"; btnColumn.Width = 100; }
                            else if (role == "agente") { btnColumn.Text = "Pegar"; btnColumn.Width = 90; }
                            btnColumn.UseColumnTextForButtonValue = true;
                        }
                    }

                    // Colunas de Preenchimento (Fill)
                    if (dgvNovosChamados.Columns["colTitulo"] != null) { dgvNovosChamados.Columns["colTitulo"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; }
                    if (dgvNovosChamados.Columns["colCategoria"] != null) { dgvNovosChamados.Columns["colCategoria"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; }
                    if (dgvNovosChamados.Columns["colEmpresa"] != null) { dgvNovosChamados.Columns["colEmpresa"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; }
                    if (dgvNovosChamados.Columns["colSolicitante"] != null) { dgvNovosChamados.Columns["colSolicitante"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; }

                    // Colunas Ocultas para Admin/Agente
                    if (dgvNovosChamados.Columns["colQuemAtuou1"] != null) dgvNovosChamados.Columns["colQuemAtuou1"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao ajustar colunas de Novos Chamados: " + ex.Message);
            }
        }

        // --- MÉTODO 'DataBindingComplete' (Grid 2) ATUALIZADO ---
        private void dgvChamadosAtribuidos_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            try
            {
                string role = this.usuarioLogado.Role.ToLower();

                // --- [CORREÇÃO] Aplicando a mesma lógica da Tabela 1 ---

                // 1. Define as colunas que terão LARGURA FIXA (tags, datas, IDs)
                if (dgvChamadosAtribuidos.Columns["colId2"] != null)
                {
                    dgvChamadosAtribuidos.Columns["colId2"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;
                    dgvChamadosAtribuidos.Columns["colId2"].Width = 50;
                }
                if (dgvChamadosAtribuidos.Columns["colPrioridade2"] != null)
                {
                    dgvChamadosAtribuidos.Columns["colPrioridade2"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;
                    dgvChamadosAtribuidos.Columns["colPrioridade2"].Width = 100;
                }
                if (dgvChamadosAtribuidos.Columns["colStatus2"] != null)
                {
                    dgvChamadosAtribuidos.Columns["colStatus2"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;
                    dgvChamadosAtribuidos.Columns["colStatus2"].Width = 110;
                }
                if (dgvChamadosAtribuidos.Columns["colData2"] != null)
                {
                    dgvChamadosAtribuidos.Columns["colData2"].DataPropertyName = "Data";
                    dgvChamadosAtribuidos.Columns["colData2"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;
                    dgvChamadosAtribuidos.Columns["colData2"].Width = 100;
                    dgvChamadosAtribuidos.Columns["colData2"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                if (dgvChamadosAtribuidos.Columns["colAvaliacao"] != null)
                {
                    dgvChamadosAtribuidos.Columns["colAvaliacao"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;
                    dgvChamadosAtribuidos.Columns["colAvaliacao"].Width = 100;
                }

                // 2. Define as colunas de TEXTO que vão preencher o espaço
                //    (Elas vão dividir o espaço restante igualmente)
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
                if (dgvChamadosAtribuidos.Columns["colAtribuicao2"] != null)
                {
                    dgvChamadosAtribuidos.Columns["colAtribuicao2"].DataPropertyName = "AtribuidoA";
                    dgvChamadosAtribuidos.Columns["colAtribuicao2"].HeaderText = "Quem Atuou";
                    dgvChamadosAtribuidos.Columns["colAtribuicao2"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }

                // --- [FIM DA CORREÇÃO] ---


                // --- LÓGICA DE VISIBILIDADE DE COLUNAS (Grid 2) ---
                if (role == "usuario")
                {
                    if (dgvChamadosAtribuidos.Columns["colEmpresa2"] != null) dgvChamadosAtribuidos.Columns["colEmpresa2"].Visible = true;
                    if (dgvChamadosAtribuidos.Columns["colSolicitante2"] != null) dgvChamadosAtribuidos.Columns["colSolicitante2"].Visible = false;
                    if (dgvChamadosAtribuidos.Columns["colAvaliacao"] != null) dgvChamadosAtribuidos.Columns["colAvaliacao"].Visible = true;
                }
                else
                {
                    if (dgvChamadosAtribuidos.Columns["colEmpresa2"] != null) dgvChamadosAtribuidos.Columns["colEmpresa2"].Visible = true;
                    if (dgvChamadosAtribuidos.Columns["colSolicitante2"] != null) dgvChamadosAtribuidos.Columns["colSolicitante2"].Visible = true;
                    if (dgvChamadosAtribuidos.Columns["colAvaliacao"] != null) dgvChamadosAtribuidos.Columns["colAvaliacao"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao ajustar colunas de Chamados Atribuídos: " + ex.Message);
            }
        }

        #endregion

        #region Lógica de Atribuição (Admin/Agente)

        private void dgvNovosChamados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string role = this.usuarioLogado.Role.ToLower();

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
            else if (role == "agente")
            {
                if (e.ColumnIndex < 0) return;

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
                        CarregarChamadosNovos();
                        CarregarChamadosAtribuidos();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao atribuir o chamado: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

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

        private void btnAtribuirAplicar_Click(object sender, EventArgs e)
        {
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
                string profissionalSelecionado = lstAtribuirProfissional.Text;
                string novoStatus = cmbAtribuirStatus.Text;
                int idChamado = _idChamadoParaAtribuir;

                Database.AtribuirChamado(idChamado, profissionalSelecionado, novoStatus);

                CarregarChamadosNovos();
                CarregarChamadosAtribuidos();

                LimparEFecharPainelAtribuir();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao aplicar a atribuição: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAtribuirCancelar_Click(object sender, EventArgs e)
        {
            LimparEFecharPainelAtribuir();
        }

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

            pnlAtribuirChamado.Visible = false;
        }

        private void dgvNovosChamados_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // Lógica movida para dgvNovosChamados_CellClick
        }

        #endregion

        #region Lógica de Filtros (Admin/Agente e Usuário)

        private void CarregarComboBoxFiltro(ComboBox cmb, string coluna)
        {
            try
            {
                DataTable dtValores = Database.BuscarValoresUnicos(coluna);

                DataRow dr = dtValores.NewRow();
                dr[coluna] = "Selecione";
                dtValores.Rows.InsertAt(dr, 0);

                if (coluna == "Avaliacao")
                {
                    foreach (DataRow row in dtValores.Rows)
                    {
                        if (row[coluna].ToString() == "-")
                        {
                            row[coluna] = "Sem Avaliação";
                        }
                    }
                }

                cmb.DataSource = dtValores;
                cmb.DisplayMember = coluna;
                cmb.ValueMember = coluna;
                cmb.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar filtro {coluna}: {ex.Message}");
            }
        }

        // --- MÉTODO 'lblFiltros_Click' ATUALIZADO ---
        private void lblFiltros_Click(object sender, EventArgs e)
        {
            string role = this.usuarioLogado.Role.ToLower();

            if (role == "admin" || role == "agente")
            {
                // --- Lógica do ADMIN / AGENTE ---
                if (pnlFiltrosEncerrados != null) pnlFiltrosEncerrados.Visible = false; // Esconde o outro
                try
                {
                    CarregarComboBoxFiltro(cmbFiltroPrioridade, "Prioridade");
                    CarregarComboBoxFiltro(cmbFiltroCategoria, "Categoria");
                    CarregarComboBoxFiltro(cmbFiltroSolicitante, "Solicitante");
                    CarregarComboBoxFiltro(cmbFiltroStatus, "Status");
                    CarregarComboBoxFiltro(cmbFiltroEmpresa, "NomeEmpresa");
                    CarregarComboBoxFiltro(cmbFiltroQuemAtuou, "AtribuidoA");

                    isDataFiltroSelecionada = false;
                    dtpFiltroData.CustomFormat = "Insira as datas";
                    dtpFiltroData.Value = DateTime.Now;

                    pnlFiltros.Visible = true;
                    pnlFiltros.BringToFront();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao abrir o painel de filtros (Admin): " + ex.Message);
                }
            }
            else // (role == "usuario")
            {
                // --- Lógica do USUÁRIO (Novo Painel) ---
                if (pnlFiltros != null) pnlFiltros.Visible = false; // Esconde o outro
                try
                {
                    CarregarComboBoxFiltro(cmbFiltroEncPrioridade, "Prioridade");
                    CarregarComboBoxFiltro(cmbFiltroEncCategoria, "Categoria");
                    CarregarComboBoxFiltro(cmbFiltroEncQuemAtuou, "AtribuidoA");
                    CarregarComboBoxFiltro(cmbFiltroEncAvaliacao, "Avaliacao");

                    isDataFiltroEncSelecionada = false;
                    dtpFiltroEncData.CustomFormat = "Insira as datas";
                    dtpFiltroEncData.Value = DateTime.Now;

                    pnlFiltrosEncerrados.Visible = true;
                    pnlFiltrosEncerrados.BringToFront();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao abrir o painel de filtros (Usuário). Verifique se os controles (pnlFiltrosEncerrados, cmbFiltroEnc...) foram criados no Designer.\n\nErro: " + ex.Message);
                }
            }
        }

        // --- Filtros do ADMIN/AGENTE ---
        private void btnFiltroAplicar_Click(object sender, EventArgs e)
        {
            try
            {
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

                DataTable dtFiltrado = Database.BuscarChamadosAtribuidosFiltrados(
                    prioridade, categoria, solicitante, status, empresa, quemAtuou, data);

                dgvChamadosAtribuidos.DataSource = Database.ConverterDataTableParaLista(dtFiltrado);
                pnlFiltros.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao aplicar filtros (Admin): " + ex.Message);
            }
        }

        private void btnFiltroLimpar_Click(object sender, EventArgs e)
        {
            cmbFiltroPrioridade.SelectedIndex = 0;
            cmbFiltroCategoria.SelectedIndex = 0;
            cmbFiltroSolicitante.SelectedIndex = 0;
            cmbFiltroStatus.SelectedIndex = 0;
            cmbFiltroEmpresa.SelectedIndex = 0;
            cmbFiltroQuemAtuou.SelectedIndex = 0;

            isDataFiltroSelecionada = false;
            dtpFiltroData.CustomFormat = "Insira as datas";
            dtpFiltroData.Value = DateTime.Now;

            CarregarChamadosAtribuidos(); // Recarrega a lista original
            pnlFiltros.Visible = false;
        }

        private void dtpFiltroData_ValueChanged(object sender, EventArgs e)
        {
            isDataFiltroSelecionada = true;
            dtpFiltroData.CustomFormat = "dd/MM/yyyy";
        }

        private void dtpFiltroData_Enter(object sender, EventArgs e)
        {
            dtpFiltroData.CustomFormat = "dd/MM/yyyy";
        }


        // --- [NOVA SEÇÃO] Filtros do USUÁRIO (pnlFiltrosEncerrados) ---
        #region Filtros do Usuário (Encerrados)

        private void btnFiltroEncAplicar_Click(object sender, EventArgs e)
        {
            try
            {
                string prioridade = (cmbFiltroEncPrioridade.SelectedIndex > 0) ? cmbFiltroEncPrioridade.Text : "";
                string categoria = (cmbFiltroEncCategoria.SelectedIndex > 0) ? cmbFiltroEncCategoria.Text : "";
                string quemAtuou = (cmbFiltroEncQuemAtuou.SelectedIndex > 0) ? cmbFiltroEncQuemAtuou.Text : "";
                string avaliacao = (cmbFiltroEncAvaliacao.SelectedIndex > 0) ? cmbFiltroEncAvaliacao.Text : "";

                DateTime? data = null;
                if (isDataFiltroEncSelecionada)
                {
                    data = dtpFiltroEncData.Value;
                }

                DataTable dtFiltrado = Database.BuscarChamadosEncerradosFiltrados(
                    this.usuarioLogado.Nome,
                    prioridade, categoria, quemAtuou, avaliacao, data);

                dgvChamadosAtribuidos.DataSource = Database.ConverterDataTableParaLista(dtFiltrado);

                pnlFiltrosEncerrados.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao aplicar filtros (Usuário): " + ex.Message);
            }
        }

        private void lnkFiltroEncLimpar_Click(object sender, EventArgs e)
        {
            cmbFiltroEncPrioridade.SelectedIndex = 0;
            cmbFiltroEncCategoria.SelectedIndex = 0;
            cmbFiltroEncQuemAtuou.SelectedIndex = 0;
            cmbFiltroEncAvaliacao.SelectedIndex = 0;

            isDataFiltroEncSelecionada = false;
            dtpFiltroEncData.CustomFormat = "Insira as datas";
            dtpFiltroEncData.Value = DateTime.Now;

            CarregarChamadosAtribuidos();

            pnlFiltrosEncerrados.Visible = false;
        }

        private void dtpFiltroEncData_ValueChanged(object sender, EventArgs e)
        {
            isDataFiltroEncSelecionada = true;
            dtpFiltroEncData.CustomFormat = "dd/MM/yyyy";
        }

        private void dtpFiltroEncData_Enter(object sender, EventArgs e)
        {
            dtpFiltroEncData.CustomFormat = "dd/MM/yyyy";
        }

        #endregion
        // --- [FIM DA NOVA SEÇÃO] ---

        #endregion

        #region Correções Finais (BytesParaImagem, etc.)

        private Image BytesParaImagem(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return null;
            using (var ms = new MemoryStream(bytes))
            {
                return Image.FromStream(ms);
            }
        }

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

                    if (lblPlaceholderFoto != null) lblPlaceholderFoto.Visible = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao carregar a imagem: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.novaFotoPerfil = this.usuarioLogado.FotoPerfil;
                    picPerfilFoto.Image = BytesParaImagem(this.novaFotoPerfil);

                    if (lblPlaceholderFoto != null) lblPlaceholderFoto.Visible = (picPerfilFoto.Image == null);
                }
            }
        }
        #endregion

        #region Eventos Vazios (Compatibilidade - CORRIGIDO)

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

        // --- CORRIGIDO ---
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

        // Eventos de clique do PictureBox (agora chamam o label/botão correto)
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (btnConfiguracoes != null)
                btnConfiguracoes_Click(sender, e);
        }
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if (btnAbrirChamado != null)
                btnAbrirChamado_Click(sender, e);
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            if (lblFiltros != null)
                lblFiltros_Click(sender, e);
        }

        private void dgvNovosChamados_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dgvChamadosAtribuidos_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void openFileDialog1_FileOk(object sender, CancelEventArgs e) { }
        private void label13_Click(object sender, EventArgs e) { }
        private void lblBoasVindas_Click(object sender, EventArgs e) { }
        private void pnlPerfil_Paint(object sender, PaintEventArgs e) { }
        private void lblBoasVindas1_Click(object sender, EventArgs e) { }
        private void pnlAtribuirChamado_Paint(object sender, PaintEventArgs e) { }
        private void lblPlaceholderFoto_Click(object sender, EventArgs e) { }

        #endregion
    }
}