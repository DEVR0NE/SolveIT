using SistemaLogin.Data;
using SistemaLogin.Properties;
using System;
using System.Drawing;
using System.Security.Policy;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SistemaLogin
{
    public partial class TelaLogin : Form
    {
        public UsuarioLogado UsuarioLogadoComSucesso { get; private set; }

        // --- MUDANÇA AQUI ---
        private const string PlaceholderLogin = "E-mail ou Login";
        private const string PlaceholderSenha = "Senha";

        public TelaLogin()
        {
            InitializeComponent();

            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            // --- MUDANÇA AQUI ---
            textBox1.Text = PlaceholderLogin;
            textBox1.ForeColor = Color.Gray;
            textBox1.Enter += textBox1_Enter;
            textBox1.Leave += textBox1_Leave;

            // --- MUDANÇA AQUI ---
            textBox2.Text = PlaceholderSenha;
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
        // --- MUDANÇA AQUI ---
        private void textBox1_Enter(object sender, EventArgs e) { if (textBox1.Text == PlaceholderLogin) { textBox1.Text = ""; textBox1.ForeColor = Color.Black; } }
        private void textBox1_Leave(object sender, EventArgs e) { if (string.IsNullOrWhiteSpace(textBox1.Text)) { textBox1.Text = PlaceholderLogin; textBox1.ForeColor = Color.Gray; } }
        private void textBox2_Enter(object sender, EventArgs e) { if (textBox2.Text == PlaceholderSenha) { textBox2.Text = ""; textBox2.ForeColor = Color.Black; textBox2.UseSystemPasswordChar = true; } }
        private void textBox2_Leave(object sender, EventArgs e) { if (string.IsNullOrWhiteSpace(textBox2.Text)) { textBox2.Text = PlaceholderSenha; textBox2.ForeColor = Color.Gray; textBox2.UseSystemPasswordChar = false; } }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            SistemaRegistro formRegistro = new SistemaRegistro();
            formRegistro.ShowDialog();
            this.Show();
        }

        private void versenha_Click(object sender, EventArgs e) { if (textBox2.UseSystemPasswordChar) { textBox2.UseSystemPasswordChar = false; versenha.Image = Properties.Resources.olho; } else { textBox2.UseSystemPasswordChar = true; versenha.Image = Properties.Resources.escondido; } }
        #endregion

        private void bttEntrar_Click(object sender, EventArgs e)
        {
            // --- MUDANÇA AQUI ---
            string loginOuEmail = textBox1.Text.Trim();
            string senha = textBox2.Text;

            // --- MUDANÇA AQUI ---
            if (string.IsNullOrWhiteSpace(loginOuEmail) || loginOuEmail == PlaceholderLogin || string.IsNullOrWhiteSpace(senha) || senha == PlaceholderSenha)
            {
                MessageBox.Show("Por favor, preencha todos os campos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // --- MUDANÇA AQUI ---
                // Agora passamos o "loginOuEmail" para o método atualizado
                UsuarioLogado usuario = Database.ValidarLogin(loginOuEmail, senha);

                if (usuario != null)
                {
                    // --- LÓGICA DE "LEMBRAR DE MIM" (AJUSTADA) ---
                    if (checkBox1.Checked)
                    {
                        string novoToken = Guid.NewGuid().ToString();
                        DateTime dataExpiracao = DateTime.Now.AddDays(30);

                        // --- MUDANÇA IMPORTANTE ---
                        // Usamos o "usuario.Email" (que veio do banco)
                        // e não o "loginOuEmail" (que podia ser o username)
                        Database.SalvarToken(usuario.Email, novoToken, dataExpiracao);

                        Settings.Default.RememberMe = true;

                        // --- MUDANÇA IMPORTANTE ---
                        Settings.Default.RememberedEmail = usuario.Email; // Sempre salve o Email
                        Settings.Default.RememberedToken = novoToken;
                        Settings.Default.Save();
                    }
                    else
                    {
                        Settings.Default.RememberMe = false;
                        Settings.Default.RememberedEmail = "";
                        Settings.Default.RememberedToken = "";
                        Settings.Default.Save();
                        // Opcional: Limpar o token do banco se o usuário DESMARCAR
                        // Database.LimparToken(usuario.Email); 
                    }

                    this.UsuarioLogadoComSucesso = usuario;
                    this.Close();
                }
                else
                {
                    // --- MUDANÇA AQUI ---
                    MessageBox.Show("E-mail, Login ou Senha inválidos.", "Erro de Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro ao tentar validar o login: " + ex.Message, "Erro de Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Métodos de Fechamento, Vazios e Atalhos

        private void TelaLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.UsuarioLogadoComSucesso != null)
            {
                e.Cancel = false;
            }
            else if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult resultado = MessageBox.Show("Você tem certeza que deseja sair?", "Confirmar saída", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.No)
                {
                    e.Cancel = true;
                }
                // Se clicar "Sim", a aplicação será encerrada pelo Program.cs
            }
        }

        // --- Métodos Vazios para Compatibilidade com o Designer ---
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void checkBox1_CheckedChanged(object sender, EventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void pictureBox4_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }

        // --- Métodos de Atalho e Foco (Mantidos) ---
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