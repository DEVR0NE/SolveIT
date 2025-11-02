using SistemaLogin.Data;
using SistemaLogin.Properties; // Para acessar as Configurações (Settings)
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO; // Necessário para converter a imagem em bytes
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;


namespace SistemaLogin
{
    public partial class TelaPrincipal : Form
    {
        // Variável para guardar os dados do usuário logado
        private UsuarioLogado usuarioLogado;
        private byte[] novaFotoPerfil = null; // <-- Variável para guardar a foto nova

        // --- CONSTANTES DE PLACEHOLDER PARA ABRIR CHAMADO ---
        private const string PlaceholderTitulo = "Título";
        private const string PlaceholderNomeSolicitante = "Nome";
        private const string PlaceholderPrioridade = "Selecione";
        private const string PlaceholderCategoria = "Selecione";
        private const string PlaceholderEmailContato = "seunome@suaempresa.com";
        private const string PlaceholderDescricao = "Escreva aqui a descrição";
        private const string PlaceholderArquivo = "Selecione o arquivo";

        // --- CONSTANTES DE PLACEHOLDER PARA MEU PERFIL ---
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

            // 2. CHAMA A LÓGICA DE PERMISSÕES (NOVO!)
            SetupPermissoes();

            // 3. Configurações Iniciais da Tela
            dgvNovosChamados.AutoGenerateColumns = false;
            dgvChamadosAtribuidos.AutoGenerateColumns = false;

            SetupGridStyles(dgvNovosChamados);
            SetupGridStyles(dgvChamadosAtribuidos);

            // 4. Personalização (o IF antigo de "Usuario" não é mais necessário aqui)
            lblBoasVindas.Text = "Olá, " + this.usuarioLogado.Nome.Split(' ')[0];

            // (Pode apagar este IF, pois o SetupPermissoes já cuida disso)
            // if (this.usuarioLogado.Role == "Usuario") { ... } 

            // 5. Define view inicial e carrega dados
            MostrarPainel(pnlDashboard);
            CarregarChamadosNovos();
            CarregarChamadosAtribuidos();

            // [CORREÇÃO] Carrega as DUAS tabelas
            CarregarChamadosDashboard();

            // 6. Configura os placeholders
            SetupAbrirChamadoPlaceholders();
            SetupPerfilPlaceholders();
        }

