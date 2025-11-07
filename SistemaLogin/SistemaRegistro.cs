using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text;
using SistemaLogin.Data;
using System.Collections.Generic;
using System.Linq;
using System.Globalization; // --- NOVO --- (Para remover acentos)

namespace SistemaLogin
{
    public partial class SistemaRegistro : Form
    {
        private bool isNavigation = false;
        private Random random = new Random(); // Gerador de números aleatórios

        // --- Constantes de Placeholder ---
        private const string PlaceholderNome = "Seu nome completo";
        private const string PlaceholderEmail = "seumail@empresa.com";
        private const string PlaceholderSenha = "Crie uma senha";
        private const string PlaceholderConfirmarSenha = "Repita a senha";
        private const string PlaceholderNomeEmpresa = "Nome da empresa";
        private const string PlaceholderLogin = "Escolha um login ou digite o seu"; // <-- De volta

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
            // Campos de Texto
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

            mtxCPF.ForeColor = Color.Gray;

            // --- DE VOLTA: ComboBox (cmbLoginSugerido) ---
            cmbLoginSugerido.Items.Clear();
            cmbLoginSugerido.Text = PlaceholderLogin;
            cmbLoginSugerido.ForeColor = Color.Gray;

            // Eventos
            txtNome.Enter += txtNome_Enter;
            txtNome.Leave += txtNome_Leave; // <-- Gatilho principal
            txtEmail.Enter += txtEmail_Enter;
            txtEmail.Leave += txtEmail_Leave;
            txtSenha.Enter += txtSenha_Enter;
            txtSenha.Leave += txtSenha_Leave;
            txtConfirmarSenha.Enter += txtConfirmarSenha_Enter;
            txtConfirmarSenha.Leave += txtConfirmarSenha_Leave;
            txtNomeEmpresa.Enter += txtNomeEmpresa_Enter;
            txtNomeEmpresa.Leave += txtNomeEmpresa_Leave;

            mtxCPF.Enter += mtxCPF_Enter;
            mtxCPF.Leave += mtxCPF_Leave;
            mtxCPF.Click += mtxCPF_Click;

            // --- DE VOLTA: Evento do ComboBox de Login ---
            cmbLoginSugerido.Enter += cmbLoginSugerido_Enter;
            cmbLoginSugerido.Leave += cmbLoginSugerido_Leave;
        }

        #region Handlers de Placeholder
        // ... (Handlers de Senha, ConfirmarSenha, NomeEmpresa estão iguais) ...

        private void txtNome_Enter(object sender, EventArgs e)
        {
            if (txtNome.Text == PlaceholderNome) { txtNome.Text = ""; txtNome.ForeColor = Color.Black; }
        }

