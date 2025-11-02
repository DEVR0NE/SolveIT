using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text;
using SistemaLogin.Data;

namespace SistemaLogin
{
    public partial class SistemaRegistro : Form
    {
        // --- [INÍCIO DA CORREÇÃO 1] ---
        // Flag para controlar se estamos fechando de propósito (navegando)
        // ou se o usuário clicou no "X"
        private bool isNavigation = false;
        // --- [FIM DA CORREÇÃO 1] ---

        // Define as constantes de placeholder
        private const string PlaceholderNome = "Seu nome";
        private const string PlaceholderEmail = "seunome@empresa.com";
        private const string PlaceholderSenha = "Crie uma senha";
        private const string PlaceholderConfirmarSenha = "Repita a senha";
        private const string PlaceholderNomeEmpresa = "Nome da empresa";
        private const string PlaceholderTamanhoEmpresa = "Selecione as opções";

        public SistemaRegistro()
        {
            InitializeComponent();
            btnCriarConta.BackColor = Color.DodgerBlue;
            btnCriarConta.ForeColor = Color.White;
            btnCriarConta.FlatStyle = FlatStyle.Flat;
            btnCriarConta.FlatAppearance.BorderSize = 0;
            btnCriarConta.Font = new Font(this.Font, FontStyle.Bold);
        }

        #region Placeholder and UI Events
        private void SistemaRegistro_Load(object sender, EventArgs e) { SetupAllPlaceholders(); }
        private void SetupAllPlaceholders()
        {
            txtNome.Text = PlaceholderNome;
            txtNome.ForeColor = Color.Gray;
            txtEmail.Text = PlaceholderEmail;
            txtEmail.ForeColor = Color.Gray;
            txtSenha.Text = PlaceholderSenha;
            txtSenha.ForeColor = Color.Gray;
            txtSenha.UseSystemPasswordChar = false;
            txtConfirmarSenha.Text = PlaceholderConfirmarSenha;
            txtConfirmarSenha.ForeColor = Color.Gray;
            txtConfirmarSenha.UseSystemPasswordChar = false;
            txtNomeEmpresa.Text = PlaceholderNomeEmpresa;
            txtNomeEmpresa.ForeColor = Color.Gray;
            cmbTamanhoEmpresa.Items.Clear();
            cmbTamanhoEmpresa.Items.Add(PlaceholderTamanhoEmpresa);
            cmbTamanhoEmpresa.Items.Add("1-10 funcionários");
            cmbTamanhoEmpresa.Items.Add("11-50 funcionários");
            cmbTamanhoEmpresa.Items.Add("51-200 funcionários");
            cmbTamanhoEmpresa.Items.Add("201+ funcionários");
            cmbTamanhoEmpresa.Text = PlaceholderTamanhoEmpresa;
            cmbTamanhoEmpresa.ForeColor = Color.Gray;
            txtNome.Enter += txtNome_Enter;
            txtNome.Leave += txtNome_Leave;
            txtEmail.Enter += txtEmail_Enter;
            txtEmail.Leave += txtEmail_Leave;
            txtSenha.Enter += txtSenha_Enter;
            txtSenha.Leave += txtSenha_Leave;
            txtConfirmarSenha.Enter += txtConfirmarSenha_Enter;
            txtConfirmarSenha.Leave += txtConfirmarSenha_Leave;
            txtNomeEmpresa.Enter += txtNomeEmpresa_Enter;
            txtNomeEmpresa.Leave += txtNomeEmpresa_Leave;
            cmbTamanhoEmpresa.Enter += cmbTamanhoEmpresa_Enter;
            cmbTamanhoEmpresa.Leave += cmbTamanhoEmpresa_Leave;
        }
        private void txtNome_Enter(object sender, EventArgs e) { if (txtNome.Text == PlaceholderNome) { txtNome.Text = ""; txtNome.ForeColor = Color.Black; } }
        private void txtNome_Leave(object sender, EventArgs e) { if (string.IsNullOrWhiteSpace(txtNome.Text)) { txtNome.Text = PlaceholderNome; txtNome.ForeColor = Color.Gray; } }
        private void txtEmail_Enter(object sender, EventArgs e) { if (txtEmail.Text == PlaceholderEmail) { txtEmail.Text = ""; txtEmail.ForeColor = Color.Black; } }
        private void txtEmail_Leave(object sender, EventArgs e) { if (string.IsNullOrWhiteSpace(txtEmail.Text)) { txtEmail.Text = PlaceholderEmail; txtEmail.ForeColor = Color.Gray; } }
        private void txtNomeEmpresa_Enter(object sender, EventArgs e) { if (txtNomeEmpresa.Text == PlaceholderNomeEmpresa) { txtNomeEmpresa.Text = ""; txtNomeEmpresa.ForeColor = Color.Black; } }
        private void txtNomeEmpresa_Leave(object sender, EventArgs e) { if (string.IsNullOrWhiteSpace(txtNomeEmpresa.Text)) { txtNomeEmpresa.Text = PlaceholderNomeEmpresa; txtNomeEmpresa.ForeColor = Color.Gray; } }
        private void txtSenha_Enter(object sender, EventArgs e) { if (txtSenha.Text == PlaceholderSenha) { txtSenha.Text = ""; txtSenha.ForeColor = Color.Black; txtSenha.UseSystemPasswordChar = true; } }
        private void txtSenha_Leave(object sender, EventArgs e) { if (string.IsNullOrWhiteSpace(txtSenha.Text)) { txtSenha.UseSystemPasswordChar = false; txtSenha.Text = PlaceholderSenha; txtSenha.ForeColor = Color.Gray; } }
        private void txtConfirmarSenha_Enter(object sender, EventArgs e) { if (txtConfirmarSenha.Text == PlaceholderConfirmarSenha) { txtConfirmarSenha.Text = ""; txtConfirmarSenha.ForeColor = Color.Black; txtConfirmarSenha.UseSystemPasswordChar = true; } }
        private void txtConfirmarSenha_Leave(object sender, EventArgs e) { if (string.IsNullOrWhiteSpace(txtConfirmarSenha.Text)) { txtConfirmarSenha.UseSystemPasswordChar = false; txtConfirmarSenha.Text = PlaceholderConfirmarSenha; txtConfirmarSenha.ForeColor = Color.Gray; } }
        private void cmbTamanhoEmpresa_Enter(object sender, EventArgs e) { if (cmbTamanhoEmpresa.Text == PlaceholderTamanhoEmpresa) { cmbTamanhoEmpresa.Text = ""; cmbTamanhoEmpresa.ForeColor = Color.Black; } }
        private void cmbTamanhoEmpresa_Leave(object sender, EventArgs e) { if (string.IsNullOrWhiteSpace(cmbTamanhoEmpresa.Text) || cmbTamanhoEmpresa.Text == PlaceholderTamanhoEmpresa) { cmbTamanhoEmpresa.Text = PlaceholderTamanhoEmpresa; cmbTamanhoEmpresa.ForeColor = Color.Gray; } }
        #endregion