        // [CORREÇÃO] Método renomeado de "CarregarChamados" para "CarregarChamadosNovos"
        private void CarregarChamados()
        {

            try
            {
                // 1. CHAMA AS DUAS FUNÇÕES SEPARADAS DO BANCO DE DADOS
                DataTable chamadosNovosDT = Database.BuscarChamadosNovos();
                DataTable chamadosAtribuidosDT = Database.BuscarChamadosAtribuidos();

                // 2. CONVERTE OS DADOS E PREENCHE OS DOIS GRIDS
                this.dgvNovosChamados.DataSource = Database.ConverterDataTableParaLista(chamadosNovosDT);
                this.dgvChamadosAtribuidos.DataSource = Database.ConverterDataTableParaLista(chamadosAtribuidosDT);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar os dados no Dashboard: " + ex.Message, "Erro Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CarregarChamadosDashboard()
        {
            try
            {
                // 1. CHAMA AS DUAS FUNÇÕES SEPARADAS DO BANCO DE DADOS
                DataTable chamadosNovosDT = Database.BuscarChamadosNovos();
                DataTable chamadosAtribuidosDT = Database.BuscarChamadosAtribuidos();

                // 2. CONVERTE OS DADOS PARA O SEU FORMATO LIST<CHAMADO> (USANDO O TRADUTOR)
                List<Chamado> novosChamados = Database.ConverterDataTableParaLista(chamadosNovosDT);
                List<Chamado> chamadosAtribuidos = Database.ConverterDataTableParaLista(chamadosAtribuidosDT);

                // 3. PREENCHE AS TABELAS
                this.dgvNovosChamados.DataSource = novosChamados;
                this.dgvChamadosAtribuidos.DataSource = chamadosAtribuidos;

                // VERIFICAÇÃO DE DADOS (OPCIONAL: REMOVER DEPOIS)
                // MessageBox.Show($"Novos Chamados: {novosChamados.Count} | Atribuídos: {chamadosAtribuidos.Count}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar o Dashboard: " + ex.Message, "Erro Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Navegação entre Views (Painéis)
        // Método central para trocar de "página"
        private void MostrarPainel(Panel painelParaMostrar)
        {
            // Esconde todos os painéis de conteúdo
            pnlDashboard.Visible = false;
            pnlAbrirChamado.Visible = false;
            pnlRelatorios.Visible = true;
            pnlTodosChamados.Visible = false;
            pnlConfiguracoes.Visible = false;
            pnlPerfil.Visible = false;

            // Mostra apenas o painel desejado
            if (painelParaMostrar != null)
            {
                painelParaMostrar.Visible = true;
            }
        }

        // --- MÉTODOS DE CLIQUE DO MENU ---

        // Botão Home (label3)
        private void label3_Click(object sender, EventArgs e)
        {
            MostrarPainel(pnlDashboard);

            // [CORREÇÃO] Atualiza as DUAS tabelas ao voltar para a Home
            CarregarChamados();
            CarregarChamados();
        }

        // Botão Todos os Chamados (label4)
        private void label4_Click(object sender, EventArgs e)
        {
            MostrarPainel(pnlTodosChamados);
            // CarregarTodosChamados(); // (Crie e chame um método para carregar dados neste painel)
        }
        private void label5_Click(object sender, EventArgs e)
        {
            MostrarPainel(pnlRelatorios); // Mostra o painel de Relatórios
            CarregarRelatoriosDashboard(); // Chama o método que preenche os dados
        }
        private void CarregarRelatoriosDashboard()
        {

            // 1. BUSCA E CONVERTE OS DADOS DO BANCO
            // [CORREÇÃO] AQUI ESTAVA O ERRO. MUDAMOS PARA O MÉTODO CORRETO:
            DataTable todosChamadosDT = Database.BuscarTodosOsChamados();

            // A função ConverterDataTableParaLista está na classe Database
            List<Chamado> todosOsChamados = Database.ConverterDataTableParaLista(todosChamadosDT);

            // 2. CALCULA AS CONTAGENS USANDO LINQ
            int abertos = todosOsChamados.Count(c => c.Status != null && c.Status.Trim().ToLower() == "aberto");
            int emAndamento = todosOsChamados.Count(c => c.Status != null && c.Status.Trim().ToLower() == "em andamento");
            int reabertos = todosOsChamados.Count(c => c.Status != null && c.Status.Trim().ToLower() == "reaberto");
            int encerrados = todosOsChamados.Count(c => c.Status != null && c.Status.Trim().ToLower() == "encerrado");

            // 3. ATUALIZA OS LABELS DE RESUMO (Substitua os nomes pelos seus, ex: lblTotalAberto)

            lblTotalAbertos.Text = abertos.ToString();
            lblTotalEmAndamento.Text = emAndamento.ToString();
            lblTotalReabertos.Text = reabertos.ToString();
            lblTotalEncerrados.Text = encerrados.ToString();


            // 4. CRIAR O GRÁFICO DE PIZZA (RESUMO DE STATUS)
            string nomeSeriePizza = "Status";
            chtResumoStatus.Series.Clear();
            chtResumoStatus.Series.Add(nomeSeriePizza);
            chtResumoStatus.Series[nomeSeriePizza].ChartType = SeriesChartType.Pie;

            if (abertos > 0) chtResumoStatus.Series[nomeSeriePizza].Points.AddXY("Aberto", abertos);
            if (emAndamento > 0) chtResumoStatus.Series[nomeSeriePizza].Points.AddXY("Em Andamento", emAndamento);
            if (reabertos > 0) chtResumoStatus.Series[nomeSeriePizza].Points.AddXY("Reaberto", reabertos);
            if (encerrados > 0) chtResumoStatus.Series[nomeSeriePizza].Points.AddXY("Encerrado", encerrados);

            // 5. CRIAR O GRÁFICO DE LINHAS (CHAMADOS POR MÊS)
            string nomeSerieLinha = "Chamados";
            chtChamadosPorMes.Series.Clear();
            chtChamadosPorMes.Series.Add(nomeSerieLinha);
            chtChamadosPorMes.Series[nomeSerieLinha].ChartType = SeriesChartType.Line;

            var chamadosPorMes = todosOsChamados
                .Where(c => c.Data != DateTime.MinValue)
                .GroupBy(c => c.Data.ToString("MMM/yy"))
                .OrderBy(g => g.Min(c => c.Data))
                .Select(g => new { Mes = g.Key, Contagem = g.Count() })
                .ToList();

            foreach (var item in chamadosPorMes)
            {
                chtChamadosPorMes.Series[nomeSerieLinha].Points.AddXY(item.Mes, item.Contagem);
            }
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
            PreencherCamposPerfil(); // Preenche os dados ao abrir a view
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
                // Limpa o token do banco
                Database.LimparToken(this.usuarioLogado.Email);

                // Limpa o token do PC
                Settings.Default.RememberMe = false;
                Settings.Default.RememberedEmail = "";
                Settings.Default.RememberedToken = "";
                Settings.Default.Save();

                // Reinicia a aplicação. Isso fecha tudo e roda o Program.cs do zero.
                Application.Restart();
            }
        }
        #endregion

        #region Lógica da Tela Abrir Chamado
        private void SetupAbrirChamadoPlaceholders()
        {
            // (Conecte os eventos Enter/Leave no Design)
        }

        // ... (Eventos Enter/Leave da Tela Abrir Chamado) ...

        private void btnConfirmarChamado_Click(object sender, EventArgs e)
        {
            // (Validação dos campos)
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

                // [CORREÇÃO] Atualiza a tabela de novos chamados
                CarregarChamadosDashboard();

                MostrarPainel(pnlDashboard); // Volta para a Home
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro ao salvar o chamado: " + ex.Message, "Erro de Banco de Dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimparCamposAbrirChamado()
        {
            // Limpa os campos para ficarem em branco
            txtTituloChamado.Text = "";
            txtSolicitanteChamado.Text = "";
            cmbPrioridadeChamado.Text = "";
            cmbCategoriaChamado.Text = "";
            txtEmailContato.Text = "";
            txtDescricaoChamado.Text = "";
        }

        private void butaocancelar_Click(object sender, EventArgs e) // Botão Cancelar do Abrir Chamado
        {
            LimparCamposAbrirChamado();
            MostrarPainel(pnlDashboard); // Volta para a Home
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
            // Conecta os eventos Enter/Leave para cada campo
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

            // Define o estado visual inicial (chamando o Preencher)
            PreencherCamposPerfil();
        }

        // Preenche os campos com os dados atuais do usuário
        private void PreencherCamposPerfil()
        {
            lblBoasVindas1.Text = this.usuarioLogado.Nome; // Label principal do perfil
            txtPerfilNomeUsuario.Text = this.usuarioLogado.Nome.Split(' ')[0]; // Pega só o primeiro nome
            txtPerfilNomeCompleto.Text = this.usuarioLogado.Nome;
            txtPerfilEmail.Text = this.usuarioLogado.Email;
            txtPerfilTelefone.Text = this.usuarioLogado.Telefone;
            // lblPerfilRole.Text = this.usuarioLogado.Role;  
            txtPerfilArea.Text = "Help Desk";
            txtPerfilDataCadastro.Text = this.usuarioLogado.DataCadastro.ToString("dd/MM/yyyy");

            // 1. Sincroniza a variável 'novaFoto' com a foto que veio do banco
            this.novaFotoPerfil = this.usuarioLogado.FotoPerfil;

            // 2. Tenta carregar a imagem do banco
            Image fotoAtual = BytesParaImagem(this.novaFotoPerfil);
            if (fotoAtual != null)
            {
                picPerfilFoto.Image = fotoAtual;
            }

            // Força os campos a parecerem placeholders (cinza) se estiverem vazios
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
                // 1. Pega os dados dos campos de texto
                string novoNome = txtPerfilNomeCompleto.Text;
                string novoTelefone = txtPerfilTelefone.Text;
                if (novoTelefone == PlaceholderPerfilTelefone) novoTelefone = "";

                // 2. Chama o método do banco para atualizar TUDO
                Database.AtualizarPerfilUsuario(
                    this.usuarioLogado.Email,   // O email atual (chave de busca)
                    novoNome,
                    novoTelefone,
                    this.novaFotoPerfil         // A nova foto (em bytes)
                );

                // 3. ATUALIZA o "crachá" (usuarioLogado) local
                this.usuarioLogado.Nome = novoNome;
                this.usuarioLogado.Telefone = novoTelefone;
                this.usuarioLogado.FotoPerfil = this.novaFotoPerfil;

                // Atualiza também a saudação principal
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
            // Ao cancelar, recarrega os dados originais (inclusive a foto)
            PreencherCamposPerfil();
            MostrarPainel(pnlDashboard);
        }
        #endregion

        #region Eventos Vazios (mantidos para compatibilidade)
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
        private void pnlRelatorios_Paint(object sender, PaintEventArgs e)
        {
        
            {
                // 1. BUSCA E CONVERTE OS DADOS DO BANCO
                // [CORREÇÃO] AQUI ESTAVA O ERRO. MUDAMOS PARA O MÉTODO CORRETO:
                DataTable todosChamadosDT = Database.BuscarTodosOsChamados();

                // A função ConverterDataTableParaLista está na classe Database
                List<Chamado> todosOsChamados = Database.ConverterDataTableParaLista(todosChamadosDT);

                // 2. CALCULA AS CONTAGENS USANDO LINQ
                int abertos = todosOsChamados.Count(c => c.Status != null && c.Status.Trim().ToLower() == "aberto");
                int emAndamento = todosOsChamados.Count(c => c.Status != null && c.Status.Trim().ToLower() == "em andamento");
                int reabertos = todosOsChamados.Count(c => c.Status != null && c.Status.Trim().ToLower() == "reaberto");
                int encerrados = todosOsChamados.Count(c => c.Status != null && c.Status.Trim().ToLower() == "encerrado");

                // 3. ATUALIZA OS LABELS DE RESUMO (Substitua os nomes pelos seus, ex: lblTotalAberto)
                lblTotalAbertos.Text = abertos.ToString();
                lblTotalEmAndamento.Text = emAndamento.ToString();
                lblTotalReabertos.Text = reabertos.ToString();
                lblTotalEncerrados.Text = encerrados.ToString();

                // 4. CRIAR O GRÁFICO DE PIZZA (RESUMO DE STATUS)
                string nomeSeriePizza = "Status";
                chtResumoStatus.Series.Clear();
                chtResumoStatus.Series.Add(nomeSeriePizza);
                chtResumoStatus.Series[nomeSeriePizza].ChartType = SeriesChartType.Pie;

                if (abertos > 0) chtResumoStatus.Series[nomeSeriePizza].Points.AddXY("Aberto", abertos);
                if (emAndamento > 0) chtResumoStatus.Series[nomeSeriePizza].Points.AddXY("Em Andamento", emAndamento);
                if (reabertos > 0) chtResumoStatus.Series[nomeSeriePizza].Points.AddXY("Reaberto", reabertos);
                if (encerrados > 0) chtResumoStatus.Series[nomeSeriePizza].Points.AddXY("Encerrado", encerrados);

                // 5. CRIAR O GRÁFICO DE LINHAS (CHAMADOS POR MÊS)
                string nomeSerieLinha = "Chamados";
                chtChamadosPorMes.Series.Clear();
                chtChamadosPorMes.Series.Add(nomeSerieLinha);
                chtChamadosPorMes.Series[nomeSerieLinha].ChartType = SeriesChartType.Line;

                var chamadosPorMes = todosOsChamados
                    .Where(c => c.Data != DateTime.MinValue)
                    .GroupBy(c => c.Data.ToString("MMM/yy"))
                    .OrderBy(g => g.Min(c => c.Data))
                    .Select(g => new { Mes = g.Key, Contagem = g.Count() })
                    .ToList();

                foreach (var item in chamadosPorMes)
                {
                    chtChamadosPorMes.Series[nomeSerieLinha].Points.AddXY(item.Mes, item.Contagem);
                }
            }
        }
       
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void pictureBox3_Click(object sender, EventArgs e) { }
        private void dgvNovosChamados_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        // [CORREÇÃO] Método de Estilo agora é REUTILIZÁVEL para qualquer grid
        private void SetupGridStyles(DataGridView dgv)
        {
            // --- Aparência Geral ---
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(224, 224, 224); // Linha divisória cinza clara
            dgv.RowHeadersVisible = false; // Esconde a coluna lateral cinza
            dgv.AllowUserToResizeRows = false; // Trava a altura da linha

            // --- Fontes e Altura ---
            dgv.RowTemplate.Height = 40; // Aumenta a altura da linha
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.DefaultCellStyle.Padding = new Padding(5, 0, 5, 0); // Espaçamento interno

            // --- Cor de Seleção ---
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 242, 255); // Azul bem claro
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            // --- Estilo do Cabeçalho (Header) ---
            dgv.EnableHeadersVisualStyles = false; // Permite customizar o header
            dgv.ColumnHeadersHeight = 35; // Altura do cabeçalho
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 248); // Fundo cinza claro
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(64, 64, 64); // Texto escuro
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // --- Estilo das Linhas Alternadas ---
            dgv.RowsDefaultCellStyle.BackColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 252, 252);
        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e) { }
        private void label13_Click(object sender, EventArgs e) { }
        private void lblBoasVindas_Click(object sender, EventArgs e) { }
        private void pnlPerfil_Paint(object sender, PaintEventArgs e) { }
        private void lblBoasVindas1_Click(object sender, EventArgs e) { }

        #endregion

        private void TelaPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Verifica se o usuário está fechando pelo botão "X"
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult resultado = MessageBox.Show(
                    "Você tem certeza que deseja sair?",
                    "Confirmar saída",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (resultado == DialogResult.Yes)
                {
                    Application.Exit();
                }
                else
                {
                    e.Cancel = true;
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }

        // Método auxiliar para converter bytes do banco em Imagem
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
            // Configura o OpenFileDialog
            openFileDialog1.Title = "Selecionar Foto de Perfil";
            openFileDialog1.Filter = "Arquivos de Imagem|*.jpg;*.jpeg;*.png;*.bmp|Todos os arquivos|*.*";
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

        // Evento para pintar as TAGS de prioridade da TABELA 1
        private void dgvNovosChamados_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            // [CORREÇÃO] Nome da coluna "colprioridade" (como estava no seu código)
            if (e.RowIndex >= 0 && dgvNovosChamados.Columns[e.ColumnIndex].Name == "colprioridade")
            {
                e.Handled = true;
                e.PaintBackground(e.CellBounds, true);

                if (e.Value != null)
                {
                    string valor = e.Value.ToString();
                    Color corTag = Color.Transparent;
                    Color corTexto = Color.White;

                    switch (valor.ToLower())
                    {
                        case "urgente":
                            corTag = Color.FromArgb(220, 53, 69); // Vermelho
                            break;
                        case "alta":
                            corTag = Color.FromArgb(255, 160, 0); // Laranja
                            break;
                        case "media":
                            corTag = Color.FromArgb(255, 220, 0); // Amarelo
                            corTexto = Color.Black;
                            break;
                        case "baixa":
                            corTag = Color.FromArgb(40, 167, 69); // Verde
                            break;
                        default:
                            TextRenderer.DrawText(e.Graphics, valor, e.CellStyle.Font, e.CellBounds, e.CellStyle.ForeColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                            return;
                    }

                    int tagWidth = 70;
                    int tagHeight = 22;
                    Rectangle tagRect = new Rectangle(
                        e.CellBounds.X + (e.CellBounds.Width - tagWidth) / 2,
                        e.CellBounds.Y + (e.CellBounds.Height - tagHeight) / 2,
                        tagWidth,
                        tagHeight
                    );

                    using (Brush tagBrush = new SolidBrush(corTag))
                    {
                        e.Graphics.FillRectangle(tagBrush, tagRect);
                    }

                    TextRenderer.DrawText(e.Graphics, valor, e.CellStyle.Font, tagRect, corTexto,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }
        }

        // [CORREÇÃO] Evento para pintar as TAGS da TABELA 2
        private void dgvChamadosAtribuidos_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            // Esta é uma CÓPIA do evento acima, mas apontando para dgvChamadosAtribuidos
            // [IMPORTANTE] Certifique-se que o (Name) da coluna de prioridade da Tabela 2
            // seja "colprioridade" no designer.
            if (e.RowIndex >= 0 && dgvChamadosAtribuidos.Columns[e.ColumnIndex].Name == "colprioridade")
            {
                e.Handled = true;
                e.PaintBackground(e.CellBounds, true);

                if (e.Value != null)
                {
                    string valor = e.Value.ToString();
                    Color corTag = Color.Transparent;
                    Color corTexto = Color.White;

                    switch (valor.ToLower())
                    {
                        case "urgente":
                            corTag = Color.FromArgb(220, 53, 69); // Vermelho
                            break;
                        case "alta":
                            corTag = Color.FromArgb(255, 160, 0); // Laranja
                            break;
                        case "media":
                            corTag = Color.FromArgb(255, 220, 0); // Amarelo
                            corTexto = Color.Black;
                            break;
                        case "baixa":
                            corTag = Color.FromArgb(40, 167, 69); // Verde
                            break;
                        default:
                            TextRenderer.DrawText(e.Graphics, valor, e.CellStyle.Font, e.CellBounds, e.CellStyle.ForeColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                            return;
                    }

                    int tagWidth = 70;
                    int tagHeight = 22;
                    Rectangle tagRect = new Rectangle(
                        e.CellBounds.X + (e.CellBounds.Width - tagWidth) / 2,
                        e.CellBounds.Y + (e.CellBounds.Height - tagHeight) / 2,
                        tagWidth,
                        tagHeight
                    );

                    using (Brush tagBrush = new SolidBrush(corTag))
                    {
                        e.Graphics.FillRectangle(tagBrush, tagRect);
                    }

                    TextRenderer.DrawText(e.Graphics, valor, e.CellStyle.Font, tagRect, corTexto,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }
        }

        // Evento de CLIQUE NO BOTÃO "PEGAR"
        private void dgvNovosChamados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // 1. Verifica se o clique foi em uma linha válida (não no cabeçalho)
            if (e.RowIndex >= 0)
            {
                // 2. Verifica se a coluna clicada é a nossa coluna de botão "colAtribuir"
                //    (Confirme se o (Name) no designer é "colAtribuir")
                if (dgvNovosChamados.Columns[e.ColumnIndex].Name == "colAtribuir")
                {
                    // 3. Pega o ID do chamado daquela linha
                    //    (Confirme se o (Name) da sua coluna de ID é "ID")
                    int idDoChamado = Convert.ToInt32(dgvNovosChamados.Rows[e.RowIndex].Cells["ID"].Value);

                    // 4. Pega o nome do agente LOGADO (aqui está a segurança)
                    string nomeDoAgente = this.usuarioLogado.Nome;

                    // 5. Confirmação (boa prática)
                    DialogResult confirma = MessageBox.Show(
                        $"Você deseja atribuir o chamado #{idDoChamado} para você mesmo ({nomeDoAgente})?",
                        "Confirmar Atribuição",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (confirma == DialogResult.Yes)
                    {
                        try
                        {
                            // 6. Manda o Database fazer o UPDATE
                            Database.AtribuirChamado(idDoChamado, nomeDoAgente);

                            // 7. Atualiza as duas tabelas na tela
                            CarregarChamados(); 
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Erro ao atribuir o chamado: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void SetupPermissoes()
        {
            // Pega a permissão do usuário logado
            string role = this.usuarioLogado.Role.ToLower();

            switch (role)
            {
                case "admin":
                    // Admin vê o ComboBox para escolher qualquer um
                    dgvNovosChamados.Columns["colAtribuirBotao"].Visible = false;
                    dgvNovosChamados.Columns["colAtribuirCombo"].Visible = true;

                    // Admin vê tudo
                    pnlConfiguracoes.Visible = true; // (Ou o botão btnConfiguracoes)
                    dgvChamadosAtribuidos.Visible = true;
                    // (Deixe visível qualquer outro controle de admin)
                    break;

                case "agente":
                    // Agente vê o Botão para pegar para si
                    dgvNovosChamados.Columns["colAtribuirBotao"].Visible = true;
                    dgvNovosChamados.Columns["colAtribuirCombo"].Visible = false;

                    // Agente não vê configurações
                    if (btnConfiguracoes != null) btnConfiguracoes.Visible = false;
                    dgvChamadosAtribuidos.Visible = true; // Ele pode ver os chamados atribuídos
                    break;

                default: // "usuario" ou qualquer outro
                         // Usuário não vê NENHUMA coluna de atribuição
                    dgvNovosChamados.Columns["colAtribuirBotao"].Visible = false;
                    dgvNovosChamados.Columns["colAtribuirCombo"].Visible = false;

                    // Usuário não vê configurações nem chamados de outros
                    if (btnConfiguracoes != null) btnConfiguracoes.Visible = false;
                    dgvChamadosAtribuidos.Visible = false;
                    // (Você também pode esconder o label "Chamados Atribuídos")
                    break;
            }
        }

        private void dgvNovosChamados_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            
                }
            }
        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void chtChamadosPorMes_Click(object sender, EventArgs e)
        {

        }
    }
}