        // --- HANDLER 'txtNome_Leave' MODIFICADO ---
        private void txtNome_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                txtNome.Text = PlaceholderNome; txtNome.ForeColor = Color.Gray;
            }
            else
            {
                // --- GATILHO DAS SUGESTÕES ---
                GerarSugestoesLogin();
            }
        }

        private void txtNomeEmpresa_Enter(object sender, EventArgs e) { if (txtNomeEmpresa.Text == PlaceholderNomeEmpresa) { txtNomeEmpresa.Text = ""; txtNomeEmpresa.ForeColor = Color.Black; } }
        private void txtNomeEmpresa_Leave(object sender, EventArgs e) { if (string.IsNullOrWhiteSpace(txtNomeEmpresa.Text)) { txtNomeEmpresa.Text = PlaceholderNomeEmpresa; txtNomeEmpresa.ForeColor = Color.Gray; } }
        private void txtSenha_Enter(object sender, EventArgs e) { if (txtSenha.Text == PlaceholderSenha) { txtSenha.Text = ""; txtSenha.ForeColor = Color.Black; txtSenha.UseSystemPasswordChar = true; } }
        private void txtSenha_Leave(object sender, EventArgs e) { if (string.IsNullOrWhiteSpace(txtSenha.Text)) { txtSenha.UseSystemPasswordChar = false; txtSenha.Text = PlaceholderSenha; txtSenha.ForeColor = Color.Gray; } }
        private void txtConfirmarSenha_Enter(object sender, EventArgs e) { if (txtConfirmarSenha.Text == PlaceholderConfirmarSenha) { txtConfirmarSenha.Text = ""; txtConfirmarSenha.ForeColor = Color.Black; txtConfirmarSenha.UseSystemPasswordChar = true; } }
        private void txtConfirmarSenha_Leave(object sender, EventArgs e) { if (string.IsNullOrWhiteSpace(txtConfirmarSenha.Text)) { txtConfirmarSenha.UseSystemPasswordChar = false; txtConfirmarSenha.Text = PlaceholderConfirmarSenha; txtConfirmarSenha.ForeColor = Color.Gray; } }

        // --- Handlers de CPF e Email (sem mudanças na lógica de sugestão) ---
        private void txtEmail_Enter(object sender, EventArgs e) { if (txtEmail.Text == PlaceholderEmail) { txtEmail.Text = ""; txtEmail.ForeColor = Color.Black; } }
        private void txtEmail_Leave(object sender, EventArgs e) { if (string.IsNullOrWhiteSpace(txtEmail.Text)) { txtEmail.Text = PlaceholderEmail; txtEmail.ForeColor = Color.Gray; } }

        private void mtxCPF_Enter(object sender, EventArgs e)
        {
            mtxCPF.ForeColor = Color.Black;
            this.BeginInvoke((MethodInvoker)delegate { mtxCPF.Select(0, 0); });
        }
        private void mtxCPF_Click(object sender, EventArgs e)
        {
            if (mtxCPF.Text == "   .   .   -") { mtxCPF.Select(0, 0); }
        }
        private void mtxCPF_Leave(object sender, EventArgs e)
        {
            if (!mtxCPF.MaskCompleted && mtxCPF.Text == "   .   .   -") { mtxCPF.ForeColor = Color.Gray; }
        }

        // --- DE VOLTA: Handlers do cmbLoginSugerido ---
        private void cmbLoginSugerido_Enter(object sender, EventArgs e)
        {
            if (cmbLoginSugerido.Text == PlaceholderLogin)
            {
                cmbLoginSugerido.Text = "";
                cmbLoginSugerido.ForeColor = Color.Black;
            }
        }

        private void cmbLoginSugerido_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbLoginSugerido.Text))
            {
                cmbLoginSugerido.Text = PlaceholderLogin;
                cmbLoginSugerido.ForeColor = Color.Gray;
            }
        }
        #endregion

        #endregion

        #region UI Navigation and Features
        // ... (linkLabel1_LinkClicked, SistemaRegistro_FormClosing, picVerSenha_Click estão iguais) ...
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.isNavigation = true;
            this.Close();
        }

        private void SistemaRegistro_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.isNavigation) { return; }
            DialogResult resultado = MessageBox.Show("Você tem certeza que deseja sair?", "Confirmar saída", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void picVerSenha_Click(object sender, EventArgs e)
        {
            if (txtSenha.UseSystemPasswordChar)
            {
                txtSenha.UseSystemPasswordChar = false;
                txtConfirmarSenha.UseSystemPasswordChar = false;
                // picVerSenha.Image = Properties.Resources.olho; 
            }
            else
            {
                txtSenha.UseSystemPasswordChar = true;
                txtConfirmarSenha.UseSystemPasswordChar = true;
                // picVerSenha.Image = Properties.Resources.escondido; 
            }
        }
        #endregion

        #region Lógica de Sugestão de Login (Baseado no Nome)

        // --- NOVO MÉTODO (Helper para limpar acentos e caracteres especiais) ---
        private string LimparString(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return "";

            // Normaliza para remover acentos
            var normalizedString = texto.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();
            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }
            // Substitui caracteres especiais (exceto _ e .) e converte para minúsculo
            string limpo = stringBuilder.ToString().Normalize(NormalizationForm.FormC);
            limpo = Regex.Replace(limpo.ToLower(), @"[^a-z0-9_.-]+", "");
            return limpo;
        }


        // --- NOVO MÉTODO (Gerar Sugestões de Login) ---
        private void GerarSugestoesLogin()
        {
            cmbLoginSugerido.Items.Clear();
            var sugestoes = new HashSet<string>(); // Evita duplicatas

            string nomeCompleto = txtNome.Text;
            if (string.IsNullOrWhiteSpace(nomeCompleto) || nomeCompleto == PlaceholderNome)
                return;

            string[] partes = nomeCompleto.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string pNome = LimparString(partes[0]);
            string uNome = "";

            if (partes.Length > 1)
            {
                uNome = LimparString(partes[partes.Length - 1]);
            }

            // Se não tiver nome ou sobrenome limpos, não faz nada
            if (string.IsNullOrWhiteSpace(pNome)) return;

            // Gerar 3 números aleatórios
            string numAleatorio = random.Next(100, 1000).ToString(); // ex: "123"

            // --- GERAÇÃO DAS SUGESTÕES ---

            if (partes.Length > 1) // Tem nome e sobrenome
            {
                // Formato 1: nome.sobrenome
                sugestoes.Add($"{pNome}.{uNome}");
                // Formato 2: nome_sobrenome
                sugestoes.Add($"{pNome}_{uNome}");

                // Formato 3: n.sobrenome
                sugestoes.Add($"{pNome.Substring(0, 1)}.{uNome}");
                // Formato 4: n_sobrenome
                sugestoes.Add($"{pNome.Substring(0, 1)}_{uNome}");

                // Formato 5: nome.sobrenome123
                sugestoes.Add($"{pNome}.{uNome}{numAleatorio}");
                // Formato 6: nome_sobrenome123
                sugestoes.Add($"{pNome}_{uNome}{numAleatorio}");
            }
            else // Só tem um nome
            {
                sugestoes.Add($"{pNome}");
                sugestoes.Add($"{pNome}{numAleatorio}");
            }


            // --- Validação e Adição no ComboBox ---
            foreach (string s in sugestoes)
            {
                if (string.IsNullOrWhiteSpace(s) || s.Length < 3) continue;

                // Verifica no banco se a SUGESTÃO já existe
                if (!Database.LoginJaExiste(s))
                {
                    cmbLoginSugerido.Items.Add(s);
                }
            }

            // --- Define o resultado ---
            if (cmbLoginSugerido.Items.Count > 0)
            {
                cmbLoginSugerido.SelectedIndex = 0; // Mostra a primeira sugestão válida
                cmbLoginSugerido.ForeColor = Color.Black;
            }
            else
            {
                // Se NENHUMA sugestão for válida (todas já existem)
                // Cria uma aleatória final e verifica
                string loginFallback = $"{pNome}{uNome}{random.Next(1000, 9999)}";

                if (!Database.LoginJaExiste(loginFallback))
                {
                    cmbLoginSugerido.Items.Add(loginFallback);
                    cmbLoginSugerido.SelectedIndex = 0;
                    cmbLoginSugerido.ForeColor = Color.Black;
                }
                else
                {
                    cmbLoginSugerido.Text = "Sugestões indisponíveis";
                    cmbLoginSugerido.ForeColor = Color.Red;
                }
            }
        }

        #endregion


        // --- MÉTODO 'btnCriarConta_Click' MODIFICADO ---
        private void btnCriarConta_Click(object sender, EventArgs e)
        {
            #region Validações 
            if (txtNome.Text == PlaceholderNome || string.IsNullOrWhiteSpace(txtNome.Text) ||
                txtEmail.Text == PlaceholderEmail || string.IsNullOrWhiteSpace(txtEmail.Text) ||
                txtSenha.Text == PlaceholderSenha || string.IsNullOrWhiteSpace(txtSenha.Text) ||
                txtConfirmarSenha.Text == PlaceholderConfirmarSenha || string.IsNullOrWhiteSpace(txtConfirmarSenha.Text) ||
                txtNomeEmpresa.Text == PlaceholderNomeEmpresa || string.IsNullOrWhiteSpace(txtNomeEmpresa.Text) ||
                !mtxCPF.MaskCompleted ||
                cmbLoginSugerido.Text == PlaceholderLogin || string.IsNullOrWhiteSpace(cmbLoginSugerido.Text)) // <-- Valida o ComboBox
            {
                MessageBox.Show("Por favor, preencha todos os campos obrigatórios.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ... (Validações de Nome, formato de Email, Senha, Nome Empresa iguais) ...
            if (txtNome.Text.Trim().Length < 3) { MessageBox.Show("O nome deve ter pelo menos 3 caracteres.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            try { var addr = new System.Net.Mail.MailAddress(txtEmail.Text); if (addr.Address != txtEmail.Text.Trim()) throw new Exception(); }
            catch { MessageBox.Show("O formato do e-mail é inválido.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            if (txtSenha.Text.Length < 6) { MessageBox.Show("A senha deve ter pelo menos 6 caracteres.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (txtSenha.Text != txtConfirmarSenha.Text) { MessageBox.Show("As senhas não coincidem. Por favor, verifique.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (txtNomeEmpresa.Text.Trim().Length < 2) { MessageBox.Show("O nome da empresa deve ter pelo menos 2 caracteres.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            // --- VALIDAÇÃO FINAL (Verifica o email E o login ANTES de salvar) ---
            string emailFinal = txtEmail.Text.Trim();
            string loginFinal = LimparString(cmbLoginSugerido.Text.Trim()); // Limpa o login final

            if (Database.EmailJaExiste(emailFinal))
            {
                MessageBox.Show("Este e-mail já está cadastrado.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (loginFinal.Length < 3)
            {
                MessageBox.Show("O login deve ter pelo menos 3 caracteres.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Database.LoginJaExiste(loginFinal))
            {
                MessageBox.Show("Este login já está em uso. Por favor, escolha outro da lista ou digite um novo.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                GerarSugestoesLogin(); // Gera novas sugestões (com novos números aleatórios)
                return;
            }

            #endregion

            try
            {
                Database.RegistrarUsuario(
                    txtNome.Text.Trim(),
                    emailFinal, // Email
                    txtSenha.Text,
                    txtNomeEmpresa.Text.Trim(),
                    mtxCPF.Text,
                    loginFinal // Login
                );

                MessageBox.Show("Conta criada com sucesso! Você será redirecionado para a tela de login.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.isNavigation = true;
                this.Close();
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("UNIQUE constraint"))
                {
                    if (ex.Message.Contains("UQ_Usuarios_Login")) { MessageBox.Show("Ocorreu um erro: Este Login já está em uso. Por favor, escolha outro.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    else if (ex.Message.Contains("UNIQUE") && ex.Message.Contains("Email")) { MessageBox.Show("Ocorreu um erro: Este E-mail já está cadastrado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    else { MessageBox.Show("Ocorreu um erro de duplicidade: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
                else
                {
                    MessageBox.Show("Ocorreu um erro ao criar a conta. Detalhes do erro: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #region Métodos Vazios do Designer (Pode ignorar)
        private void txtSenha_TextChanged(object sender, EventArgs e) { }
        private void txtConfirmarSenha_TextChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }

        // Se você removeu o cmbTamanhoEmpresa do design, pode apagar estes
        private void cmbTamanhoEmpresa_Enter(object sender, EventArgs e) { }
        private void cmbTamanhoEmpresa_Leave(object sender, EventArgs e) { }
        #endregion
    }
}