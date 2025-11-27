using SistemaLogin.Data;
using SistemaLogin.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Net.Http; // Para fazer a chamada de API
using Newtonsoft.Json;  // Para ler o JSON
using System.Text;      // Para formatar o JSON



namespace SistemaLogin
{
    public partial class TelaPrincipal : Form
    {
        // --- Variáveis do Visualizador de Imagem (Overlay) ---
        private Panel pnlOverlayImagem;      // O fundo escuro
        private PictureBox picImagemFull;    // A imagem grande
        private Button btnFecharOverlay;     // Botão X
        private float _zoomAtual = 1.0f;     // Nível do zoom
        private Image _imagemOriginalOverlay; // Guarda a imagem original para recálculo
        private Point _posicaoArrasto;       // Para arrastar a imagem (opcional, mas bom ter)
        private bool _arrastando = false;

        private UsuarioLogado usuarioLogado;
        private int _idChamadoParaEditar = -1; 
        private byte[] novaFotoPerfil = null;
        private int _idChamadoParaAtribuir = -1;
        private bool isDataFiltroSelecionada = false;
        private bool isDataFiltroEncSelecionada = false; // (Para o filtro do usuário)
        private Chamado _chamadoAbertoAtualmente = null;
        private List<string> _listaAnexos = new List<string>();
        private static readonly HttpClient httpClient = new HttpClient();
        private const string apiKey = "AIzaSyAfPOH3BIiHSIlOtv_DN818gfdXu2aGIiE";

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

        // Adições/alterações para filtro da tela "Todos os Chamados"
        private List<Chamado> _todosChamadosCache = null;
        private List<UsuarioListado> _todosUsuariosCache = null;
        private bool isTdsDataSelecionada = false;


        // --- ADIÇÃO PARA SEUS NOVOS FILTROS ---
        private bool isTdsDataConfiguracoesSelecionada = false;


