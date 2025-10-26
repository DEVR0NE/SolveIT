using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaLogin.Data;
using SistemaLogin.Properties; // Para acessar as Configurações (Settings)

namespace SistemaLogin
{
    public partial class TelaPrincipal : Form
    {
        // Variável para guardar os dados do usuário logado
        private UsuarioLogado usuarioLogado;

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

            // 2. Configurações Iniciais da Tela
            dgvNovosChamados.AutoGenerateColumns = false;

            // 3. Personalização com base no usuário logado
            lblBoasVindas.Text = "Olá, " + this.usuarioLogado.Nome.Split(' ')[0]; // Pega só o primeiro nome
            if (this.usuarioLogado.Role == "Usuario")
            {
                if (btnConfiguracoes != null) { btnConfiguracoes.Visible = false; }
            }

            // 4. Define view inicial e carrega dados
            MostrarPainel(pnlDashboard);
            CarregarChamados();

            // 5. Configura os placeholders de todas as views
            SetupAbrirChamadoPlaceholders();
            SetupPerfilPlaceholders();
        }

        private void CarregarChamados()
        {
            try
            {
                dgvNovosChamados.DataSource = Database.BuscarChamados();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar os chamados do banco de dados: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        // (Lembre-se de conectar cada botão/label a estes métodos no Design)

        // Botão Home (label3)
        private void label3_Click(object sender, EventArgs e)
        {
            MostrarPainel(pnlDashboard);
            CarregarChamados(); // Atualiza a lista ao voltar para a Home
        }

        // Botão Todos os Chamados (label4)
        private void label4_Click(object sender, EventArgs e)
        {
            MostrarPainel(pnlTodosChamados);
            // CarregarTodosChamados(); // (Crie e chame um método para carregar dados neste painel)
        }
        private void label5_Click(object sender, EventArgs e)
        {
            MostrarPainel(pnlRelatorios); // O pnlRelatorios é o único que fica visível
            RelatoriosForm relatoriosForm = new RelatoriosForm();
            relatoriosForm.Show();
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
            // (Você precisa conectar os eventos Enter/Leave no Design para cada um)
            // Exemplo:
            // txtTituloChamado.Text = PlaceholderTitulo;
            // txtTituloChamado.ForeColor = Color.Gray;
            // txtTituloChamado.Enter += TxtTituloChamado_Enter;
            // txtTituloChamado.Leave += TxtTituloChamado_Leave;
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
                CarregarChamados();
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
            // Pega os dados dos campos "Nome Completo" e "Telefone"
            string novoNome = txtPerfilNomeCompleto.Text;
            string novoTelefone = txtPerfilTelefone.Text;

            // Remove placeholders antes de salvar
            if (novoNome == PlaceholderPerfilNomeCompleto) novoNome = this.usuarioLogado.Nome;
            if (novoTelefone == PlaceholderPerfilTelefone) novoTelefone = "";

            try
            {
                Database.AtualizarPerfilUsuario(this.usuarioLogado.Email, novoNome, novoTelefone);

                // Atualiza os dados em memória
                this.usuarioLogado.Nome = novoNome;
                this.usuarioLogado.Telefone = novoTelefone;
                lblBoasVindas.Text = "Olá, " + this.usuarioLogado.Nome.Split(' ')[0]; // Atualiza o "Olá, Rone"

                MessageBox.Show("Perfil atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                PreencherCamposPerfil(); // Atualiza os campos do perfil
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar o perfil: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- Botão Cancelar ---
        private void btnPerfilCancelar_Click(object sender, EventArgs e)
        {
            MostrarPainel(pnlDashboard);
        }
        #endregion

        #region Eventos Vazios (mantidos para compatibilidade)
        // Todos os outros métodos de evento que o seu Designer precisa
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

        }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void pictureBox3_Click(object sender, EventArgs e) { }
        private void dgvNovosChamados_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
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
                    // Se o usuário disse "Sim", APENAS fecha a aplicação.
                    // NÃO limpamos o token.
                    Application.Exit();
                }
                else
                {
                    // Se o usuário disse "Não", cancela o fechamento
                    e.Cancel = true;
                }
            }
            // (Se a tela for fechada por outro motivo, como o 'this.Close()' do Logout,
            // o Application.Exit() não é chamado, o que é o comportamento correto)
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}