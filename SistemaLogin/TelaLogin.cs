using SistemaLogin.Data;
using SistemaLogin.Properties; // IMPORTANTE: Para acessar as Configurações (Settings)
using System;
using System.Drawing;
using System.Security.Policy;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SistemaLogin
{
    public partial class TelaLogin : Form
    {
        // --- PROPRIEDADE NOVA ("RESPOSTA" PARA O PROGRAM.CS) ---
        // Vamos guardar o "crachá" do usuário aqui quando o login for sucesso
        public UsuarioLogado UsuarioLogadoComSucesso { get; private set; }

        public TelaLogin()
        {
            InitializeComponent();

            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            textBox1.Text = "E-mail";
            textBox1.ForeColor = Color.Gray;
            textBox1.Enter += textBox1_Enter;
            textBox1.Leave += textBox1_Leave;

            textBox2.Text = "Senha";
            textBox2.ForeColor = Color.Gray;
            textBox2.UseSystemPasswordChar = false;
            textBox2.Enter += textBox2_Enter;
            textBox2.Leave += textBox2_Leave;

            bttEntrar.BackColor = Color.DodgerBlue;
            bttEntrar.ForeColor = Color.White;
            bttEntrar.FlatStyle = FlatStyle.Flat;
            bttEntrar.FlatAppearance.BorderSize = 0;

            this.FormClosing += TelaLogin_FormClosing;
        }

        #region Placeholder and UI Events
        private void textBox1_Enter(object sender, EventArgs e) { if (textBox1.Text == "E-mail") { textBox1.Text = ""; textBox1.ForeColor = Color.Black; } }
        private void textBox1_Leave(object sender, EventArgs e) { if (string.IsNullOrWhiteSpace(textBox1.Text)) { textBox1.Text = "E-mail"; textBox1.ForeColor = Color.Gray; } }
        private void textBox2_Enter(object sender, EventArgs e) { if (textBox2.Text == "Senha") { textBox2.Text = ""; textBox2.ForeColor = Color.Black; textBox2.UseSystemPasswordChar = true; } }
        private void textBox2_Leave(object sender, EventArgs e) { if (string.IsNullOrWhiteSpace(textBox2.Text)) { textBox2.Text = "Senha"; textBox2.ForeColor = Color.Gray; textBox2.UseSystemPasswordChar = false; } }

        // --- [INÍCIO DA CORREÇÃO] ---
        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // 1. Esconde a tela de login
            this.Hide();

            // 2. Cria e MOSTRA a tela de registro como um "diálogo".
            //    O código aqui vai PAUSAR até a tela de registro ser fechada.
            SistemaRegistro formRegistro = new SistemaRegistro();
            formRegistro.ShowDialog();

            // 3. Quando o formRegistro fechar, o código continua daqui.
            //    Aí, mostramos a tela de login de volta.
            this.Show();
        }
        // --- [FIM DA CORREÇÃO] ---

        private void versenha_Click(object sender, EventArgs e) { if (textBox2.UseSystemPasswordChar) { textBox2.UseSystemPasswordChar = false; versenha.Image = Properties.Resources.olho; } else { textBox2.UseSystemPasswordChar = true; versenha.Image = Properties.Resources.escondido; } }
        #endregion

        // --- MÉTODO 'ENTRAR' ATUALIZADO ---
        private void bttEntrar_Click(object sender, EventArgs e)
        {
            string email = textBox1.Text.Trim();
            string senha = textBox2.Text;

            if (string.IsNullOrWhiteSpace(email) || email == "E-mail" || string.IsNullOrWhiteSpace(senha) || senha == "Senha")
            {
                MessageBox.Show("Por favor, preencha todos os campos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                UsuarioLogado usuario = Database.ValidarLogin(email, senha);

                if (usuario != null)
                {
                    // --- LÓGICA DE "LEMBRAR DE MIM" ---
                    if (checkBox1.Checked)
                    {
                        string novoToken = Guid.NewGuid().ToString();
                        DateTime dataExpiracao = DateTime.Now.AddDays(30);
                        Database.SalvarToken(email, novoToken, dataExpiracao);
                        Settings.Default.RememberMe = true;
                        Settings.Default.RememberedEmail = email;
                        Settings.Default.RememberedToken = novoToken;
                        Settings.Default.Save();
                    }
                    else
                    {
                        Settings.Default.RememberMe = false;
                        Settings.Default.RememberedEmail = "";
                        Settings.Default.RememberedToken = "";
                        Settings.Default.Save();
                    }

                    // --- MUDANÇA IMPORTANTE ---
                    // 1. Guarda o "crachá" na propriedade de "resposta"
                    this.UsuarioLogadoComSucesso = usuario;
                    // 2. FECHA a tela de login
                    this.Close();
                }
                else
                {
                    MessageBox.Show("E-mail ou senha inválidos.", "Erro de Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro ao tentar validar o login: " + ex.Message, "Erro de Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- MÉTODO 'FORMCLOSING' ATUALIZADO ---
        private void TelaLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Verifica se a tela está fechando PORQUE o login deu certo
            if (this.UsuarioLogadoComSucesso != null)
            {
                // Se o login deu certo, a tela só fecha. Não fazemos nada.
                e.Cancel = false;
            }
            // Se o login NÃO deu certo (ex: o usuário clicou no "X")...
            else if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult resultado = MessageBox.Show("Você tem certeza que deseja sair?", "Confirmar saída", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.No)
                {
                    e.Cancel = true; // Cancela o fechamento
                }
                // Se clicar "Sim", a tela fecha e a aplicação termina (pois o Program.cs vai ver que não houve login).
            }
        }

        #region Métodos Vazios para Compatibilidade com o Designer
        // (Mantidos para evitar os erros CS1061)
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void checkBox1_CheckedChanged(object sender, EventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void pictureBox4_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
        #endregion

        #region Métodos de Atalho e Foco (Mantidos)
        private void panel2_Click(object sender, EventArgs e)
        {
            textBox1.Focus();
        }
        private void panel1_Click(object sender, EventArgs e)
        {
            textBox2.Focus();
        }
        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bttEntrar.PerformClick();
                e.SuppressKeyPress = true;
            }
        }
        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bttEntrar.PerformClick();
                e.SuppressKeyPress = true;
            }
        }
        #endregion
    }
}