using SistemaLogin.Data;
using System;
using System.Drawing;
using System.Security.Policy;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SistemaLogin
{
    public partial class TelaLogin : Form
    {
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
            textBox2.UseSystemPasswordChar = false; // Começa visível para o placeholder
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
        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) { this.Hide(); new SistemaRegistro().Show(); }
        private void TelaLogin_FormClosing(object sender, FormClosingEventArgs e) { DialogResult resultado = MessageBox.Show("Você tem certeza que deseja sair?", "Confirmar saída", MessageBoxButtons.YesNo, MessageBoxIcon.Question); if (resultado == DialogResult.No) { e.Cancel = true; } }
        private void versenha_Click(object sender, EventArgs e) { if (textBox2.UseSystemPasswordChar) { textBox2.UseSystemPasswordChar = false; versenha.Image = Properties.Resources.olho; } else { textBox2.UseSystemPasswordChar = true; versenha.Image = Properties.Resources.escondido; } }
        #endregion

        // --- MÉTODO 'ENTRAR' ATUALIZADO PARA USAR O 'CRACHÁ' DO USUÁRIO ---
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
                // Valida o login e recebe o "crachá" (objeto UsuarioLogado) de volta
                UsuarioLogado usuario = Database.ValidarLogin(email, senha);

                // Se o crachá não for nulo, o login foi um sucesso
                if (usuario != null)
                {
                    // Entregamos o "crachá" inteiro para a TelaPrincipal
                    TelaPrincipal tela = new TelaPrincipal(usuario);
                    tela.Show();
                }
                else
                {
                    MessageBox.Show("E-mail ou senha inválidos. Verifique os dados e tente novamente.", "Erro de Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro ao tentar validar o login: " + ex.Message, "Erro de Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Métodos Vazios para Compatibilidade com o Designer
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void checkBox1_CheckedChanged(object sender, EventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void pictureBox4_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
        
        #endregion

        private void panel2_Click(object sender, EventArgs e)
        {
            // Manda o foco (o cursor de digitação) para o textBox1
            textBox1.Focus();
        }

        private void panel1_Click(object sender, EventArgs e)
        {
            textBox2.Focus();
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            // Verifica se a tecla pressionada foi a tecla Enter
            if (e.KeyCode == Keys.Enter)
            {
                // Executa o clique do botão de entrar
                bttEntrar.PerformClick();

                // Esta linha impede o som de "bip" do Windows ao apertar Enter
                e.SuppressKeyPress = true;
            }
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            // Verifica se a tecla pressionada foi a tecla Enter
            if (e.KeyCode == Keys.Enter)
            {
                // Executa o clique do botão de entrar
                bttEntrar.PerformClick();

                // Esta linha impede o som de "bip" do Windows ao apertar Enter
                e.SuppressKeyPress = true;
            }
        }
    }
}