        #region UI Navigation and Features

        // --- [INÍCIO DA CORREÇÃO 2] ---
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.isNavigation = true; // Avisa que estamos fechando de propósito
            this.Close(); // A TelaLogin original vai reaparecer sozinha
        }

        // --- [INÍCIO DA CORREÇÃO 3] ---
        private void SistemaRegistro_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Se estamos fechando de propósito (clicando em "Voltar" ou "Criar"),
            // não pergunte nada, apenas feche.
            if (this.isNavigation)
            {
                return;
            }

            // Se o usuário clicou no "X" da janela, aí sim pergunte:
            DialogResult resultado = MessageBox.Show("Você tem certeza que deseja sair?", "Confirmar saída", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.No)
            {
                e.Cancel = true; // Cancela o fechamento da janela
            }
        }
        // --- [FIM DA CORREÇÃO 2 & 3] ---

        private void picVerSenha_Click(object sender, EventArgs e) { if (txtSenha.UseSystemPasswordChar) { txtSenha.UseSystemPasswordChar = false; txtConfirmarSenha.UseSystemPasswordChar = false; picVerSenha.Image = Properties.Resources.olho; } else { txtSenha.UseSystemPasswordChar = true; txtConfirmarSenha.UseSystemPasswordChar = true; picVerSenha.Image = Properties.Resources.escondido; } }
        #endregion

        private void btnCriarConta_Click(object sender, EventArgs e)
        {
            #region Validações
            if (txtNome.Text == PlaceholderNome || string.IsNullOrWhiteSpace(txtNome.Text) || txtEmail.Text == PlaceholderEmail || string.IsNullOrWhiteSpace(txtEmail.Text) || txtSenha.Text == PlaceholderSenha || string.IsNullOrWhiteSpace(txtSenha.Text) || txtConfirmarSenha.Text == PlaceholderConfirmarSenha || string.IsNullOrWhiteSpace(txtConfirmarSenha.Text) || txtNomeEmpresa.Text == PlaceholderNomeEmpresa || string.IsNullOrWhiteSpace(txtNomeEmpresa.Text) || cmbTamanhoEmpresa.Text == PlaceholderTamanhoEmpresa) { MessageBox.Show("Por favor, preencha todos os campos obrigatórios.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (txtNome.Text.Trim().Length < 3) { MessageBox.Show("O nome deve ter pelo menos 3 caracteres.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            try { var addr = new System.Net.Mail.MailAddress(txtEmail.Text); if (addr.Address != txtEmail.Text.Trim()) throw new Exception(); } catch { MessageBox.Show("O formato do e-mail é inválido.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (txtSenha.Text.Length < 6) { MessageBox.Show("A senha deve ter pelo menos 6 caracteres.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (txtSenha.Text != txtConfirmarSenha.Text) { MessageBox.Show("As senhas não coincidem. Por favor, verifique.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (txtNomeEmpresa.Text.Trim().Length < 2) { MessageBox.Show("O nome da empresa deve ter pelo menos 2 caracteres.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            #endregion

            try
            {
                Database.RegistrarUsuario(txtNome.Text.Trim(), txtEmail.Text.Trim(), txtSenha.Text, txtNomeEmpresa.Text.Trim(), cmbTamanhoEmpresa.Text);
                MessageBox.Show("Conta criada com sucesso! Você será redirecionado para a tela de login.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // --- [INÍCIO DA CORREÇÃO 4] ---
                this.isNavigation = true; // Avisa que estamos fechando de propósito
                this.Close(); // A TelaLogin original vai reaparecer sozinha
                // --- [FIM DA CORREÇÃO 4] ---
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro ao criar a conta. Detalhes do erro: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- MÉTODOS VAZIOS ADICIONADOS PARA CORRIGIR ERROS DO DESIGNER ---
        private void txtSenha_TextChanged(object sender, EventArgs e) { }
        private void txtConfirmarSenha_TextChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
    }
}