        public TelaPrincipal(UsuarioLogado usuario)
        {

            if (dtpFiltroEncData != null)
            {
                dtpFiltroEncData.ShowCheckBox = true; // Mostra a caixinha
                dtpFiltroEncData.Checked = false;     // Começa desmarcado (sem filtro)
            }

            if (dtpFiltroData != null)
            {
                dtpFiltroData.ShowCheckBox = true; // Mostra a caixinha
                dtpFiltroData.Checked = false;     // Começa desmarcado
            }

            InitializeComponent();

            InicializarIA();

            ConfigurarVisualizadorOverlay();

            dgvChamadosAtribuidos.CellClick += dgvChamadosAtribuidos_CellClick;
            slaTimer.Tick += slaTimer_Tick;
            txtChatIAResposta.KeyDown += txtChatIAResposta_KeyDown;

            this.usuarioLogado = usuario;
            SetupPermissoes();

            dgvNovosChamados.AutoGenerateColumns = false;
            dgvChamadosAtribuidos.AutoGenerateColumns = false;

            SetupGridStyles(dgvNovosChamados);
            SetupGridStyles(dgvChamadosAtribuidos);


            dgvNovosChamados.DataBindingComplete += dgvNovosChamados_DataBindingComplete;
            dgvChamadosAtribuidos.DataBindingComplete += dgvChamadosAtribuidos_DataBindingComplete;
            // ### ADIÇÃO 1: Ligar o evento de clique para abrir a conversa ###
            dgvChamadosAtribuidos.CellClick += dgvChamadosAtribuidos_CellClick;

            lblBoasVindas.Text = "Olá, " + this.usuarioLogado.Nome.Split(' ')[0];

            // --- CARREGAMENTO CORRIGIDO ---
            MostrarPainel(pnlDashboard);
            CarregarChamadosNovos();
            CarregarChamadosAtribuidos();
            // --- FIM DA CORREÇÃO ---

            SetupAbrirChamadoPlaceholders();
            SetupPerfilPlaceholders();

            // Setup e mapeamento para a grid "Todos os Chamados" (ORIGINAL)
            SetupGridStyles(dgvTodosOsChamados);
            dgvTodosOsChamados.AutoGenerateColumns = false;

            // Mapeie as colunas para as propriedades do seu model Chamado
            if (dgvTodosOsChamados.Columns["ColunID"] != null) dgvTodosOsChamados.Columns["ColunID"].DataPropertyName = "ID";
            if (dgvTodosOsChamados.Columns["ColunTitulo"] != null) dgvTodosOsChamados.Columns["ColunTitulo"].DataPropertyName = "Titulo";
            if (dgvTodosOsChamados.Columns["ColunPrioridade"] != null) dgvTodosOsChamados.Columns["ColunPrioridade"].DataPropertyName = "Prioridade";
            if (dgvTodosOsChamados.Columns["ColunCategoria"] != null) dgvTodosOsChamados.Columns["ColunCategoria"].DataPropertyName = "Categoria";
            if (dgvTodosOsChamados.Columns["ColunStatus"] != null) dgvTodosOsChamados.Columns["ColunStatus"].DataPropertyName = "Status";
            if (dgvTodosOsChamados.Columns["ColunData"] != null)
            {
                dgvTodosOsChamados.Columns["ColunData"].DataPropertyName = "Data"; // ou "DataCriacao" se for esse nome
                dgvTodosOsChamados.Columns["ColunData"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvTodosOsChamados.Columns["ColunNomeEmpresa"] != null) dgvTodosOsChamados.Columns["ColunNomeEmpresa"].DataPropertyName = "NomeEmpresa";
            if (dgvTodosOsChamados.Columns["ColunSolicitante"] != null) dgvTodosOsChamados.Columns["ColunSolicitante"].DataPropertyName = "Solicitante";
            if (dgvTodosOsChamados.Columns["colunAtribuidoA"] != null) dgvTodosOsChamados.Columns["colunAtribuidoA"].DataPropertyName = "AtribuidoA";

            // GARANTIA: painel de filtros "Todos os Chamados" começa oculto
            if (pnlFiltrosTodosOsChamados != null) pnlFiltrosTodosOsChamados.Visible = false;

            // Marca quando o usuário escolhe uma data no filtro (ORIGINAL)
            if (TdsDataTime != null) TdsDataTime.ValueChanged += (s, e) => isTdsDataSelecionada = true;

            // 1. Aplica o mesmo estilo à sua nova tabela
            if (dgvConfiguracoesTodosOsChamados != null)
            {
                SetupGridStyles(dgvConfiguracoesTodosOsChamados);
                dgvConfiguracoesTodosOsChamados.AutoGenerateColumns = false;
                // 2. Liga o evento de pintura (para colorir as tags)
                dgvConfiguracoesTodosOsChamados.CellPainting += dgvFiltrosConfiguracoesTodosOsChamados_CellPainting;

                // 3. Mapeie as colunas da SUA NOVA tabela (Assumindo que os nomes no Designer são os mesmos)
                //    Se os nomes das colunas forem diferentes (ex: "ColunIDConfig"), ajuste aqui.
                string colID = "ColunID1";
                string colTitulo = "ColunTitulo1";
                string colPrioridade = "ColunPrioridade1";
                string colCategoria = "ColunCategoria1";
                string colStatus = "ColunStatus1";
                string colData = "ColunData1";
                string colEmpresa = "ColunNomeEmpresa1";
                string colSolicitante = "ColunSolicitante1";
                string colAtribuidoA = "colunAtribuidoA1";

                // --- Início da Lógica de Mapeamento ---
                if (dgvConfiguracoesTodosOsChamados.Columns[colID] != null) dgvConfiguracoesTodosOsChamados.Columns[colID].DataPropertyName = "ID";
                if (dgvConfiguracoesTodosOsChamados.Columns[colTitulo] != null) dgvConfiguracoesTodosOsChamados.Columns[colTitulo].DataPropertyName = "Titulo";
                if (dgvConfiguracoesTodosOsChamados.Columns[colPrioridade] != null) dgvConfiguracoesTodosOsChamados.Columns[colPrioridade].DataPropertyName = "Prioridade";
                if (dgvConfiguracoesTodosOsChamados.Columns[colCategoria] != null) dgvConfiguracoesTodosOsChamados.Columns[colCategoria].DataPropertyName = "Categoria";
                if (dgvConfiguracoesTodosOsChamados.Columns[colStatus] != null) dgvConfiguracoesTodosOsChamados.Columns[colStatus].DataPropertyName = "Status";
                if (dgvConfiguracoesTodosOsChamados.Columns[colData] != null)
                {
                    dgvConfiguracoesTodosOsChamados.Columns[colData].DataPropertyName = "Data";
                    dgvConfiguracoesTodosOsChamados.Columns[colData].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                if (dgvConfiguracoesTodosOsChamados.Columns[colEmpresa] != null) dgvConfiguracoesTodosOsChamados.Columns[colEmpresa].DataPropertyName = "NomeEmpresa";
                if (dgvConfiguracoesTodosOsChamados.Columns[colSolicitante] != null) dgvConfiguracoesTodosOsChamados.Columns[colSolicitante].DataPropertyName = "Solicitante";
                if (dgvConfiguracoesTodosOsChamados.Columns[colAtribuidoA] != null) dgvConfiguracoesTodosOsChamados.Columns[colAtribuidoA].DataPropertyName = "AtribuidoA";
            }

            if (dgvTodosOsUsuariosConf != null)
            {
                SetupGridStyles(dgvTodosOsUsuariosConf); // Reutiliza seu método de estilos
                dgvTodosOsUsuariosConf.AutoGenerateColumns = false;

                // Mapeia as colunas (use os nomes que você deu no Designer na Etapa 2)
                if (dgvTodosOsUsuariosConf.Columns["colNomeUsuario"] != null) dgvTodosOsUsuariosConf.Columns["colNomeUsuario"].DataPropertyName = "Nome";
                if (dgvTodosOsUsuariosConf.Columns["colEmailUsuario"] != null) dgvTodosOsUsuariosConf.Columns["colEmailUsuario"].DataPropertyName = "Email";
                if (dgvTodosOsUsuariosConf.Columns["colTelefoneUsuario"] != null) dgvTodosOsUsuariosConf.Columns["colTelefoneUsuario"].DataPropertyName = "Telefone";
                if (dgvTodosOsUsuariosConf.Columns["colEmpresaUsuario"] != null) dgvTodosOsUsuariosConf.Columns["colEmpresaUsuario"].DataPropertyName = "NomeEmpresa";
                if (dgvTodosOsUsuariosConf.Columns["colStatusUsuario"] != null) dgvTodosOsUsuariosConf.Columns["colStatusUsuario"].DataPropertyName = "Status";

                // Adicione o evento de pintura de célula para colorir o Status
                dgvTodosOsUsuariosConf.CellPainting += dgvTodosOsUsuariosConf_CellPainting;
            }

            if (cmbFiltroStatusUsuario != null)
            {
                cmbFiltroStatusUsuario.Items.Clear();
                cmbFiltroStatusUsuario.Items.Add("Todos"); // Opção para limpar o filtro
                cmbFiltroStatusUsuario.Items.Add("Ativo");
                cmbFiltroStatusUsuario.Items.Add("Inativo");
                cmbFiltroStatusUsuario.SelectedIndex = 0; // Deixa "Todos" selecionado
            }

      

            // 4. Liga o evento do SEU NOVO campo de data
            if (TdsDataTimeConfiguracoes != null) TdsDataTimeConfiguracoes.ValueChanged += (s, e) => isTdsDataConfiguracoesSelecionada = true;

            // 5. Garante que SEU NOVO painel de filtros comece oculto
            if (pnlFiltrosConfiguracoesTodosOsChamados != null) pnlFiltrosConfiguracoesTodosOsChamados.Visible = false;

            // ####################################################################


            if (this.pnlHeader != null)
            {
                this.pnlHeader.Dock = DockStyle.Top;
                this.pnlHeader.BringToFront();
            }

            if (this.pnlRelatoriosForm != null && this.pnlRelatorios != null)
            {
                try
                {
                    var currentParent = this.pnlRelatoriosForm.Parent;
                    if (currentParent != null && currentParent.Controls.Contains(this.pnlRelatoriosForm))
                    {
                        currentParent.Controls.Remove(this.pnlRelatoriosForm);
                    }
                    this.pnlRelatorios.Controls.Add(this.pnlRelatoriosForm);
                    this.pnlRelatoriosForm.Dock = DockStyle.Fill;
                    this.pnlRelatoriosForm.BringToFront();
                }
                catch
                {
                    // se algo falhar aqui, não quebra inicialização — o designer permanece intacto
                }

            }
        }


        #region Permissões, Carregamento e Navegação

        private void SetupPermissoes()
        {
            string role = this.usuarioLogado.Role.ToLower();
            dgvNovosChamados.EditMode = DataGridViewEditMode.EditOnEnter;

            Label lblTituloUsuario = this.Controls.Find("lblTituloUsuario", true).FirstOrDefault() as Label;
            Panel pnlFiltrosUsuario = this.Controls.Find("pnlFiltrosUsuario", true).FirstOrDefault() as Panel;
            Label lblGrid1Titulo = label6;
            Label lblGrid2Titulo = label13;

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
                    if (lblRelatorios != null) lblRelatorios.Visible = true;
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
                    if (lblRelatorios != null) lblRelatorios.Visible = true;
                    break;

                default: // "usuario"
                    if (label3 != null) label3.Text = "Minhas Solicitações";
                    if (label4 != null) label4.Visible = false;
                    if (lblRelatorios != null) lblRelatorios.Visible = false;
                    if (btnConfiguracoes != null) btnConfiguracoes.Visible = false;
                    if (pictureBox2 != null) pictureBox2.Visible = false;
                    if (lblTituloUsuario != null) lblTituloUsuario.Visible = true;
                    if (pnlFiltrosUsuario != null) pnlFiltrosUsuario.Visible = true;
                    if (lblFiltros != null) lblFiltros.Visible = true;
                    if (pictureBox9 != null) pictureBox9.Visible = true;
                    if (lblGrid1Titulo != null) lblGrid1Titulo.Text = "Minhas Solicitações";
                    if (lblGrid2Titulo != null) lblGrid2Titulo.Text = "Encerrados";
                    dgvChamadosAtribuidos.Visible = true;
                    if (dgvNovosChamados.Columns["colAtribuirBotao"] != null) dgvNovosChamados.Columns["colAtribuirBotao"].Visible = false;
                    if (dgvNovosChamados.Columns["colAtribuirCombo"] != null) dgvNovosChamados.Columns["colAtribuirCombo"].Visible = false;
                    break;
            }
        }

        private void CarregarChamadosNovos()
        {
            try
            {
                DataTable chamadosDT;
                string role = this.usuarioLogado.Role.ToLower();

                if (role == "usuario")
                {
                    chamadosDT = Database.BuscarMinhasSolicitacoes(this.usuarioLogado.Nome);
                }
                else
                {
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

        // ####################################################################
        // ###                                                              ###
        // ###      MÉTODO 'MostrarPainel' CORRIGIDO PARA EVITAR PISCAR     ###
        // ###                                                              ###
        // ####################################################################
        private void MostrarPainel(Panel painelParaMostrar)
        {

            slaTimer.Stop();

            // Se for um painel novo, primeiro escondemos todos os outros painéis de tela
            pnlDashboard.Visible = false;
            pnlAbrirChamado.Visible = false;
            pnlRelatorios.Visible = false;
            pnlTodosOsChamados.Visible = false;
            pnlConfiguracoes.Visible = false;
            pnlPerfil.Visible = false;
            pnlEditarUsuarios.Visible = false;
            pnlEditarChamados.Visible = false; 
            if (pnlConversaUsuario != null) pnlConversaUsuario.Visible = false;
            if (pnlChatIA != null) pnlChatIA.Visible = false;
            // ### ADICIONE ESTA LINHA AQUI ###
            if (pnlConversaUsuario != null) pnlConversaUsuario.Visible = false;
            // ##################################


            // Esconde também os painéis "flutuantes" (filtros, etc.)
            if (pnlAtribuirChamado != null) pnlAtribuirChamado.Visible = false;

            // Se o painel que queremos mostrar for nulo, não faz nada
            if (painelParaMostrar == null)
            {
                return;
            }

            // Se o painel que queremos mostrar JÁ ESTÁ VISÍVEL, não fazemos nada.
            // Isso impede o "piscar" que quebra o layout.
            if (painelParaMostrar.Visible)
            {
                return;
            }

            // Se for um painel novo, primeiro escondemos todos os outros painéis de tela
            pnlDashboard.Visible = false;
            pnlAbrirChamado.Visible = false;
            pnlRelatorios.Visible = false;
            pnlTodosOsChamados.Visible = false;
            pnlConfiguracoes.Visible = false;
            pnlPerfil.Visible = false;

            // Esconde também os painéis "flutuantes" (filtros, etc.)
            if (pnlAtribuirChamado != null) pnlAtribuirChamado.Visible = false;
            if (pnlFiltros != null) pnlFiltros.Visible = false;
            if (pnlFiltrosEncerrados != null) pnlFiltrosEncerrados.Visible = false;
            if (pnlFiltrosTodosOsChamados != null) pnlFiltrosTodosOsChamados.Visible = false;
            // Adiciona o SEU NOVO painel de filtros aqui também
            if (pnlFiltrosConfiguracoesTodosOsChamados != null) pnlFiltrosConfiguracoesTodosOsChamados.Visible = false;


            // Agora, finalmente, mostra o painel que queremos
            painelParaMostrar.Visible = true;
            painelParaMostrar.BringToFront(); // Garante que ele fique por cima
        }


        private void label3_Click(object sender, EventArgs e) // Home / Minhas Solicitações
        {
            MostrarPainel(pnlDashboard);
            // Recarregar dados apenas se necessário (opcional)
            // CarregarChamadosNovos();
            // CarregarChamadosAtribuidos();
        }

        private void label4_Click(object sender, EventArgs e) // Todos Chamados / Meus Chamados
        {
            MostrarPainel(pnlTodosOsChamados);
            CarregarTodosOsChamados();
            CarregarFiltrosADM();
        }

        private void label5_Click(object sender, EventArgs e) // Relatórios
        {
            MostrarPainel(pnlRelatorios);
            CarregarRelatorios();
            if (pnlHeader != null) pnlHeader.BringToFront();
        }

        private void btnConfiguracoes_Click(object sender, EventArgs e)
        {
            MostrarPainel(pnlConfiguracoes);
            // Carrega os dados na sua tabela nova quando entra na tela
            CarregarTodosOsChamadosConfiguracoes();
        }

        private void btnAbrirChamado_Click(object sender, EventArgs e)
        {
            LimparCamposAbrirChamado();
            txtSolicitanteChamado.Text = this.usuarioLogado.Nome;
            txtSolicitanteChamado.ForeColor = Color.Black;
            txtSolicitanteChamado.ReadOnly = true;
            txtEmailContato.Text = this.usuarioLogado.Email;
            txtEmailContato.ForeColor = Color.Black;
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

        private void btnConfirmarChamado_Click(object sender, EventArgs e)
        {
            // Validação básica
            if (string.IsNullOrWhiteSpace(txtTituloChamado.Text) || txtTituloChamado.Text == PlaceholderTitulo)
            {
                MessageBox.Show("Por favor, preencha o Título.", "Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 1. PREPARAR A IMAGEM
                byte[] imagemBytes = null;

                // Verifica se tem algo escrito no textBox4 E se o arquivo existe no computador
                if (!string.IsNullOrEmpty(textBox4.Text) && File.Exists(textBox4.Text))
                {
                    try
                    {
                        // Transforma o arquivo (caminho) em dados (bytes)
                        imagemBytes = File.ReadAllBytes(textBox4.Text);
                    }
                    catch (Exception exImg)
                    {
                        MessageBox.Show("Erro ao ler a imagem selecionada: " + exImg.Message);
                        return; // Para aqui se a imagem estiver corrompida
                    }
                }

                // 2. SALVAR NO BANCO (Passando a imagemBytes)
                int novoChamadoId = Database.AbrirChamado(
                    txtTituloChamado.Text,
                    this.usuarioLogado.Nome, // Solicitante
                    cmbPrioridadeChamado.Text,
                    cmbCategoriaChamado.Text,
                    txtEmailContato.Text,
                    txtDescricaoChamado.Text,
                    this.usuarioLogado.NomeEmpresa,
                    imagemBytes // <--- AQUI ESTÁ O SEGREDO! Estamos enviando a imagem agora.
                );

                // 3. NOTIFICAR E LIMPAR
                Database.CriarNotificacao(this.usuarioLogado.ID, $"Chamado #{novoChamadoId} criado.", novoChamadoId);

                // Notifica os admins se for Urgente
                if (cmbPrioridadeChamado.Text.ToLower() == "urgente")
                {
                    List<int> ids = Database.BuscarIdsDeProfissionais();
                    foreach (int id in ids) Database.CriarNotificacao(id, $"URGENTE: Novo chamado #{novoChamadoId}.", novoChamadoId);
                }

                MessageBox.Show("Chamado aberto com sucesso!");

                // Limpa os campos
                LimparCamposAbrirChamado();
                textBox4.Text = ""; // Limpa o campo do arquivo também

                // Atualiza a tela
                CarregarChamadosNovos();
                MostrarPainel(pnlDashboard);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar chamado: " + ex.Message);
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

            // --- 1. Preenchimento de Dados Básicos ---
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

            // --- 2. Definição do Texto da Área ---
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

            // --- 3. LÓGICA DE PERMISSÕES (ATUALIZADO AQUI) ---

            // Email sempre bloqueado, Login sempre liberado (ou conforme sua regra)
            txtPerfilEmail.ReadOnly = true;
            txtPerfilNomeUsuario.ReadOnly = false;

            // Verifica se é Administrador
            bool isAdmin = (role == "admin" || role == "adm");

            if (isAdmin)
            {
                // ADMIN: Pode editar Área e Data
                txtPerfilArea.ReadOnly = false;
                txtPerfilDataCadastro.ReadOnly = false;

                // Cursor normal de texto para indicar que pode editar
                txtPerfilArea.Cursor = Cursors.IBeam;
                txtPerfilDataCadastro.Cursor = Cursors.IBeam;
            }
            else
            {
                // OUTROS: Bloqueado
                txtPerfilArea.ReadOnly = true;
                txtPerfilDataCadastro.ReadOnly = true;

                // Cursor de bloqueio (símbolo de proibido)
                txtPerfilArea.Cursor = Cursors.No;
                txtPerfilDataCadastro.Cursor = Cursors.No;
            }

            // --- 4. Carregamento da Foto ---
            this.novaFotoPerfil = this.usuarioLogado.FotoPerfil;
            System.Drawing.Image fotoAtual = BytesParaImagem(this.novaFotoPerfil);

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

            // --- 5. Badge do Cargo ---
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

            // Reaplica formatação dos placeholders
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
                // --- 1. Coleta de Dados Básicos ---
                string novoNome = txtPerfilNomeCompleto.Text;
                string novoTelefone = txtPerfilTelefone.Text;
                if (novoTelefone == PlaceholderPerfilTelefone) novoTelefone = "";

                string novoLogin = txtPerfilNomeUsuario.Text.Trim();

                // Validações
                if (string.IsNullOrWhiteSpace(novoLogin) || novoLogin == PlaceholderPerfilNomeUsuario)
                {
                    MessageBox.Show("O campo 'Nome de Usuário (Login)' não pode ficar vazio.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (novoLogin.Length < 3)
                {
                    MessageBox.Show("O 'Nome de Usuário' deve ter pelo menos 3 caracteres.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                novoLogin = Regex.Replace(novoLogin.ToLower(), @"[^a-z0-9_.-]+", "");
                txtPerfilNomeUsuario.Text = novoLogin;

                // --- 2. Lógica dos Campos Especiais (Area e Data) ---
                string role = this.usuarioLogado.Role.ToLower();
                bool isAdmin = (role == "admin" || role == "adm");

                string novaArea;
                DateTime novaData;

                if (isAdmin)
                {
                    // Se é Admin, pega o que ele escreveu na tela
                    novaArea = txtPerfilArea.Text;

                    // Tenta converter a data digitada. Se der erro, mantém a original.
                    if (!DateTime.TryParse(txtPerfilDataCadastro.Text, out novaData))
                    {
                        novaData = this.usuarioLogado.DataCadastro;
                        MessageBox.Show("Data inválida inserida. A data original será mantida.", "Aviso");
                    }
                }
                else
                {
                    // Se NÃO é Admin, mantém os dados originais (ignora o que está na tela)
                    novaArea = this.usuarioLogado.Area; // Ou mantém a lógica antiga de "Help Desk"
                    if (string.IsNullOrEmpty(novaArea)) novaArea = txtPerfilArea.Text; // Fallback

                    novaData = this.usuarioLogado.DataCadastro;
                }

                // --- 3. Salvar no Banco ---
                Database.AtualizarPerfilUsuario(
                    this.usuarioLogado.Email,
                    novoNome,
                    novoTelefone,
                    this.novaFotoPerfil,
                    novoLogin,
                    novaArea,  // Passando a área
                    novaData   // Passando a data
                );

                // --- 4. Atualizar a Memória (UsuarioLogado) ---
                // Isso é importante para que a tela não volte ao valor antigo sem precisar relogar
                this.usuarioLogado.Nome = novoNome;
                this.usuarioLogado.Telefone = novoTelefone;
                this.usuarioLogado.FotoPerfil = this.novaFotoPerfil;
                this.usuarioLogado.Login = novoLogin;
                this.usuarioLogado.Area = novaArea;
                this.usuarioLogado.DataCadastro = novaData;

                lblBoasVindas.Text = "Olá, " + this.usuarioLogado.Nome.Split(' ')[0];

                MessageBox.Show("Perfil atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MostrarPainel(pnlDashboard);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Login") || ex.Message.Contains("uso"))
                {
                    MessageBox.Show(ex.Message, "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Erro ao salvar as alterações: " + ex.Message, "Erro Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (dgv == null) return; // Proteção contra controle nulo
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

        private void dgvNovosChamados_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            try
            {
                string role = this.usuarioLogado.Role.ToLower();

                if (role == "usuario")
                {
                    // --- 1. LAYOUT DO USUÁRIO ---
                    if (dgvNovosChamados.Columns["colId"] != null) { dgvNovosChamados.Columns["colId"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet; dgvNovosChamados.Columns["colId"].Width = 50; }
                    if (dgvNovosChamados.Columns["colprioridade"] != null) { dgvNovosChamados.Columns["colprioridade"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet; dgvNovosChamados.Columns["colprioridade"].Width = 100; }
                    if (dgvNovosChamados.Columns["colStatus"] != null) { dgvNovosChamados.Columns["colStatus"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet; dgvNovosChamados.Columns["colStatus"].Width = 100; }
                    if (dgvNovosChamados.Columns["colData"] != null) { dgvNovosChamados.Columns["colData"].DataPropertyName = "Data"; dgvNovosChamados.Columns["colData"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet; dgvNovosChamados.Columns["colData"].Width = 90; dgvNovosChamados.Columns["colData"].DefaultCellStyle.Format = "dd/MM/yyyy"; }
                    if (dgvNovosChamados.Columns["colTitulo"] != null) { dgvNovosChamados.Columns["colTitulo"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; }
                    if (dgvNovosChamados.Columns["colCategoria"] != null) { dgvNovosChamados.Columns["colCategoria"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; }
                    if (dgvNovosChamados.Columns["colEmpresa"] != null) dgvNovosChamados.Columns["colEmpresa"].Visible = false;
                    if (dgvNovosChamados.Columns["colSolicitante"] != null) dgvNovosChamados.Columns["colSolicitante"].Visible = false;
                    if (dgvNovosChamados.Columns["colQuemAtuou1"] != null) dgvNovosChamados.Columns["colQuemAtuou1"].Visible = false;
                    if (dgvNovosChamados.Columns["colAtribuirBotao"] != null) dgvNovosChamados.Columns["colAtribuirBotao"].Visible = false;
                }
                else // (role == "admin" || role == "agente")
                {
                    // --- 2. LAYOUT DO ADMIN/AGENTE ---
                    if (dgvNovosChamados.Columns["colId"] != null) { dgvNovosChamados.Columns["colId"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet; dgvNovosChamados.Columns["colId"].Width = 50; }
                    if (dgvNovosChamados.Columns["colprioridade"] != null) { dgvNovosChamados.Columns["colprioridade"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet; dgvNovosChamados.Columns["colprioridade"].Width = 100; }
                    if (dgvNovosChamados.Columns["colStatus"] != null) { dgvNovosChamados.Columns["colStatus"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet; dgvNovosChamados.Columns["colStatus"].Width = 100; }
                    if (dgvNovosChamados.Columns["colData"] != null) { dgvNovosChamados.Columns["colData"].DataPropertyName = "Data"; dgvNovosChamados.Columns["colData"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet; dgvNovosChamados.Columns["colData"].Width = 90; dgvNovosChamados.Columns["colData"].DefaultCellStyle.Format = "dd/MM/yyyy"; }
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
                    if (dgvNovosChamados.Columns["colTitulo"] != null) { dgvNovosChamados.Columns["colTitulo"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; }
                    if (dgvNovosChamados.Columns["colCategoria"] != null) { dgvNovosChamados.Columns["colCategoria"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; }
                    if (dgvNovosChamados.Columns["colEmpresa"] != null) { dgvNovosChamados.Columns["colEmpresa"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; }
                    if (dgvNovosChamados.Columns["colSolicitante"] != null) { dgvNovosChamados.Columns["colSolicitante"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; }
                    if (dgvNovosChamados.Columns["colQuemAtuou1"] != null) dgvNovosChamados.Columns["colQuemAtuou1"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao ajustar colunas de Novos Chamados: " + ex.Message);
            }
        }

        private void dgvChamadosAtribuidos_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            try
            {
                string role = this.usuarioLogado.Role.ToLower();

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
            // Ignora cliques no cabeçalho (a linha -1)
            if (e.RowIndex < 0) return;

            string role = this.usuarioLogado.Role.ToLower();

            // --- LÓGICA DO ADMIN (clicando no botão "Selecione") ---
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
                    MessageBox.Show("Erro ao abrir o painel de atribuição: " + ex.Message);
                }
            }

            // --- LÓGICA DO AGENTE (clicando em qualquer célula) ---
            else if (role == "agente")
            {
                // Pega os dados da linha clicada
                int idDoChamado = Convert.ToInt32(dgvNovosChamados.Rows[e.RowIndex].Cells["colId"].Value);
                string tituloChamado = dgvNovosChamados.Rows[e.RowIndex].Cells["colTitulo"].Value.ToString();

                // IMPORTANTE: Precisamos pegar o nome do Solicitante que está na grid (pode estar oculto ou visível)
                // Certifique-se que a coluna se chama "colSolicitante" ou use o DataBoundItem
                var chamadoItem = dgvNovosChamados.Rows[e.RowIndex].DataBoundItem as Chamado;
                string nomeSolicitante = chamadoItem.Solicitante;

                string nomeDoAgente = this.usuarioLogado.Nome;

                DialogResult confirma = MessageBox.Show(
                  $"Você deseja atribuir o chamado #{idDoChamado} ({tituloChamado}) para você mesmo?",
                  "Confirmar Atribuição",
                  MessageBoxButtons.YesNo,
                  MessageBoxIcon.Question
                );

                if (confirma == DialogResult.Yes)
                {
                    Database.AtribuirChamado(idDoChamado, nomeDoAgente, "Em andamento");

                    // --- [NOVO] NOTIFICA O USUÁRIO (DONO DO CHAMADO) ---
                    int idDonoChamado = Database.BuscarIdUsuarioPorNome(nomeSolicitante);
                    if (idDonoChamado > 0)
                    {
                        Database.CriarNotificacao(idDonoChamado, $"O Agente {nomeDoAgente} assumiu seu chamado #{idDoChamado}.", idDoChamado);
                    }
                    // ---------------------------------------------------

                    // Notifica outros Admins (mantivemos sua lógica original aqui)
                    List<int> idsAdmins = Database.BuscarIdsDeProfissionais();
                    foreach (int adminId in idsAdmins)
                    {
                        if (adminId != this.usuarioLogado.ID)
                        {
                            Database.CriarNotificacao(adminId, $"O Agente {nomeDoAgente} assumiu o chamado #{idDoChamado}.", idDoChamado);
                        }
                    }

                    CarregarChamadosNovos();
                    CarregarChamadosAtribuidos();
                }
            }

            // ### ADICIONADO: LÓGICA DO USUÁRIO (clicando em qualquer célula) ###
            else if (role == "usuario")
            {
                // O usuário clicou em "Minhas Solicitações" (dgvNovosChamados)
                // Vamos abrir a conversa, assim como fazemos na tabela 2.
                try
                {
                    var listaDeChamados = (List<Chamado>)dgvNovosChamados.DataSource;
                    Chamado chamadoClicado = listaDeChamados[e.RowIndex];

                    // 1. Mostra seu painel
                    MostrarPainel(pnlConversaUsuario);

                    // 2. Carrega os dados daquele chamado no painel
                    CarregarConversaDoChamado(chamadoClicado);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao abrir o chamado: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void CarregarFiltrosADM()
        {
            try
            {
                // Seu código original: usa o CarregarComboBoxFiltro que você já tem
                CarregarComboBoxFiltro(cmbPrioridade, "Prioridade");
                CarregarComboBoxFiltro(cmbCategoria, "Categoria");
                CarregarComboBoxFiltro(cmbSolicitante, "Solicitante");
                CarregarComboBoxFiltro(cmbStatus, "Status");
                CarregarComboBoxFiltro(cmbEmpresa, "NomeEmpresa");
                CarregarComboBoxFiltro(cmbAtribuidoA, "AtribuidoA");

                // Exibe o painel de filtros (que está dentro do pnlTodosChamados)
                if (pnlFiltros != null) pnlFiltros.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar filtros: " + ex.Message);
            }
        }

        // --- Filtros do ADMIN/AGENTE ---
        private void btnFiltroAplicar_Click(object sender, EventArgs e)
        {
            try
            {
                // Seus textos (mantendo a lógica de enviar vazio se for "Selecione")
                string prioridade = (cmbFiltroPrioridade.SelectedIndex > 0) ? cmbFiltroPrioridade.Text : "";
                string categoria = (cmbFiltroCategoria.SelectedIndex > 0) ? cmbFiltroCategoria.Text : "";
                string solicitante = (cmbFiltroSolicitante.SelectedIndex > 0) ? cmbFiltroSolicitante.Text : "";
                string status = (cmbFiltroStatus.SelectedIndex > 0) ? cmbFiltroStatus.Text : "";
                string empresa = (cmbFiltroEmpresa.SelectedIndex > 0) ? cmbFiltroEmpresa.Text : "";
                string quemAtuou = (cmbFiltroQuemAtuou.SelectedIndex > 0) ? cmbFiltroQuemAtuou.Text : "";

                // --- CORREÇÃO DA DATA (ADMIN) ---
                DateTime? data = null;

                // Só filtra se a caixinha estiver marcada!
                if (dtpFiltroData.Checked)
                {
                    data = dtpFiltroData.Value;
                }
                // --------------------------------

                // Chama o banco
                DataTable dtFiltrado = Database.BuscarChamadosAtribuidosFiltrados(
                    prioridade, categoria, solicitante, status, empresa, quemAtuou, data);

                // Atualiza a tela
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
            // Reseta os combos
            cmbFiltroPrioridade.SelectedIndex = 0;
            cmbFiltroCategoria.SelectedIndex = 0;
            cmbFiltroSolicitante.SelectedIndex = 0;
            cmbFiltroStatus.SelectedIndex = 0;
            cmbFiltroEmpresa.SelectedIndex = 0;
            cmbFiltroQuemAtuou.SelectedIndex = 0;

            // --- CORREÇÃO DA DATA ---
            dtpFiltroData.Checked = false; // Desmarca a caixinha
            dtpFiltroData.Value = DateTime.Now;
            // ------------------------

            // Recarrega tudo
            CarregarChamadosAtribuidos();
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
                // Pega os textos
                string prioridade = (cmbFiltroEncPrioridade.SelectedIndex > 0) ? cmbFiltroEncPrioridade.Text : "";
                string categoria = (cmbFiltroEncCategoria.SelectedIndex > 0) ? cmbFiltroEncCategoria.Text : "";
                string quemAtuou = (cmbFiltroEncQuemAtuou.SelectedIndex > 0) ? cmbFiltroEncQuemAtuou.Text : "";
                string avaliacao = (cmbFiltroEncAvaliacao.SelectedIndex > 0) ? cmbFiltroEncAvaliacao.Text : "";

                // --- CORREÇÃO DA DATA ---
                DateTime? data = null;

                // Verifica se a caixinha do calendário está marcada
                if (dtpFiltroEncData.Checked)
                {
                    data = dtpFiltroEncData.Value;
                }
                // ------------------------

                // Chama o banco
                DataTable dtFiltrado = Database.BuscarChamadosEncerradosFiltrados(
                    this.usuarioLogado.Nome,
                    prioridade,
                    categoria,
                    quemAtuou,
                    avaliacao,
                    data);

                // Atualiza a grid
                dgvChamadosAtribuidos.DataSource = Database.ConverterDataTableParaLista(dtFiltrado);

                // Esconde o painel
                pnlFiltrosEncerrados.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao aplicar filtros: " + ex.Message);
            }
        }

        private void lnkFiltroEncLimpar_Click(object sender, EventArgs e)
        {
            // Reseta os combos
            cmbFiltroEncPrioridade.SelectedIndex = 0;
            cmbFiltroEncCategoria.SelectedIndex = 0;
            cmbFiltroEncQuemAtuou.SelectedIndex = 0;
            cmbFiltroEncAvaliacao.SelectedIndex = 0;

            // --- CORREÇÃO DA DATA ---
            dtpFiltroEncData.Checked = false; // Desmarca a caixinha
            dtpFiltroEncData.Value = DateTime.Now;
            // ------------------------

            // Recarrega tudo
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

        private System.Drawing.Image BytesParaImagem(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return null;
            using (var ms = new MemoryStream(bytes))
            {
                return System.Drawing.Image.FromStream(ms);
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
                        picPerfilFoto.Image = System.Drawing.Image.FromStream(ms);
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


        private void CarregarConversaDoChamado(Chamado chamado)
        {
            LimparCampoDeResposta();
            _chamadoAbertoAtualmente = chamado; // Salva o chamado atual

            AtualizarLabelsDeTempo(); // Roda a lógica 1 vez imediatamente
            slaTimer.Start();         // Começa a atualizar a cada segundo

            // --- 1. PREENCHE O CABEÇALHO ---
            // Título (Ex: "Chamado (ID 2004)")
            if (lblConversaIdTitulo != null)
            {
                lblConversaIdTitulo.Text = "Chamado (ID " + chamado.ID.ToString() + ")";
            }

            // Título principal
            if (lblConversaTitulo != null)
            {
                lblConversaTitulo.Text = chamado.Titulo;
            }

            // Informações do Solicitante
            if (lblConversaSolicitanteInfo != null)
            {
                lblConversaSolicitanteInfo.Text = "Solicitante: " + chamado.Solicitante;
            }

            // Informações do Agente
            if (lblConversaAgenteInfo != null)
            {
                lblConversaAgenteInfo.Text = "Agente: " + chamado.AtribuidoA;
            }

            // --- 2. CONFIGURA AS TAGS (STATUS E PRIORIDADE) ---
            // Tag de Status
            if (lblConversaStatus != null)
            {
                lblConversaStatus.Text = chamado.Status;
                // Define a cor baseado no status
                switch (chamado.Status.ToLower())
                {
                    case "aberto":
                    case "reaberto":
                        lblConversaStatus.BackColor = Color.FromArgb(0, 122, 204); // Azul
                        break;
                    case "em andamento":
                        lblConversaStatus.BackColor = Color.FromArgb(40, 167, 69); // Verde
                        break;
                    case "encerrado":
                    case "resolvido":
                    case "concluido":
                    case "cancelado":
                        lblConversaStatus.BackColor = Color.FromArgb(108, 117, 125); // Cinza
                        break;
                    default:
                        lblConversaStatus.BackColor = Color.Gray;
                        break;
                }
            }

            // Tag de Prioridade
            if (lblConversaPrioridade != null)
            {
                lblConversaPrioridade.Text = chamado.Prioridade;
                lblConversaPrioridade.ForeColor = Color.White;
                switch (chamado.Prioridade.ToLower())
                {
                    case "urgente":
                        lblConversaPrioridade.BackColor = Color.FromArgb(220, 53, 69); // Vermelho
                        break;
                    case "alta":
                        lblConversaPrioridade.BackColor = Color.FromArgb(255, 160, 0); // Laranja
                        break;
                    case "media":
                    case "média":
                        lblConversaPrioridade.BackColor = Color.FromArgb(255, 220, 0); // Amarelo
                        lblConversaPrioridade.ForeColor = Color.Black;
                        break;
                    case "baixa":
                        lblConversaPrioridade.BackColor = Color.FromArgb(40, 167, 69); // Verde
                        break;
                    default:
                        lblConversaPrioridade.BackColor = Color.Gray;
                        break;
                }
            }

            // --- 3. CARREGAR MENSAGENS ANTERIORES ---
            if (pnlMensagensContainer != null)
            {
                pnlMensagensContainer.Controls.Clear();
            }
            else
            {
                MessageBox.Show("Erro: pnlMensagensContainer não encontrado.");
                return;
            }

            // 1. Cria o CARD DETALHADO de abertura (com anexo) no topo:
            CriaCardInicialDoChamado(chamado);

            // 2. Busca o histórico de MENSAGENS do banco
            try
            {
                DataTable dtMensagens = Database.BuscarMensagens(chamado.ID);

                if (dtMensagens != null && dtMensagens.Rows.Count > 0)
                {
                    // Loop para criar um card para cada mensagem
                    foreach (DataRow row in dtMensagens.Rows)
                    {
                        // --- PEGA OS DADOS DO BANCO ---
                        int idMsg = Convert.ToInt32(row["Id"]); // <--- [NOVO] Pegamos o ID da mensagem
                        string autor = row["AutorNome"].ToString();
                        string texto = row["Texto"].ToString();
                        DateTime data = Convert.ToDateTime(row["DataEnvio"]);

                        // Define o tipo (Agente ou Cliente) para o label
                        string tipoMensagem = "Mensagem";

                        if (autor.Equals(chamado.Solicitante, StringComparison.OrdinalIgnoreCase))
                        {
                            tipoMensagem = "Resposta do Cliente";
                        }
                        else
                        {
                            tipoMensagem = "Resposta do Agente";
                        }

                        // --- [ATUALIZADO] Chama o método passando o 'idMsg' no final ---
                        CriaCaixaDeMensagem(autor, tipoMensagem, texto, data, idMsg);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar histórico de mensagens: " + ex.Message);
            }


            // --- 4. LÓGICA DE VISIBILIDADE DOS BOTÕES (ATUALIZADA) ---

            string role = this.usuarioLogado.Role.ToLower();
            bool isProfissional = (role == "admin" || role == "adm" || role == "agente");

            // Verifica se o chamado está FECHADO (independente de maiúsculas/minúsculas)
            string statusAtual = chamado.Status.ToLower();
            bool isFechado = (statusAtual == "encerrado" || statusAtual == "concluido" || statusAtual == "cancelado" || statusAtual == "resolvido");

            // --- CENÁRIO A: O CHAMADO ESTÁ ABERTO ---
            if (!isFechado)
            {
                // Pode enviar mensagem
                if (btnConversaEnviar != null) btnConversaEnviar.Visible = true;
                if (txtConversaResposta != null) txtConversaResposta.Enabled = true;
                if (lnkSelecionarArquivo != null) lnkSelecionarArquivo.Enabled = true;

                // Admin/Agente podem Encerrar ou Cancelar
                if (btnConversaEncerrarChamado != null) btnConversaEncerrarChamado.Visible = isProfissional;
                if (btnConversaCancelarChamado != null) btnConversaCancelarChamado.Visible = isProfissional;

                // Ninguém pode reabrir um chamado que já está aberto
                if (btnConversaReabrirChamado != null) btnConversaReabrirChamado.Visible = false;
            }
            // --- CENÁRIO B: O CHAMADO ESTÁ FECHADO ---
            else
            {
                // Trava o envio de novas mensagens
                if (btnConversaEnviar != null) btnConversaEnviar.Visible = false;
                if (txtConversaResposta != null) txtConversaResposta.Enabled = false;
                if (lnkSelecionarArquivo != null) lnkSelecionarArquivo.Enabled = false;

                // Esconde os botões de encerrar (já está encerrado)
                if (btnConversaEncerrarChamado != null) btnConversaEncerrarChamado.Visible = false;
                if (btnConversaCancelarChamado != null) btnConversaCancelarChamado.Visible = false;

                // MOSTRA O BOTÃO DE REABRIR (para quem tiver permissão)
                if (btnConversaReabrirChamado != null)
                {
                    // Se quiser liberar para todos (usuário e admin):
                    btnConversaReabrirChamado.Visible = true;

                    // OU se quiser liberar SÓ para profissionais, use:
                    // btnConversaReabrirChamado.Visible = isProfissional;
                }
            }
        }

        // Este método cria um "card" de mensagem e o adiciona no painel rolável
        private void CriaCaixaDeMensagem(string nome, string tipo, string texto, DateTime data, int idMensagem = -1)
        {
            if (pnlMensagensContainer == null) return;

            // 1. Card Principal
            Panel card = new Panel();
            card.BackColor = Color.FromArgb(245, 245, 245);
            card.Padding = new Padding(10);
            card.Margin = new Padding(20, 10, 20, 10);
            card.Dock = DockStyle.Top;
            card.AutoSize = true;

            // 2. Header (Nome e Data)
            Label lblInfo = new Label();
            lblInfo.Text = $"{nome} ({tipo}) - {data.ToString("dd/MM HH:mm")}";
            lblInfo.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblInfo.ForeColor = Color.Gray;
            lblInfo.Dock = DockStyle.Top;

            // 3. Texto da Mensagem
            Label lblMensagem = new Label();
            lblMensagem.Text = texto;
            lblMensagem.Font = new Font("Segoe UI", 10F);
            lblMensagem.Dock = DockStyle.Top;
            lblMensagem.AutoSize = true;
            lblMensagem.MaximumSize = new Size(pnlMensagensContainer.Width - 80, 0); // Quebra de linha

            card.Controls.Add(lblMensagem);
            card.Controls.Add(lblInfo);

            // 4. BUSCAR E MOSTRAR ANEXOS (IMAGENS) DESTA MENSAGEM
            if (idMensagem != -1)
            {
                DataTable dtAnexos = Database.BuscarAnexosPorMensagem(idMensagem);
                if (dtAnexos.Rows.Count > 0)
                {
                    FlowLayoutPanel flowImagens = new FlowLayoutPanel();
                    flowImagens.Dock = DockStyle.Top;
                    flowImagens.AutoSize = true;
                    flowImagens.FlowDirection = FlowDirection.LeftToRight;

                    foreach (DataRow row in dtAnexos.Rows)
                    {
                        byte[] imgBytes = (byte[])row["DadosArquivo"];
                        if (imgBytes != null && imgBytes.Length > 0)
                        {
                            PictureBox pic = new PictureBox();
                            pic.Image = BytesParaImagem(imgBytes);
                            pic.SizeMode = PictureBoxSizeMode.Zoom;
                            pic.Size = new Size(100, 100); // Miniatura
                            pic.Margin = new Padding(5);
                            pic.BorderStyle = BorderStyle.FixedSingle;
                            pic.Cursor = Cursors.Hand;

                            // Clique para ampliar
                            pic.Click += (s, e) => {
                                Form preview = new Form();
                                preview.Size = new Size(800, 600);
                                preview.StartPosition = FormStartPosition.CenterScreen;
                                PictureBox pFull = new PictureBox { Dock = DockStyle.Fill, Image = pic.Image, SizeMode = PictureBoxSizeMode.Zoom };
                                preview.Controls.Add(pFull);
                                preview.ShowDialog();
                            };

                            flowImagens.Controls.Add(pic);
                        }
                    }
                    // Adiciona o painel de imagens DEPOIS do texto (por ser Dock=Top, adicionamos por último para ficar embaixo visualmente, ou invertemos a ordem de adição)
                    // Como Dock=Top empilha de baixo pra cima no código, adicionamos o flowImagens primeiro no controls se quisermos ele no fundo, ou usamos BringToFront.
                    // Vamos adicionar ao card:
                    card.Controls.Add(flowImagens);
                    flowImagens.BringToFront(); // Garante que fique abaixo do texto (visualmente)
                }
            }

            pnlMensagensContainer.Controls.Add(card);
            card.BringToFront(); // Para ordenar corretamente no painel de scroll
        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e) { }
        private void label13_Click(object sender, EventArgs e) { }
        private void lblBoasVindas_Click(object sender, EventArgs e) { }
        private void pnlPerfil_Paint(object sender, PaintEventArgs e) { }
        private void lblBoasVindas1_Click(object sender, EventArgs e) { }
        private void pnlAtribuirChamado_Paint(object sender, PaintEventArgs e) { }
        private void lblPlaceholderFoto_Click(object sender, EventArgs e) { }

        #endregion

        private void label34_Click(object sender, EventArgs e)
        {

        }

        // ####################################################################
        // ###         LÓGICA DA TABELA "TODOS OS CHAMADOS" (ORIGINAL)      ###
        // ####################################################################

        private void CarregarTodosOsChamados()
        {
            try
            {
                DataTable todosChamadosDT = Database.BuscarTodosOsChamados();
                List<Chamado> todosOsChamados = Database.ConverterDataTableParaLista(todosChamadosDT);

                // Armazena em cache (para filtros) e exibe na grid ORIGINAL
                _todosChamadosCache = todosOsChamados ?? new List<Chamado>();
                this.dgvTodosOsChamados.DataSource = new List<Chamado>(_todosChamadosCache);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar Todos os Chamados: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Helpers para filtragem (usado por ambos os filtros)
        private string GetChamadoPropString(Chamado c, string propName)
        {
            if (c == null) return null;
            var pi = c.GetType().GetProperty(propName);
            if (pi == null) return null;
            var v = pi.GetValue(c);
            return v?.ToString();
        }

        private DateTime? GetChamadoDate(Chamado c)
        {
            if (c == null) return null;
            var t = c.GetType();
            var pi = t.GetProperty("Data") ?? t.GetProperty("DataCriacao") ?? t.GetProperty("DataAbertura");
            if (pi == null) return null;
            var v = pi.GetValue(c);
            if (v is DateTime dt) return dt;
            DateTime parsed;
            if (DateTime.TryParse(v?.ToString(), out parsed)) return parsed;
            return null;
        }

        // Aplica os filtros definidos nos controles Tds* (ORIGINAIS)
        private void btnTdsAplicar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_todosChamadosCache == null) CarregarTodosOsChamados();
                if (_todosChamadosCache == null) return;

                IEnumerable<Chamado> query = _todosChamadosCache;

                string prioridade = cmbPrioridade?.Text?.Trim();
                string categoria = cmbCategoria?.Text?.Trim();
                string status = cmbStatus?.Text?.Trim();
                string empresa = cmbEmpresa?.Text?.Trim();
                string atribuidoA = cmbAtribuidoA?.Text?.Trim();
                string solicitante = cmbSolicitante?.Text?.Trim();

                if (!string.IsNullOrEmpty(prioridade))
                {
                    query = query.Where(c =>
                    {
                        var v = GetChamadoPropString(c, "Prioridade");
                        return !string.IsNullOrEmpty(v) && v.IndexOf(prioridade, StringComparison.OrdinalIgnoreCase) >= 0;
                    });
                }
                // ... (lógica de filtro para outras colunas) ...
                if (!string.IsNullOrEmpty(categoria))
                {
                    query = query.Where(c => { var v = GetChamadoPropString(c, "Categoria"); return !string.IsNullOrEmpty(v) && v.IndexOf(categoria, StringComparison.OrdinalIgnoreCase) >= 0; });
                }
                if (!string.IsNullOrEmpty(status))
                {
                    query = query.Where(c => { var v = GetChamadoPropString(c, "Status"); return !string.IsNullOrEmpty(v) && v.IndexOf(status, StringComparison.OrdinalIgnoreCase) >= 0; });
                }
                if (!string.IsNullOrEmpty(empresa))
                {
                    query = query.Where(c => { var v = GetChamadoPropString(c, "NomeEmpresa"); return !string.IsNullOrEmpty(v) && v.IndexOf(empresa, StringComparison.OrdinalIgnoreCase) >= 0; });
                }
                if (!string.IsNullOrEmpty(atribuidoA))
                {
                    query = query.Where(c => { var v = GetChamadoPropString(c, "AtribuidoA"); return !string.IsNullOrEmpty(v) && v.IndexOf(atribuidoA, StringComparison.OrdinalIgnoreCase) >= 0; });
                }
                if (!string.IsNullOrEmpty(solicitante))
                {
                    query = query.Where(c => { var v = GetChamadoPropString(c, "Solicitante"); return !string.IsNullOrEmpty(v) && v.IndexOf(solicitante, StringComparison.OrdinalIgnoreCase) >= 0; });
                }
                if (isTdsDataSelecionada && TdsDataTime != null)
                {
                    DateTime filtroData = TdsDataTime.Value.Date;
                    query = query.Where(c =>
                    {
                        var dt = GetChamadoDate(c);
                        return dt.HasValue && dt.Value.Date == filtroData;
                    });
                }

                var resultado = query.ToList();
                dgvTodosOsChamados.DataSource = resultado;
                dgvTodosOsChamados.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao aplicar filtros: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Limpa os filtros e restaura a lista completa (ORIGINAL)
        private void BtnLimparConfiguracoes_Click(object sender, EventArgs e)
        {
            try
            { 
           
                if (cmbPrioridade != null) cmbPrioridade.Text = "";
                if (cmbCategoria != null) cmbCategoria.Text = "";
                if (cmbStatus != null) cmbStatus.Text = "";
                if (cmbEmpresa != null) cmbEmpresa.Text = "";
                if (cmbAtribuidoA != null) cmbAtribuidoA.Text = "";
                if (cmbSolicitante != null) cmbSolicitante.Text = "";

                if (TdsDataTime != null)
                {
                    isTdsDataSelecionada = false;
                    TdsDataTime.Value = DateTime.Now;
                }

                if (_todosChamadosCache == null) CarregarTodosOsChamados();
                dgvTodosOsChamados.DataSource = new List<Chamado>(_todosChamadosCache ?? new List<Chamado>());
                dgvTodosOsChamados.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao limpar filtros: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFiltrosTodosOsChamados_Click(object sender, EventArgs e)
        {
            if (pnlFiltrosTodosOsChamados != null)
            {
                pnlFiltrosTodosOsChamados.Visible = !pnlFiltrosTodosOsChamados.Visible;
                if (pnlFiltrosTodosOsChamados.Visible) pnlFiltrosTodosOsChamados.BringToFront();
            }
        }

        private void cmbFiltroCategoria_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cmbFiltroEncPrioridade_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cmbFiltroPrioridade_SelectedIndexChanged(object sender, EventArgs e) { }
        private void dgvTodosOsChamados_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void dgvTodosOsChamados_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Nome da coluna conforme Designer
            if (dgvTodosOsChamados.Columns[e.ColumnIndex].Name == "ColunPrioridade")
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
                    case "média": corTag = Color.FromArgb(255, 220, 0); corTexto = Color.Black; break;
                    case "baixa": corTag = Color.FromArgb(40, 167, 69); break;
                    default:
                        TextRenderer.DrawText(e.Graphics, valor, e.CellStyle.Font, e.CellBounds, e.CellStyle.ForeColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                        return;
                }

                int tagWidth = 80;
                int tagHeight = 22;
                Rectangle tagRect = new Rectangle(
                    e.CellBounds.X + (e.CellBounds.Width - tagWidth) / 2,
                    e.CellBounds.Y + (e.CellBounds.Height - tagHeight) / 2,
                    tagWidth,
                    tagHeight);

                using (Brush tagBrush = new SolidBrush(corTag))
                {
                    e.Graphics.FillRectangle(tagBrush, tagRect);
                }
                TextRenderer.DrawText(e.Graphics, valor, e.CellStyle.Font, tagRect, corTexto, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }
        private void CarregarRelatorios()
        {
            try
            {
                DataTable todosChamadosDT = Database.BuscarTodosOsChamados();
                var todosOsChamados = Database.ConverterDataTableParaLista(todosChamadosDT);

                int abertos = todosOsChamados.Count(c => !string.IsNullOrEmpty(c.Status) && c.Status.Trim().ToLower() == "aberto");
                int emAndamento = todosOsChamados.Count(c => !string.IsNullOrEmpty(c.Status) && c.Status.Trim().ToLower() == "em andamento");
                int reabertos = todosOsChamados.Count(c => !string.IsNullOrEmpty(c.Status) && c.Status.Trim().ToLower() == "reaberto");
                int encerrados = todosOsChamados.Count(c => !string.IsNullOrEmpty(c.Status) && c.Status.Trim().ToLower() == "encerrado");

                if (lblTotalAbertos != null) lblTotalAbertos.Text = abertos.ToString();
                if (lblTotalEmAndamento != null) lblTotalEmAndamento.Text = emAndamento.ToString();
                if (lblTotalReabertos != null) lblTotalReabertos.Text = reabertos.ToString();
                if (lblTotalEncerrados != null) lblTotalEncerrados.Text = encerrados.ToString();

                if (chtResumoStatus != null)
                {
                    string nomeSeriePizza = "Status";
                    chtResumoStatus.Series.Clear();
                    chtResumoStatus.Series.Add(nomeSeriePizza);
                    chtResumoStatus.Series[nomeSeriePizza].ChartType = SeriesChartType.Pie;
                    chtResumoStatus.Series[nomeSeriePizza].Label = "#PERCENT{P1}";
                    chtResumoStatus.Series[nomeSeriePizza]["PieLineColor"] = "Gray";
                    chtResumoStatus.Series[nomeSeriePizza]["PieLabelStyle"] = "Outside";
                    chtResumoStatus.Series[nomeSeriePizza].LegendText = "#VALX";
                    chtResumoStatus.Series[nomeSeriePizza].Points.Clear();

                    if (abertos > 0) chtResumoStatus.Series[nomeSeriePizza].Points.AddXY("Aberto", abertos);
                    if (emAndamento > 0) chtResumoStatus.Series[nomeSeriePizza].Points.AddXY("Em Andamento", emAndamento);
                    if (reabertos > 0) chtResumoStatus.Series[nomeSeriePizza].Points.AddXY("Reaberto", reabertos);
                    if (encerrados > 0) chtResumoStatus.Series[nomeSeriePizza].Points.AddXY("Encerrado", encerrados);
                }

                if (chtChamadosPorMes != null)
                {
                    string nomeSerieLinha = "Chamados";
                    chtChamadosPorMes.Series.Clear();
                    chtChamadosPorMes.Series.Add(nomeSerieLinha);
                    chtChamadosPorMes.Series[nomeSerieLinha].ChartType = SeriesChartType.Line;
                    chtChamadosPorMes.Series[nomeSerieLinha].Points.Clear();

                    var chamadosPorMes = todosOsChamados
                        .Where(c => GetChamadoDate(c).HasValue)
                        .GroupBy(c => GetChamadoDate(c).Value.ToString("MMM/yy"))
                        .Select(g => new { Mes = g.Key, Contagem = g.Count(), MinDate = g.Min(x => GetChamadoDate(x).Value) })
                        .OrderBy(x => x.MinDate)
                        .ToList();

                    foreach (var item in chamadosPorMes)
                    {
                        chtChamadosPorMes.Series[nomeSerieLinha].Points.AddXY(item.Mes, item.Contagem);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar relatórios: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panel12_Paint(object sender, PaintEventArgs e) { }
        private void panel13_VisibleChanged(object sender, EventArgs e) { }

        private void pnlTodosChamados_Paint(object sender, PaintEventArgs e) { }


        //Jamille preencher essa tabela de todos os chamados na tela de Configurações
        private void CarregarTodosOsChamadosConfiguracoes()
        {
            try
            {
                // 1. Busca os dados do banco, exatamente como na outra tela
                DataTable todosChamadosDT = Database.BuscarTodosOsChamados();
                List<Chamado> todosOsChamados = Database.ConverterDataTableParaLista(todosChamadosDT);

                // 2. Alimenta o cache. Isso é ESSENCIAL para os seus filtros funcionarem.
                _todosChamadosCache = todosOsChamados ?? new List<Chamado>();

                // 3. Vincula os dados à SUA NOVA GRELHA (a da tela de Configurações)
                if (dgvConfiguracoesTodosOsChamados != null)
                {
                    // Usamos 'new List<Chamado>(_todosChamadosCache)' para garantir que 
                    // a filtragem de uma grid não afete a outra.
                    dgvConfiguracoesTodosOsChamados.DataSource = new List<Chamado>(_todosChamadosCache);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar a tabela em Configurações: " + ex.Message, "Erro Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarregarTodosOsUsuarios()
        {
            try
            {
               
                DataTable dtUsuarios = Database.BuscarTodosOsUsuarios();
                List<UsuarioListado> lista = Database.ConverterDataTableParaListaDeUsuarios(dtUsuarios);
                // Salva no cache para usarmos nos filtros depois
                _todosUsuariosCache = lista ?? new List<UsuarioListado>();

                // Exibe na nova tabela
                dgvTodosOsUsuariosConf.DataSource = new List<UsuarioListado>(_todosUsuariosCache);
            }
            catch (Exception ex)
            {
                // Se der qualquer erro, TEMOS que ver esta mensagem
                MessageBox.Show("ERRO PEGO NO CATCH: " + ex.Message);
            }
        }

        private void AplicarFiltrosUsuarios()
        {
            // 1. Se o cache (nossa lista mestra) está vazio, não faz nada.
            if (_todosUsuariosCache == null)
            {
                return;
            }

            // 2. Começa com a lista mestra completa
            IEnumerable<UsuarioListado> query = _todosUsuariosCache;

            // 3. Pega o texto da caixa de pesquisa
            string searchText = txtPesquisarUsuario.Text.Trim().ToLower();

            // 4. Pega o valor do ComboBox
            string statusFiltro = cmbFiltroStatusUsuario.SelectedItem?.ToString();

            // 5. Aplica o filtro de PESQUISA (se houver texto)
            if (!string.IsNullOrEmpty(searchText))
            {
                query = query.Where(usuario =>
                    (usuario.Nome != null && usuario.Nome.ToLower().Contains(searchText)) ||
                    (usuario.Email != null && usuario.Email.ToLower().Contains(searchText)) ||
                    (usuario.NomeEmpresa != null && usuario.NomeEmpresa.ToLower().Contains(searchText))
                );
            }

            // 6. Aplica o filtro de STATUS (se "Todos" não estiver selecionado)
            if (!string.IsNullOrEmpty(statusFiltro) && statusFiltro != "Todos")
            {
                // Aplica o filtro em cima da lista JÁ filtrada pela pesquisa
                query = query.Where(usuario =>
                    usuario.Status.Equals(statusFiltro, StringComparison.OrdinalIgnoreCase)
                );
            }

            // 7. Atualiza a tabela com o resultado final
            dgvTodosOsUsuariosConf.DataSource = query.ToList();
        }

        private void lnkMostrarFiltros_Click(object sender, EventArgs e)
        {
            // Isso vai controlar o SEU NOVO painel de filtros da tela de Configurações
            if (pnlFiltrosConfiguracoesTodosOsChamados != null)
            {
                pnlFiltrosConfiguracoesTodosOsChamados.Visible = !pnlFiltrosConfiguracoesTodosOsChamados.Visible;

                if (pnlFiltrosConfiguracoesTodosOsChamados.Visible)
                {
                    pnlFiltrosConfiguracoesTodosOsChamados.BringToFront();
                }
            }
        }

        // Evento do SEU NOVO botão "Aplicar"
        private void btnTdsAplicarConfiguracoes_Click(object sender, EventArgs e)
        {
            try
            {
                if (_todosChamadosCache == null) CarregarTodosOsChamadosConfiguracoes();
                if (_todosChamadosCache == null) return;

                IEnumerable<Chamado> query = _todosChamadosCache;

                // USA OS SEUS NOVOS CONTROLES
                string prioridade = TdsPrioridadeConfiguracoes?.Text?.Trim();
                string categoria = TdsCategoriaConfiguracoes?.Text?.Trim();
                string status = TdsStatusConfiguracoes?.Text?.Trim();
                string empresa = TdsEmpresaConfiguracoes?.Text?.Trim();
                string atribuidoA = TdsAtribuidoAConfiguracoes?.Text?.Trim();
                string solicitante = TdsSolicitanteConfiguracoes?.Text?.Trim();

                // A lógica de filtro é idêntica
                if (!string.IsNullOrEmpty(prioridade))
                {
                    query = query.Where(c => { var v = GetChamadoPropString(c, "Prioridade"); return !string.IsNullOrEmpty(v) && v.IndexOf(prioridade, StringComparison.OrdinalIgnoreCase) >= 0; });
                }
                if (!string.IsNullOrEmpty(categoria))
                {
                    query = query.Where(c => { var v = GetChamadoPropString(c, "Categoria"); return !string.IsNullOrEmpty(v) && v.IndexOf(categoria, StringComparison.OrdinalIgnoreCase) >= 0; });
                }
                if (!string.IsNullOrEmpty(status))
                {
                    query = query.Where(c => { var v = GetChamadoPropString(c, "Status"); return !string.IsNullOrEmpty(v) && v.IndexOf(status, StringComparison.OrdinalIgnoreCase) >= 0; });
                }
                if (!string.IsNullOrEmpty(empresa))
                {
                    query = query.Where(c => { var v = GetChamadoPropString(c, "NomeEmpresa"); return !string.IsNullOrEmpty(v) && v.IndexOf(empresa, StringComparison.OrdinalIgnoreCase) >= 0; });
                }
                if (!string.IsNullOrEmpty(atribuidoA))
                {
                    query = query.Where(c => { var v = GetChamadoPropString(c, "AtribuidoA"); return !string.IsNullOrEmpty(v) && v.IndexOf(atribuidoA, StringComparison.OrdinalIgnoreCase) >= 0; });
                }
                if (!string.IsNullOrEmpty(solicitante))
                {
                    query = query.Where(c => { var v = GetChamadoPropString(c, "Solicitante"); return !string.IsNullOrEmpty(v) && v.IndexOf(solicitante, StringComparison.OrdinalIgnoreCase) >= 0; });
                }

                // Usa a SUA NOVA flag de data
                if (isTdsDataConfiguracoesSelecionada && TdsDataTimeConfiguracoes != null)
                {
                    DateTime filtroData = TdsDataTimeConfiguracoes.Value.Date;
                    query = query.Where(c =>
                    {
                        var dt = GetChamadoDate(c);
                        return dt.HasValue && dt.Value.Date == filtroData;
                    });
                }

                // Coloca o resultado na SUA NOVA tabela
                var resultado = query.ToList();
                dgvConfiguracoesTodosOsChamados.DataSource = resultado;
                dgvConfiguracoesTodosOsChamados.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao aplicar filtros: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento do SEU NOVO link "Limpar"
        private void btnTdsLimparConfiguracoes_Click(object sender, EventArgs e)
        {
            try
            {
                // Limpa SEUS NOVOS controles
                if (TdsPrioridadeConfiguracoes != null) TdsPrioridadeConfiguracoes.Text = "";
                if (TdsCategoriaConfiguracoes != null) TdsCategoriaConfiguracoes.Text = "";
                if (TdsStatusConfiguracoes != null) TdsStatusConfiguracoes.Text = "";
                if (TdsEmpresaConfiguracoes != null) TdsEmpresaConfiguracoes.Text = "";
                if (TdsAtribuidoAConfiguracoes != null) TdsAtribuidoAConfiguracoes.Text = "";
                if (TdsSolicitanteConfiguracoes != null) TdsSolicitanteConfiguracoes.Text = "";

                // Reseta SEU NOVO campo de data
                if (TdsDataTimeConfiguracoes != null)
                {
                    isTdsDataConfiguracoesSelecionada = false;
                    TdsDataTimeConfiguracoes.Value = DateTime.Now;
                }

                if (_todosChamadosCache == null) CarregarTodosOsChamadosConfiguracoes();

                // Recarrega SUA NOVA tabela
                dgvConfiguracoesTodosOsChamados.DataSource = new List<Chamado>(_todosChamadosCache ?? new List<Chamado>());
                dgvConfiguracoesTodosOsChamados.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao limpar filtros: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento de Pintura da SUA NOVA tabela
        private void dgvFiltrosConfiguracoesTodosOsChamados_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // ATENÇÃO: Verifique se o nome da sua coluna de prioridade no Designer é "ColunPrioridade".
            // Se for outro nome (ex: "ColunPrioridadeConfiguracoes"), troque o nome abaixo.
            string nomeColunaPrioridade = "ColunPrioridade1";

            if (dgvConfiguracoesTodosOsChamados.Columns[e.ColumnIndex].Name == nomeColunaPrioridade)
            {
                // O resto do seu código de pintura aqui está perfeito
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
                    case "média": corTag = Color.FromArgb(255, 220, 0); corTexto = Color.Black; break;
                    case "baixa": corTag = Color.FromArgb(40, 167, 69); break;
                    default:
                        TextRenderer.DrawText(e.Graphics, valor, e.CellStyle.Font, e.CellBounds, e.CellStyle.ForeColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                        return;
                }

                int tagWidth = 80;
                int tagHeight = 22;
                Rectangle tagRect = new Rectangle(
                    e.CellBounds.X + (e.CellBounds.Width - tagWidth) / 2,
                    e.CellBounds.Y + (e.CellBounds.Height - tagHeight) / 2,
                    tagWidth,
                    tagHeight);

                using (Brush tagBrush = new SolidBrush(corTag))
                {
                    e.Graphics.FillRectangle(tagBrush, tagRect);
                }
                TextRenderer.DrawText(e.Graphics, valor, e.CellStyle.Font, tagRect, corTexto, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private void CarregarDadosParaEdicao(Chamado chamado)
        {
            // 1. Preenche os campos simples
            lblEditarChamadoTituloID.Text = "Editar Chamado (ID " + chamado.ID.ToString("D3") + ")"; // Formata com zeros (ID 005)
            txtEditarTitulo.Text = chamado.Titulo;
            txtEditarSolicitante.Text = chamado.Solicitante;
            txtEditarEmail.Text = chamado.EmailContato;
            txtEditarDescricao.Text = chamado.Descricao;
            cmbEditarPrioridade.Text = chamado.Prioridade;
            cmbEditarCategoria.Text = chamado.Categoria;

            // 2. Preenche o ComboBox "Quem Atuou"
            try
            {
                // Reutiliza o método que você já tem (usado no painel Atribuir)
                DataTable dtProfissionais = Database.BuscarProfissionais();
                cmbEditarQuemAtuou.DataSource = dtProfissionais;
                cmbEditarQuemAtuou.DisplayMember = "Nome";
                cmbEditarQuemAtuou.ValueMember = "Nome";

                // Seleciona o agente que já está no chamado
                cmbEditarQuemAtuou.Text = chamado.AtribuidoA;
                if (string.IsNullOrEmpty(cmbEditarQuemAtuou.Text))
                {
                    cmbEditarQuemAtuou.SelectedIndex = -1; // Limpa se for "Não Atribuído"
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar lista de profissionais: " + ex.Message);
            }

            // 3. Mostra o painel
            MostrarPainel(pnlEditarChamados);
        }

        private void dgvTodosOsUsuariosConf_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Verifica se é a coluna de Status
            if (dgvTodosOsUsuariosConf.Columns[e.ColumnIndex].Name == "colStatusUsuario")
            {
                e.Handled = true;
                e.PaintBackground(e.CellBounds, true);

                if (e.Value == null) return;

                string valor = e.Value.ToString();
                Color corTag = Color.Transparent;
                Color corTexto = Color.White;

                // Define a cor
                switch (valor.ToLower())
                {
                    case "ativo":
                        corTag = Color.FromArgb(40, 167, 69); // Verde
                        break;
                    case "inativo":
                        corTag = Color.FromArgb(108, 117, 125); // Cinza
                        break;
                    default:
                        TextRenderer.DrawText(e.Graphics, valor, e.CellStyle.Font, e.CellBounds, e.CellStyle.ForeColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                        return;
                }

                // Desenha a tag
                int tagWidth = 80;
                int tagHeight = 22;
                Rectangle tagRect = new Rectangle(
                    e.CellBounds.X + (e.CellBounds.Width - tagWidth) / 2,
                    e.CellBounds.Y + (e.CellBounds.Height - tagHeight) / 2,
                    tagWidth,
                    tagHeight);

                using (Brush tagBrush = new SolidBrush(corTag))
                {
                    e.Graphics.FillRectangle(tagBrush, tagRect);
                }
                TextRenderer.DrawText(e.Graphics, valor, e.CellStyle.Font, tagRect, corTexto, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private void dgvConfiguracoesTodosOsChamados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvChamadosAtribuidos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
            // Ignora cliques no cabeçalho (a linha -1)
            if (e.RowIndex < 0)
            {
                return;
            }

            // Ignora cliques no cabeçalho (a linha -1)


            if (e.RowIndex < 0)
            {
                return;
            }

            // Se você tiver uma coluna de botão (como "Avaliar"), 
            // é bom checar se o clique foi nela.
            string nomeColuna = dgvChamadosAtribuidos.Columns[e.ColumnIndex].Name;
            if (nomeColuna == "colAvaliacao")
            {
                // A lógica de avaliação (se houver) deve estar no
                // evento CellContentClick. Então, aqui a gente só sai.
                return;
            }

            // Se o clique foi em qualquer outra célula, abre a conversa.
            try
            {
                var listaDeChamados = (List<Chamado>)dgvChamadosAtribuidos.DataSource;
                Chamado chamadoClicado = listaDeChamados[e.RowIndex];

                // 1. Mostra seu painel
                MostrarPainel(pnlConversaUsuario);

                // 2. Carrega os dados daquele chamado no painel
                CarregarConversaDoChamado(chamadoClicado);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao abrir o chamado: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //---------------------------------------- dentro do panel de conversa do usuário ----------------------------------------
        private void pnlMensagensContainer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnConversaVoltar_Click_1(object sender, EventArgs e)
        {
            LimparCampoDeResposta();
            // Simplesmente chama o "MostrarPainel" para o painel principal
            MostrarPainel(pnlDashboard);

            slaTimer.Stop();
        }

        private void btnConversaEncerrarChamado_Click(object sender, EventArgs e)
        {
            // 1. Verifica se há um chamado aberto
            if (_chamadoAbertoAtualmente == null) return;

            // 2. Pede confirmação
            DialogResult confirma = MessageBox.Show(
             "Você deseja marcar este chamado como 'Encerrado'?",
             "Encerrar Chamado",
             MessageBoxButtons.YesNo,
             MessageBoxIcon.Question
             );

            if (confirma == DialogResult.Yes)
            {
                try
                {
                    // 3. Chama o novo método do Database
                    Database.AtualizarStatusChamado(_chamadoAbertoAtualmente.ID, "Encerrado");
                    MessageBox.Show("Chamado encerrado com sucesso.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 4. Recarrega as listas e volta ao dashboard
                    CarregarChamadosNovos();
                    CarregarChamadosAtribuidos();
                    MostrarPainel(pnlDashboard);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao encerrar o chamado: " + ex.Message);
                }
            }
        }

        private void btnConversaCancelarChamado_Click(object sender, EventArgs e)
        {
            // 1. Verifica se há um chamado aberto
            if (_chamadoAbertoAtualmente == null) return;

            // 2. Pede confirmação (com um aviso mais forte!)
            DialogResult confirma = MessageBox.Show(
        "TEM CERTEZA?\n\nEsta ação é irreversível e vai apagar permanentemente este chamado e todo o seu histórico de mensagens.\n\nDeseja continuar?",
        "Cancelar Chamado (PERIGO)",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning // Ícone de aviso
            );

            if (confirma == DialogResult.Yes)
            {
                try
                {
                    // 3. Chama o novo método do Database
                    Database.DeletarChamado(_chamadoAbertoAtualmente.ID);
                    MessageBox.Show("Chamado cancelado e excluído com sucesso.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                   // 4. Recarrega as listas e volta ao dashboard
                    CarregarChamadosNovos();
                    CarregarChamadosAtribuidos();
                    MostrarPainel(pnlDashboard);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao cancelar o chamado: " + ex.Message);
                }
                }
            }

        private void btnConversaEnviar_Click(object sender, EventArgs e)
        {
            // 1. Validações Iniciais
            if (_chamadoAbertoAtualmente == null) return;

            string textoMensagem = txtConversaResposta.Text.Trim();

            // Verifica se tem texto OU anexo
            if (string.IsNullOrEmpty(textoMensagem) && _listaAnexos.Count == 0)
            {
                MessageBox.Show("Digite uma mensagem ou selecione um arquivo.");
                return;
            }

            // Se não tiver texto, mas tiver anexo, põe um texto padrão
            if (string.IsNullOrEmpty(textoMensagem)) textoMensagem = "Envio de anexo.";

            try
            {
                string autor = this.usuarioLogado.Nome;
                string role = this.usuarioLogado.Role;

                // 2. Salva a mensagem no Banco e PEGA O ID DELA
                int idNovaMensagem = Database.SalvarMensagem(_chamadoAbertoAtualmente.ID, autor, textoMensagem, role);

                // 3. Salva os Anexos vinculados a essa mensagem
                if (_listaAnexos.Count > 0)
                {
                    foreach (string caminhoArquivo in _listaAnexos)
                    {
                        if (File.Exists(caminhoArquivo))
                        {
                            byte[] dadosBytes = File.ReadAllBytes(caminhoArquivo);
                            string nomeArquivo = Path.GetFileName(caminhoArquivo);

                            Database.SalvarAnexo(idNovaMensagem, nomeArquivo, dadosBytes);
                        }
                    }
                }

                // 4. Atualiza a tela do chat (cria o balãozinho na hora)
                CriaCaixaDeMensagem(autor, role, textoMensagem, DateTime.Now, idNovaMensagem);

                // =================================================================================
                // 5. LÓGICA DE NOTIFICAÇÃO (AQUI ESTÁ O QUE VOCÊ PEDIU!)
                // =================================================================================
                string roleLower = role.ToLower();
                int idChamado = _chamadoAbertoAtualmente.ID;

                // CENÁRIO A: Quem enviou foi um PROFISSIONAL (Admin/Agente)
                // -> Devemos notificar o USUÁRIO (Solicitante)
                if (roleLower == "admin" || roleLower == "adm" || roleLower == "agente")
                {
                    string nomeSolicitante = _chamadoAbertoAtualmente.Solicitante;
                    int idUsuarioSolicitante = Database.BuscarIdUsuarioPorNome(nomeSolicitante);

                    if (idUsuarioSolicitante > 0) // Se achou o usuário
                    {
                        string msgNotificacao = $"O Agente {autor} respondeu seu chamado #{idChamado}.";
                        Database.CriarNotificacao(idUsuarioSolicitante, msgNotificacao, idChamado);
                    }
                }
                // CENÁRIO B: Quem enviou foi o USUÁRIO
                // -> Devemos notificar o AGENTE responsável (se houver um)
                else
                {
                    string nomeAgente = _chamadoAbertoAtualmente.AtribuidoA;

                    // Só notifica se tiver alguém atribuído (diferente de "Não Atribuído")
                    if (!string.IsNullOrEmpty(nomeAgente) && nomeAgente != "Não Atribuído")
                    {
                        int idAgente = Database.BuscarIdUsuarioPorNome(nomeAgente);
                        if (idAgente > 0)
                        {
                            string msgNotificacao = $"O usuário {autor} respondeu no chamado #{idChamado}.";
                            Database.CriarNotificacao(idAgente, msgNotificacao, idChamado);
                        }
                    }
                }
                // =================================================================================

                // 6. Limpeza final
                LimparCampoDeResposta(); // Usa aquele método que limpa texto, lista e visual
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao enviar: " + ex.Message);
            }
        }
        
        private void slaTimer_Tick(object sender, EventArgs e)
        {
            AtualizarLabelsDeTempo();
        }

        private void AtualizarLabelsDeTempo()
        {
            // Se nenhum chamado estiver aberto, para o timer
            if (_chamadoAbertoAtualmente == null || lblConversaTempoDecorrido == null || lblConversaSLA == null)
            {
                slaTimer.Stop();
                return;
            }

            // Se o chamado já estiver finalizado, para o timer e trava os labels
            string status = _chamadoAbertoAtualmente.Status.ToLower();
            if (status == "encerrado" || status == "resolvido" || status == "cancelado")
            {
                lblConversaTempoDecorrido.Text = "Finalizado";
                lblConversaTempoDecorrido.BackColor = Color.Gray;
                lblConversaSLA.Text = "Concluído";
                lblConversaSLA.BackColor = Color.Gray;
                slaTimer.Stop();
                return;
            }

            // 1. Define o tempo limite (SLA) baseado nas suas regras
            TimeSpan slaTimeLimit;
            switch (_chamadoAbertoAtualmente.Prioridade.ToLower())
            {
                case "urgente": slaTimeLimit = TimeSpan.FromHours(2); break;
                case "alta": slaTimeLimit = TimeSpan.FromHours(4); break;
                case "media":
                case "média": slaTimeLimit = TimeSpan.FromHours(12); break;
                case "baixa": slaTimeLimit = TimeSpan.FromHours(24); break;
                default: slaTimeLimit = TimeSpan.FromHours(48); break; // Um padrão
            }

            // 2. Calcula as datas
            DateTime dataAbertura = _chamadoAbertoAtualmente.Data;
            DateTime dataLimite = dataAbertura.Add(slaTimeLimit);
            TimeSpan tempoRestante = dataLimite - DateTime.Now;

            // 3. Atualiza o label do TEMPO (lblConversaTempoDecorrido)
            if (tempoRestante.TotalSeconds > 0)
            {
                // Formata (Ex: 01d 03h 45m 12s)
                lblConversaTempoDecorrido.Text = string.Format("{0:00}d {1:00}h {2:00}m {3:00}s",
          tempoRestante.Days, tempoRestante.Hours, tempoRestante.Minutes, tempoRestante.Seconds);

                // Lógica de Cor "Crítico"
                // (25% ou menos do tempo total restante)
                double porcentagemRestante = tempoRestante.TotalSeconds / slaTimeLimit.TotalSeconds;

                if (porcentagemRestante <= 0.25)
                {
                    lblConversaTempoDecorrido.BackColor = Color.OrangeRed; // Amarelo/Laranja
                }
                else
                {
                    lblConversaTempoDecorrido.BackColor = Color.FromArgb(40, 167, 69); // Verde
                }
            }
            else
            {
                lblConversaTempoDecorrido.Text = "Tempo Esgotado";
                lblConversaTempoDecorrido.BackColor = Color.FromArgb(220, 53, 69); // Vermelho
            }

            // 4. Atualiza o label do SLA (lblConversaSLA)
            // (Minha interpretação: O status geral do SLA baseado no tempo usado)
            TimeSpan tempoDecorrido = DateTime.Now - dataAbertura;
            double porcentagemUsada = tempoDecorrido.TotalSeconds / slaTimeLimit.TotalSeconds;

            if (porcentagemUsada < 0.75) // Menos de 75% do tempo usado
            {
                lblConversaSLA.Text = "SLA (Bom)";
                lblConversaSLA.BackColor = Color.FromArgb(40, 167, 69); // Verde
            }
            else if (porcentagemUsada < 1.0) // Entre 75% e 100%
            {
                lblConversaSLA.Text = "SLA (Em Risco)";
                lblConversaSLA.BackColor = Color.Orange; // Amarelo
            }
            else // Mais de 100%
            {
                lblConversaSLA.Text = "SLA (Violado)";
                lblConversaSLA.BackColor = Color.FromArgb(220, 53, 69); // Vermelho
            }
        }

        private void lnkSelecionarArquivo_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Multiselect = true;
                ofd.Title = "Selecionar Arquivos";
                ofd.Filter = "Imagens|*.jpg;*.jpeg;*.png;*.bmp|Todos os arquivos|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // Adiciona os novos arquivos à lista existente
                    _listaAnexos.AddRange(ofd.FileNames);

                    // ATUALIZA O VISUAL
                    AtualizarPreviewAnexos();
                }
            }
        }

        private void lblAnexoDropArea_DragEnter(object sender, DragEventArgs e)
        {
            // Verifica se o que está sendo arrastado é um arquivo
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy; // Mostra o ícone de "copiar"
            }
        }

        

        private void lblAnexoDropArea_DragDrop(object sender, DragEventArgs e)
        {
            // Pega a lista de caminhos dos arquivos que o usuário soltou
            string[] arquivos = (string[])e.Data.GetData(DataFormats.FileDrop);

            // Adiciona na lista de anexos e atualiza a tela
            _listaAnexos.AddRange(arquivos);
        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            AplicarFiltrosUsuarios();
        }

        private void txtPesquisarUsuario_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltrosUsuarios();
        }

        private void dgvTodosOsUsuariosConf_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignora cliques no cabeçalho (a linha -1)
            if (e.RowIndex < 0) return;

            // 1. Verifica se o clique foi na coluna de Status
            //    (Use o nome da coluna que você criou no Designer)
            if (dgvTodosOsUsuariosConf.Columns[e.ColumnIndex].Name == "colStatusUsuario")
            {
                // 2. Pega o objeto "UsuarioListado" inteiro da linha que foi clicada
                UsuarioListado usuarioClicado = dgvTodosOsUsuariosConf.Rows[e.RowIndex].DataBoundItem as UsuarioListado;
                if (usuarioClicado == null) return;

                // 3. Decide qual será o novo status (o oposto do atual)
                string statusAtual = usuarioClicado.Status;
                string novoStatus = (statusAtual == "Ativo") ? "Inativo" : "Ativo";

                // 4. Pede confirmação ao usuário
                DialogResult confirma = MessageBox.Show(
                    $"Você deseja alterar o status de '{usuarioClicado.Nome}' para '{novoStatus}'?",
                    "Confirmar Alteração de Status",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                // 5. Se o usuário clicar "Sim", faz a mágica
                if (confirma == DialogResult.Yes)
                {
                    try
                    {
                        // 6. Salva a mudança no banco de dados
                        Database.AtualizarStatusUsuario(usuarioClicado.ID, novoStatus);

                        // 7. Atualiza o status na lista local (em cache)
                        usuarioClicado.Status = novoStatus;

                        // 8. Força a tabela a se redesenhar (para o CellPainting mudar a cor)
                        dgvTodosOsUsuariosConf.Refresh();

                        // 9. Aplica os filtros de novo (caso o usuário 
                        //    esteja filtrando por "Ativo" e o usuário deva sumir)
                        AplicarFiltrosUsuarios();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao atualizar o status: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void txtPesquisarUsuarioo_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            // Lógica de Abrir/Fechar o painel
            if (pnlNotificacoes.Visible)
            {
                pnlNotificacoes.Visible = false;
                return;
            }

            flpNotificacoes.Controls.Clear(); // Limpa as antigas

            try
            {
                DataTable dtNotificacoes = Database.BuscarTodasNotificacoes(this.usuarioLogado.ID);

                if (dtNotificacoes.Rows.Count > 0)
                {
                    foreach (DataRow row in dtNotificacoes.Rows)
                    {
                        bool lida = Convert.ToBoolean(row["Lida"]);
                        DateTime dataCriacao = Convert.ToDateTime(row["DataCriacao"]);
                        string textoMensagem = row["Mensagem"].ToString();
                        int? idChamado = row["IdChamado"] != DBNull.Value ? (int?)row["IdChamado"] : null;

                        // 1. O Container da Notificação (Item)
                        Panel pnlItem = new Panel();
                        pnlItem.Width = flpNotificacoes.Width - 25; // Ajusta largura (desconta scroll)
                        pnlItem.Height = 50; // Altura fixa para caber texto e data
                        pnlItem.Margin = new Padding(0, 0, 0, 1); // Linha de separação
                        pnlItem.Cursor = Cursors.Hand;
                        pnlItem.Tag = idChamado; // Guarda o ID para o clique

                        // --- LÓGICA DE CORES ADICIONADA AQUI ---
                        if (lida)
                        {
                            // JÁ LIDA: Fundo Cinza (histórico)
                            pnlItem.BackColor = Color.FromArgb(245, 245, 245);
                        }
                        else
                        {
                            // NOVA: Fundo Branco (destaque)
                            pnlItem.BackColor = Color.White;
                        }
                        // ---------------------------------------

                        // 2. Label da MENSAGEM
                        Label lblMsg = new Label();
                        lblMsg.Text = textoMensagem;
                        lblMsg.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
                        lblMsg.ForeColor = Color.Black;
                        lblMsg.Location = new Point(5, 5); // Posição no topo
                        lblMsg.AutoSize = true;
                        lblMsg.MaximumSize = new Size(pnlItem.Width - 10, 0); // Quebra linha se for grande

                        // 3. Label do TEMPO
                        Label lblTempo = new Label();
                        lblTempo.Text = FormatarTempoRelativo(dataCriacao); // Usa a função de tempo relativo
                        lblTempo.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
                        lblTempo.ForeColor = Color.Gray; // Cinza para ficar discreto
                        lblTempo.Location = new Point(5, 30); // Fica embaixo da mensagem
                        lblTempo.AutoSize = true;

                        // 4. Evento de Clique (Abrir Chamado)
                        EventHandler abrirChamadoClick = (s, ev) =>
                        {
                            if (pnlItem.Tag != null)
                            {
                                int idParaAbrir = (int)pnlItem.Tag;

                                // Busca os dados do chamado no banco
                                Chamado chamadoEncontrado = Database.BuscarChamadoPorId(idParaAbrir);

                                if (chamadoEncontrado != null)
                                {
                                    // Fecha o painel de notificações
                                    pnlNotificacoes.Visible = false;

                                    // Abre o painel de conversa
                                    MostrarPainel(pnlConversaUsuario);

                                    // Carrega os dados e mensagens desse chamado
                                    CarregarConversaDoChamado(chamadoEncontrado);
                                }
                                else
                                {
                                    MessageBox.Show("Este chamado não existe mais ou foi excluído.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                            }
                        };

                        // Associa o clique a todos os elementos do item
                        pnlItem.Click += abrirChamadoClick;
                        lblMsg.Click += abrirChamadoClick;
                        lblTempo.Click += abrirChamadoClick;

                        // Monta o item
                        pnlItem.Controls.Add(lblMsg);
                        pnlItem.Controls.Add(lblTempo);

                        // Adiciona na lista principal
                        flpNotificacoes.Controls.Add(pnlItem);
                    }
                }
                else
                {
                    // Sem notificações
                    Label lblVazio = new Label();
                    lblVazio.Text = "Nenhuma notificação.";
                    lblVazio.ForeColor = Color.Gray;
                    lblVazio.AutoSize = true;
                    lblVazio.Padding = new Padding(10);
                    flpNotificacoes.Controls.Add(lblVazio);
                }

                // Mostra o painel
                pnlNotificacoes.Visible = true;
                pnlNotificacoes.BringToFront();

                // Marca como lidas (para a próxima vez que abrir ficarem cinzas)
                Database.MarcarNotificacoesComoLidas(this.usuarioLogado.ID);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar notificações: " + ex.Message);
            }
        }

        private void panel13_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvConfiguracoesTodosOsChamados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           
            // Ignora cliques no cabeçalho
            if (e.RowIndex < 0) return;

            // Pega o objeto Chamado da linha clicada
            Chamado chamadoClicado = dgvConfiguracoesTodosOsChamados.Rows[e.RowIndex].DataBoundItem as Chamado;
            if (chamadoClicado == null) return;

            // Salva o ID e carrega os dados no painel de edição
            _idChamadoParaEditar = chamadoClicado.ID;
            CarregarDadosParaEdicao(chamadoClicado);
        }

        private void btnEditarConfirmar_Click(object sender, EventArgs e)
        {
            // Validação simples
            if (string.IsNullOrWhiteSpace(txtEditarTitulo.Text) || _idChamadoParaEditar == -1)
            {
                MessageBox.Show("O título não pode estar vazio.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 1. Salva no banco
                Database.AtualizarChamadoCompleto(
                    _idChamadoParaEditar,
                    txtEditarTitulo.Text,
                    txtEditarSolicitante.Text,
                    cmbEditarPrioridade.Text,
                    cmbEditarCategoria.Text,
                    txtEditarEmail.Text,
                    txtEditarDescricao.Text,
                    cmbEditarQuemAtuou.Text
                );

                // 2. Avisa o usuário e reseta
                MessageBox.Show("Chamado atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _idChamadoParaEditar = -1;

                // 3. Recarrega a tabela e volta
                CarregarTodosOsChamadosConfiguracoes(); // Atualiza a lista
                MostrarPainel(pnlConfiguracoes);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar o chamado: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        
    }

        private void btnEditarCancelar_Click(object sender, EventArgs e)
        {
            // Apenas reseta o ID e volta para a lista
            _idChamadoParaEditar = -1;
            MostrarPainel(pnlConfiguracoes);
        }

        private void btnEditarUsuarios_Click(object sender, EventArgs e)
        {

            MostrarPainel(pnlEditarUsuarios);
            CarregarTodosOsUsuarios();
        }

        private void btnEditarChamados_Click(object sender, EventArgs e)
        {

            // Esconde os outros painéis de conteúdo
            if (pnlEditarUsuarios != null)
            {
                pnlEditarUsuarios.Visible = false;
            }
            if (pnlEditarChamados != null)
            {
                pnlEditarChamados.Visible = false;
            }

            // Mostra o painel da LISTA de chamados 
            // (Aquele que você criou e colocou a dgvConfiguracoesTodosOsChamados dentro)
            // !!! CONFIRME SE O NOME É "pnlListaDeChamados" !!!
            if (panel13 != null)
            {
                panel13.Visible = true;
                panel13.BringToFront();
            }

            // Recarrega os dados da LISTA
            CarregarTodosOsChamadosConfiguracoes();

        }

        private void pnlConfiguracoes_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlEditarChamados_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlConversaUsuario_Paint(object sender, PaintEventArgs e)
        {

        }

        /// <summary>
        /// 1. Inicializa a IA (chamado pelo construtor)
        /// </summary>
        private void InicializarIA()
        {
            
        }

        /// <summary>
        /// 2. Desenha um balão de chat (da IA)
        /// </summary>
        /// <returns>Retorna o Label criado, para que possamos atualizá-lo (ex: "pensando...")</returns>
        private Label CriaCaixaDeMensagemIA(string autor, string texto)
        {
            if (flpChatIA == null) return null;

            // Card da Mensagem
            Panel card = new Panel();
            card.AutoSize = true;
            card.Margin = new Padding(10, 5, 10, 5);
            card.Padding = new Padding(8);
            card.MinimumSize = new Size(flpChatIA.Width - 40, 0); // Ocupa quase a largura toda
            card.Dock = DockStyle.Top; // Empilha

            // Texto
            Label lblTexto = new Label();
            lblTexto.Text = texto;
            lblTexto.Font = new Font("Segoe UI", 9F);
            lblTexto.Dock = DockStyle.Bottom;
            lblTexto.AutoSize = true;

            // Autor (Você ou IA)
            Label lblAutor = new Label();
            lblAutor.Text = autor;
            lblAutor.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAutor.Dock = DockStyle.Top;
            lblAutor.AutoSize = true;

            // Define as cores
            if (autor == "IA")
            {
                card.BackColor = Color.FromArgb(230, 240, 255); // Fundo azul claro
                lblAutor.ForeColor = Color.RoyalBlue;
            }
            else // (Você)
            {
                card.BackColor = Color.FromArgb(240, 240, 240); // Fundo cinza claro
                lblAutor.ForeColor = Color.Black;
            }

            card.Controls.Add(lblAutor);
            card.Controls.Add(lblTexto);
            flpChatIA.Controls.Add(card);
            card.BringToFront();

            // Foca no último controle (faz o scroll descer)
            flpChatIA.ScrollControlIntoView(card);

            return lblTexto; // Retorna o label de texto
        }

        /// <summary>
        /// 3. Método para fechar o painel de IA (e notificações) se clicar fora
        /// </summary>
        private void FecharPaineisFlutuantes(object sender, EventArgs e)
        {
            // Se o painel de Notificações estiver visível, fecha
            if (pnlNotificacoes != null && pnlNotificacoes.Visible)
            {
                pnlNotificacoes.Visible = false;
            }

            // Se o painel de IA estiver visível, fecha
            if (pnlChatIA != null && pnlChatIA.Visible)
            {
                pnlChatIA.Visible = false;
            }
        }

        private void picChatIA_Click(object sender, EventArgs e)
        {
            // Fecha o painel de notificações (caso esteja aberto)
            if (pnlNotificacoes != null) pnlNotificacoes.Visible = false;

            // Mostra/Esconde o painel de IA
            if (pnlChatIA != null)
            {
                pnlChatIA.Visible = !pnlChatIA.Visible;
                if (pnlChatIA.Visible)
                {
                    pnlChatIA.BringToFront();
                    // Adiciona uma saudação inicial se for a primeira vez
                    if (flpChatIA.Controls.Count == 0)
                    {
                        CriaCaixaDeMensagemIA("IA", "Olá! Sou a IA assistente. Como posso ajudar?");
                    }
                }
            }
        }

        private async void picChatIAEnviar_Click(object sender, EventArgs e)
        {
            string prompt = txtChatIAResposta.Text.Trim();

            // Validação inicial
            if (string.IsNullOrEmpty(prompt))
            {
                return;
            }

            txtChatIAResposta.Text = "";
            CriaCaixaDeMensagemIA("Você", prompt);
            Label lblRespostaIA = CriaCaixaDeMensagemIA("IA", "pensando...");
            Application.DoEvents();

            try
            {
                // 1. Definir a URL da API (o 'gemini-pro' está aqui)
                // Lembre-se de trocar "SUA_NOVA_CHAVE_API" pela chave que você acabou de criar
                string model = "gemini-2.5-pro-preview-03-25"; // O modelo que funcionou
                string url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";

                // 2. Montar o corpo (payload) da requisição no formato JSON
                var requestBody = new
                {
                    contents = new[]
                    {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            }
                };

                // 3. Serializar para JSON e preparar o conteúdo da requisição
                string jsonPayload = JsonConvert.SerializeObject(requestBody);
                var httpContent = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                // 4. Fazer a chamada POST assíncrona
                var response = await httpClient.PostAsync(url, httpContent);

                // 5. Ler a resposta (como string)
                string jsonResponse = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    // 6. "Parsear" o JSON da resposta para encontrar o texto
                    // Usamos 'dynamic' para não ter que criar classes complexas
                    dynamic result = JsonConvert.DeserializeObject(jsonResponse);

                    // O caminho da resposta é: candidates[0].content.parts[0].text
                    string respostaTexto = result.candidates[0].content.parts[0].text;
                    lblRespostaIA.Text = respostaTexto;
                }
                else
                {
                    // Se a API der um erro, vamos tentar mostrar uma mensagem amigável
                    try
                    {
                        dynamic errorResult = JsonConvert.DeserializeObject(jsonResponse);
                        string status = errorResult?.error?.status; // Pega o status do erro
                        string message = errorResult?.error?.message; // Pega a mensagem

                        if (status == "UNAVAILABLE" || (message != null && message.Contains("overloaded")))
                        {
                            // ESTA É A SUA MENSAGEM PROFISSIONAL:
                            lblRespostaIA.Text = "Desculpe, o serviço está sobrecarregado no momento. Por favor, tente novamente em alguns segundos.";
                        }
                        else if (status == "NOT_FOUND")
                        {
                            lblRespostaIA.Text = "Erro: O modelo de IA não foi encontrado. (Verifique o nome do modelo no código)";
                        }
                        else
                        {
                            // Para qualquer outro erro (chave inválida, etc.), mostre o erro técnico
                            lblRespostaIA.Text = $"Erro da API: {jsonResponse}";
                        }
                    }
                    catch
                    {
                        // Se o JSON do erro for estranho, apenas mostre o texto bruto
                        lblRespostaIA.Text = $"Erro da API: {jsonResponse}";
                    }
                }
            }
            catch (Exception ex)
            {
                // Erro de rede ou de JSON
                lblRespostaIA.Text = "Ocorreu um erro na requisição: " + ex.Message;
            }
        }

        private void txtChatIAResposta_KeyDown(object sender, KeyEventArgs e)
        {
            // Verifica se a tecla pressionada foi 'Enter' E se a tecla 'Shift' NÃO estava pressionada
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                // 1. Impede que o 'Enter' faça a ação padrão (que é o som de "ding" do Windows)
                e.SuppressKeyPress = true;
                e.Handled = true;

                // 2. Chama o mesmo método que o seu botão de enviar chama
                // (Usamos 'null, null' porque não precisamos dos argumentos do clique)
                picChatIAEnviar_Click(null, null);
            }

            // Se o usuário apertar Shift + Enter, o 'if' acima vai falhar,
            // e o textbox vai fazer a ação padrão (que é criar uma nova linha)
        }

        private void chtResumoStatus_Click(object sender, EventArgs e)
        {

        }

        private void TdsAtribuidoA_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnTdsLimpar_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    // 1. RESETAR TODOS OS COMBOBOXES para o índice 0 ("Selecione")
                    cmbPrioridade.SelectedIndex = 0;
                    cmbCategoria.SelectedIndex = 0;
                    cmbSolicitante.SelectedIndex = 0;
                    cmbStatus.SelectedIndex = 0;
                    cmbEmpresa.SelectedIndex = 0;
                    cmbAtribuidoA.SelectedIndex = 0;

                    // 2. RESETAR O DATEPICKER
                    isDataFiltroSelecionada = false;
                    dtpFiltroData.CustomFormat = "Insira as datas";
                    dtpFiltroData.Value = DateTime.Now; // Volta para a data atual

                    // 3. RECARREGAR A LISTA COMPLETA
                    CarregarTodosOsChamados();

                    // 4. Fechar o painel de filtros
                    pnlFiltros.Visible = false;

                }


                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao limpar os filtros: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnConversaReabrirChamado_Click(object sender, EventArgs e)
        {
            if (_chamadoAbertoAtualmente == null) return;

            DialogResult confirma = MessageBox.Show(
                "Deseja realmente REABRIR este chamado?",
                "Reabrir Chamado",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirma == DialogResult.Yes)
            {
                try
                {
                    // 1. Atualiza o status no banco
                    Database.AtualizarStatusChamado(_chamadoAbertoAtualmente.ID, "Reaberto");

                    // 2. Adiciona uma mensagem automática no chat avisando que foi reaberto
                    string autor = this.usuarioLogado.Nome;
                    string role = this.usuarioLogado.Role;
                    Database.SalvarMensagem(_chamadoAbertoAtualmente.ID, autor, "--- O CHAMADO FOI REABERTO ---", role);

                    // 3. Atualiza a tela
                    MessageBox.Show("Chamado reaberto com sucesso!");

                    // Atualiza as listas do fundo
                    CarregarChamadosNovos();
                    CarregarChamadosAtribuidos();

                    // Recarrega a conversa atual para atualizar o status e os botões
                    // Precisamos buscar o chamado atualizado do banco para garantir
                    // Se você não tiver um método para buscar um único chamado, 
                    // atualize o objeto manualmente:
                    _chamadoAbertoAtualmente.Status = "Reaberto";
                    CarregarConversaDoChamado(_chamadoAbertoAtualmente);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao reabrir: " + ex.Message);
                }
            }
        }

        private void CriaCardInicialDoChamado(Chamado chamado)
        {
            if (pnlMensagensContainer == null) return;

            // 1. O Card Principal (Container)
            Panel card = new Panel();
            card.BackColor = Color.White; // Fundo branco para destacar
            card.Padding = new Padding(15);
            card.Margin = new Padding(20, 10, 20, 20);
            card.Dock = DockStyle.Top;
            card.AutoSize = true;
            // Uma borda sutil
            card.BorderStyle = BorderStyle.FixedSingle;

            // 2. Layout interno (usando FlowLayoutPanel para empilhar os itens dentro do card)
            FlowLayoutPanel layoutInterno = new FlowLayoutPanel();
            layoutInterno.Dock = DockStyle.Fill;
            layoutInterno.FlowDirection = FlowDirection.TopDown;
            layoutInterno.AutoSize = true;
            layoutInterno.WrapContents = false;
            layoutInterno.Width = pnlMensagensContainer.Width - 60; // Ajuste de largura

            // --- TÍTULO E ID ---
            Label lblTitulo = new Label();
            lblTitulo.Text = $"#{chamado.ID} - {chamado.Titulo}";
            lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitulo.AutoSize = true;
            lblTitulo.Margin = new Padding(0, 0, 0, 10);

            // --- DETALHES (Prioridade / Categoria) ---
            Label lblDetalhes = new Label();
            lblDetalhes.Text = $"Categoria: {chamado.Categoria}  |  Prioridade: {chamado.Prioridade}  |  Data: {chamado.Data}";
            lblDetalhes.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblDetalhes.ForeColor = Color.DimGray;
            lblDetalhes.AutoSize = true;
            lblDetalhes.Margin = new Padding(0, 0, 0, 10);

            // --- DESCRIÇÃO (Texto do usuário) ---
            Label lblDescricaoTitulo = new Label();
            lblDescricaoTitulo.Text = "Descrição do Problema:";
            lblDescricaoTitulo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDescricaoTitulo.AutoSize = true;

            Label lblDescricao = new Label();
            lblDescricao.Text = chamado.Descricao;
            lblDescricao.Font = new Font("Segoe UI", 10F);
            lblDescricao.AutoSize = true;
            lblDescricao.MaximumSize = new Size(layoutInterno.Width - 10, 0); // Quebra de linha automática
            lblDescricao.Margin = new Padding(0, 0, 0, 15);

            // --- ADICIONANDO OS TEXTOS AO LAYOUT ---
            layoutInterno.Controls.Add(lblTitulo);
            layoutInterno.Controls.Add(lblDetalhes);
            layoutInterno.Controls.Add(lblDescricaoTitulo);
            layoutInterno.Controls.Add(lblDescricao);

            // --- IMAGEM / ANEXO (Atualizado para melhor visualização) ---
            if (chamado.Imagem != null && chamado.Imagem.Length > 0)
            {
                Label lblAnexo = new Label();
                lblAnexo.Text = "📎 Anexo enviado na abertura:"; // Ícone de clipe adicionado
                lblAnexo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                lblAnexo.ForeColor = Color.FromArgb(0, 122, 204); // Azul padrão
                lblAnexo.AutoSize = true;
                lblAnexo.Margin = new Padding(0, 10, 0, 5);

                PictureBox picAnexo = new PictureBox();
                picAnexo.SizeMode = PictureBoxSizeMode.Zoom;
                picAnexo.Size = new Size(400, 300); // Tamanho aumentado para ver melhor
                picAnexo.BorderStyle = BorderStyle.FixedSingle; // Borda para destacar do fundo branco
                picAnexo.Image = BytesParaImagem(chamado.Imagem);
                picAnexo.Cursor = Cursors.Hand;

                // Clique na imagem para abrir grande (Visualizador)
                picAnexo.Click += (s, e) => {
                    Form preview = new Form();
                    preview.Text = "Visualizar Anexo";
                    preview.Size = new Size(800, 600);
                    preview.StartPosition = FormStartPosition.CenterScreen;
                    // Ícone do form se quiser: preview.Icon = this.Icon; 

                    PictureBox p = new PictureBox
                    {
                        Dock = DockStyle.Fill,
                        Image = picAnexo.Image,
                        SizeMode = PictureBoxSizeMode.Zoom
                    };
                    preview.Controls.Add(p);
                    preview.ShowDialog();
                };

                layoutInterno.Controls.Add(lblAnexo);
                layoutInterno.Controls.Add(picAnexo);
            }

            // Adiciona o layout ao Card, e o Card ao Container Principal
            card.Controls.Add(layoutInterno);
            pnlMensagensContainer.Controls.Add(card);

            // Joga ele para o topo visualmente
            card.BringToFront();
        }

        private void AtualizarPreviewAnexos()
        {
            // 1. Limpa o visual atual (as miniaturas antigas)
            flpPreviewAnexos.Controls.Clear();

            // 2. Verifica a quantidade de arquivos
            int qtd = _listaAnexos.Count;

            if (qtd == 0)
            {
                // --- SEM ARQUIVOS ---
                flpPreviewAnexos.Visible = false;
                if (lblSetaAnexos != null) lblSetaAnexos.Visible = false; // Esconde a seta
                lnkSelecionarArquivo.Text = "selecione um arquivo";
                lnkSelecionarArquivo.LinkColor = Color.Blue;
            }
            else
            {
                // --- COM ARQUIVOS ---
                // Mostra a seta
                if (lblSetaAnexos != null)
                {
                    lblSetaAnexos.Visible = true;
                    lblSetaAnexos.Text = "▼"; // Já começa apontando para baixo
                }

                // Mostra o painel automaticamente para o usuário ver o que selecionou
                flpPreviewAnexos.Visible = true;

                // Atualiza o texto do link
                lnkSelecionarArquivo.Text = $"{qtd} arquivo(s) (Adicionar mais...)";

                // --- GERAÇÃO DOS CARDS ---
                foreach (string caminho in _listaAnexos)
                {
                    Panel pnlArquivo = new Panel();
                    pnlArquivo.Size = new Size(60, 60);
                    pnlArquivo.BorderStyle = BorderStyle.FixedSingle;
                    pnlArquivo.Margin = new Padding(3);

                    PictureBox picThumb = new PictureBox();
                    picThumb.Dock = DockStyle.Fill;
                    picThumb.SizeMode = PictureBoxSizeMode.Zoom;
                    picThumb.Cursor = Cursors.Hand; // Mãozinha para indicar clique

                    try
                    {
                        // Carrega a imagem sem travar o arquivo
                        using (var bmpTemp = new Bitmap(caminho))
                        {
                            // Cria uma CÓPIA em memória para o thumbnail
                            // Isso é crucial para não dar erro quando o 'using' fechar o arquivo
                            Image imgCopia = new Bitmap(bmpTemp);
                            picThumb.Image = imgCopia;

                            // --- EVENTO DE CLIQUE PARA ABRIR O OVERLAY (ZOOM) ---
                            picThumb.Click += (s, e) =>
                            {
                                // Cria uma nova cópia limpa para passar para o visualizador
                                // (Garante que não haja conflito de threads ou GDI+)
                                Image imagemParaZoom = new Bitmap(imgCopia);
                                AbrirImagemNoOverlay(imagemParaZoom);
                            };
                            // ----------------------------------------------------
                        }
                    }
                    catch
                    {
                        // Se falhar (ex: não é imagem), mostra um fundo cinza
                        picThumb.BackColor = Color.LightGray;
                    }

                    // Botão de Remover
                    Button btnRemover = new Button();
                    btnRemover.Text = "X";
                    btnRemover.Size = new Size(20, 20);
                    btnRemover.ForeColor = Color.White;
                    btnRemover.BackColor = Color.Red;
                    btnRemover.FlatStyle = FlatStyle.Flat;
                    btnRemover.FlatAppearance.BorderSize = 0;
                    btnRemover.Font = new Font("Arial", 6, FontStyle.Bold);
                    btnRemover.Location = new Point(38, 0);
                    btnRemover.Cursor = Cursors.Hand;

                    btnRemover.Click += (s, e) =>
                    {
                        _listaAnexos.Remove(caminho);
                        AtualizarPreviewAnexos(); // Chama recursivamente para atualizar a contagem
                    };

                    pnlArquivo.Controls.Add(btnRemover);
                    pnlArquivo.Controls.Add(picThumb);
                    flpPreviewAnexos.Controls.Add(pnlArquivo);
                }
            }
        }

        private void lblSetaAnexos_Click(object sender, EventArgs e)
        {
            // Inverte a visibilidade do painel (se tá aberto, fecha; se tá fechado, abre)
            flpPreviewAnexos.Visible = !flpPreviewAnexos.Visible;

            // Muda o desenho da setinha dependendo se o painel está visível ou não
            if (flpPreviewAnexos.Visible)
            {
                lblSetaAnexos.Text = "▼"; // Aponta para baixo (Aberto)
            }
            else
            {
                lblSetaAnexos.Text = "▶"; // Aponta para o lado (Fechado)
            }
        }

        private void ConfigurarVisualizadorOverlay()
        {
            // 1. Configura o Painel de Fundo (Escuro)
            pnlOverlayImagem = new Panel();
            pnlOverlayImagem.Dock = DockStyle.Fill; // Cobre a tela toda
            pnlOverlayImagem.BackColor = Color.FromArgb(30, 30, 30); // Fundo cinza quase preto
            pnlOverlayImagem.Visible = false; // Começa escondido
            pnlOverlayImagem.Parent = this; // Adiciona ao Form
            pnlOverlayImagem.BringToFront(); // Garante que fique na frente de tudo

            // 2. Configura a Imagem Grande
            picImagemFull = new PictureBox();
            picImagemFull.SizeMode = PictureBoxSizeMode.Zoom; // Começa ajustada
            picImagemFull.Size = new Size(800, 600); // Tamanho inicial
            picImagemFull.BackColor = Color.Transparent;
            picImagemFull.Cursor = Cursors.Hand; // Mãozinha para indicar que pode mexer
            pnlOverlayImagem.Controls.Add(picImagemFull); // Adiciona dentro do painel

            // 3. Configura o Botão Fechar (X)
            btnFecharOverlay = new Button();
            btnFecharOverlay.Text = "X";
            btnFecharOverlay.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnFecharOverlay.ForeColor = Color.White;
            btnFecharOverlay.BackColor = Color.Red;
            btnFecharOverlay.FlatStyle = FlatStyle.Flat;
            btnFecharOverlay.FlatAppearance.BorderSize = 0;
            btnFecharOverlay.Size = new Size(40, 40);
            btnFecharOverlay.Location = new Point(pnlOverlayImagem.Width - 50, 10); // Canto superior direito
            btnFecharOverlay.Anchor = AnchorStyles.Top | AnchorStyles.Right; // Gruda no canto
            btnFecharOverlay.Cursor = Cursors.Hand;

            // Eventos do Botão Fechar
            btnFecharOverlay.Click += (s, e) => FecharOverlay();
            pnlOverlayImagem.Controls.Add(btnFecharOverlay);

            // --- EVENTOS DE ZOOM E ARRASTAR ---
            // Zoom com a rodinha do mouse
            pnlOverlayImagem.MouseWheel += Evento_ZoomImagem;
            picImagemFull.MouseWheel += Evento_ZoomImagem; // Garante que funcione se o mouse estiver em cima da foto

            // Arrastar a imagem (Pan)
            picImagemFull.MouseDown += (s, e) => { _arrastando = true; _posicaoArrasto = e.Location; };
            picImagemFull.MouseUp += (s, e) => { _arrastando = false; };
            picImagemFull.MouseMove += (s, e) =>
            {
                if (_arrastando)
                {
                    picImagemFull.Left += e.X - _posicaoArrasto.X;
                    picImagemFull.Top += e.Y - _posicaoArrasto.Y;
                }
            };
        }

        // Abre o visualizador
        private void AbrirImagemNoOverlay(Image imagem)
        {
            _imagemOriginalOverlay = imagem; // Salva a original
            _zoomAtual = 1.0f; // Reseta o zoom

            // Configura tamanho inicial (90% da tela para não ficar gigante de cara)
            int larguraInicial = (int)(pnlOverlayImagem.Width * 0.9);
            int alturaInicial = (int)(pnlOverlayImagem.Height * 0.9);

            picImagemFull.Image = imagem;
            picImagemFull.Size = new Size(larguraInicial, alturaInicial);

            // Centraliza
            picImagemFull.Left = (pnlOverlayImagem.Width - picImagemFull.Width) / 2;
            picImagemFull.Top = (pnlOverlayImagem.Height - picImagemFull.Height) / 2;

            pnlOverlayImagem.Visible = true;
            pnlOverlayImagem.BringToFront();
            pnlOverlayImagem.Focus(); // Foca para o scroll funcionar
        }

        // Fecha o visualizador
        private void FecharOverlay()
        {
            pnlOverlayImagem.Visible = false;
        }

        // Lógica do Zoom (Rodinha do Mouse)
        private void Evento_ZoomImagem(object sender, MouseEventArgs e)
        {
            if (!pnlOverlayImagem.Visible) return;

            // Define a velocidade do zoom
            float incremento = 0.1f;

            if (e.Delta > 0) _zoomAtual += incremento; // Roda pra cima = Zoom In
            else _zoomAtual -= incremento;             // Roda pra baixo = Zoom Out

            // Limites do zoom (Mínimo 10%, Máximo 500%)
            if (_zoomAtual < 0.1f) _zoomAtual = 0.1f;
            if (_zoomAtual > 5.0f) _zoomAtual = 5.0f;

            // Calcula novo tamanho
            int novaLargura = (int)(_imagemOriginalOverlay.Width * _zoomAtual);
            int novaAltura = (int)(_imagemOriginalOverlay.Height * _zoomAtual);

            // Aplica
            picImagemFull.SizeMode = PictureBoxSizeMode.StretchImage; // Importante para o zoom funcionar customizado
            picImagemFull.Size = new Size(novaLargura, novaAltura);

            // Opcional: Tenta manter centralizado ou focado (cálculo simples de recentralizar se diminuir muito)
            if (_zoomAtual <= 1.0f)
            {
                picImagemFull.Left = (pnlOverlayImagem.Width - picImagemFull.Width) / 2;
                picImagemFull.Top = (pnlOverlayImagem.Height - picImagemFull.Height) / 2;
            }
        }

        private void LimparCampoDeResposta()
        {
            // 1. Limpa o texto
            if (txtConversaResposta != null)
                txtConversaResposta.Text = "";

            // 2. Limpa a lista de arquivos na memória
            if (_listaAnexos != null)
                _listaAnexos.Clear();

            // 3. Atualiza o visual (esconde o painel de preview e reseta o link)
            AtualizarPreviewAnexos();
        }

        private string FormatarTempoRelativo(DateTime data)
        {
            TimeSpan diferenca = DateTime.Now - data;

            if (diferenca.TotalSeconds < 60)
                return "Agora";

            if (diferenca.TotalMinutes < 60)
                return $"há {diferenca.Minutes} min";

            if (diferenca.TotalHours < 24)
                return $"há {diferenca.Hours} h";

            if (diferenca.TotalDays < 2)
                return "Ontem";

            if (diferenca.TotalDays < 30)
                return $"há {diferenca.Days} dias";

            // Se for muito antigo, mostra a data normal
            return data.ToString("dd/MM/yyyy");
        }

        
    } // Fim da classe TelaPrincipal
} // Fim do namespace