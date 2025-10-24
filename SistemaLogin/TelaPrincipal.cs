using SistemaLogin.Data; // Adicionado para reconhecer a classe 'UsuarioLogado'
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SistemaLogin
{
    public partial class TelaPrincipal : Form
    {
        
        public TelaPrincipal(UsuarioLogado usuario)
        {
            InitializeComponent();

            pnlDashboard.Visible = true;
            pnlAbrirChamado.Visible = false;
            pnlRelatorios.Visible = false;
            pnlTodosChamados.Visible = false;
            pnlConfiguracoes.Visible = false;

            this.usuarioLogado = usuario; // <-- ADICIONE ESTA LINHA

            // O resto do seu código do construtor continua aqui...
            lblBoasVindas.Text = "Olá, " + this.usuarioLogado.Nome;

            // ADICIONE ESTA LINHA PARA DESATIVAR A CRIAÇÃO AUTOMÁTICA DE COLUNAS:
            dgvNovosChamados.AutoGenerateColumns = false;

            // O resto do seu código continua aqui...
            lblBoasVindas.Text = "Olá, " + usuario.Nome;
            CarregarChamados();

            // Lembre-se: Você precisa ter uma Label no seu Design com o nome (Name) de 'lblBoasVindas'
            if (lblBoasVindas != null)
            {
                // 1. Mostra o nome do usuário na Label
                lblBoasVindas.Text = "Olá, " + usuario.Nome;
            }

            // 2. Aplica as permissões com base no cargo (Role)
            if (usuario.Role == "Usuario")
            {
                // Exemplo: Esconde o botão de Configurações se for um usuário comum
                // (Troque 'roundedButton1' pelo nome real do seu botão de configurações, se for diferente)
                if (btnConfiguracoes != null)
                {
                    btnConfiguracoes.Visible = false;
                }
                // Você pode esconder outros botões aqui também
            }
            // Se for "Agente" ou "Adm", não escondemos nada neste exemplo.


        }
        // Variável para guardar os dados do usuário logado
        private UsuarioLogado usuarioLogado;



        private void TelaPrincipal_Load(object sender, EventArgs e)
        {
            
        }

        private void roundedButton1_Click(object sender, EventArgs e)
        {

        }

        private void CarregarChamados()
        {
            try
            {
                // 1. CHAMA o nosso novo método do banco de dados. Agora ele terá 1 referência!
                DataTable chamados = Database.BuscarChamados();

                // 2. Define o DataTable como a fonte de dados do nosso DataGridView
                dgvNovosChamados.DataSource = chamados;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar os chamados do banco de dados: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pnlAbrirChamado_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAbrirChamado_Click(object sender, EventArgs e)
        {
            pnlDashboard.Visible = false;
            pnlAbrirChamado.Visible = true;
            pnlRelatorios.Visible = false;
            pnlTodosChamados.Visible = false;
            pnlConfiguracoes.Visible = false;
            pnlPerfil.Visible = false;
        }

        private void label3_Click(object sender, EventArgs e)
        {
            pnlDashboard.Visible = true;
            pnlAbrirChamado.Visible = false;
            pnlRelatorios.Visible = false;
            pnlTodosChamados.Visible = false;
            pnlConfiguracoes.Visible = false;
            pnlPerfil.Visible = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            //titulo selecione visivel
        }

        

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            //titulo nome visivel
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //titulo selecione visivel
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            //titulo seunome@gmail.com visivel
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            //texto escreva aqui a descricao do seu problema visivel
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            //titulo selecione o arquivo visivel
        }

        

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlRelatorios_Paint(object sender, PaintEventArgs e)
        {
            pnlDashboard.Visible = false;
            pnlAbrirChamado.Visible = false;
            pnlRelatorios.Visible = true;
            pnlTodosChamados.Visible = false;
            pnlConfiguracoes.Visible = false;
            pnlPerfil.Visible = false;
        }

        private void label5_Click(object sender, EventArgs e)
        {
            pnlDashboard.Visible = false;
            pnlAbrirChamado.Visible = false;
            pnlRelatorios.Visible = true;
            pnlTodosChamados.Visible = false;
            pnlConfiguracoes.Visible = false;
            pnlPerfil.Visible = false;
        }

        private void label4_Click(object sender, EventArgs e)
        {
            pnlDashboard.Visible = false;
            pnlAbrirChamado.Visible = false;
            pnlRelatorios.Visible = false;
            pnlTodosChamados.Visible = true;
            pnlConfiguracoes.Visible = false;
            pnlPerfil.Visible = false;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            btnConfiguracoes.PerformClick();
        }

        private void btnConfiguracoes_Click(object sender, EventArgs e)
        {
            pnlConfiguracoes.Visible = true;
            pnlDashboard.Visible = false;
            pnlAbrirChamado.Visible = false;
            pnlRelatorios.Visible = false;
            pnlTodosChamados.Visible = false;
            pnlPerfil.Visible = false;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            btnAbrirChamado.PerformClick();
        }

        private void btnConfirmarChamado_Click(object sender, EventArgs e)
        {
            // 1. Validação: Verifica se os campos obrigatórios estão preenchido

            //resolver o problema que fica mostrando um texto que tem que ser apagado, esta em "".


            if (string.IsNullOrWhiteSpace(txtTituloChamado.Text) || txtTituloChamado.Text == "" ||
                string.IsNullOrWhiteSpace(txtSolicitanteChamado.Text) || txtSolicitanteChamado.Text == "" ||
                cmbPrioridadeChamado.Text == "" ||
                cmbCategoriaChamado.Text == "" ||
                string.IsNullOrWhiteSpace(txtDescricaoChamado.Text) || txtDescricaoChamado.Text == "")
            {
                MessageBox.Show("Por favor, preencha todos os campos com asterisco (*).", "Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Para a execução aqui se a validação falhar
            }

            // 2. Coleta dos dados dos campos
            string titulo = txtTituloChamado.Text;
            string solicitante = txtSolicitanteChamado.Text;
            string prioridade = cmbPrioridadeChamado.Text;
            string categoria = cmbCategoriaChamado.Text;
            string emailContato = txtEmailContato.Text; // Usando o nome do seu controle
            string descricao = txtDescricaoChamado.Text;


            try
            {
                // 3. Agora passamos o nome da empresa do usuário que está logado
                Database.AbrirChamado(titulo, solicitante, prioridade, categoria, emailContato, descricao, this.usuarioLogado.NomeEmpresa);

                MessageBox.Show("Chamado aberto com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 4. Ações de sucesso:
                LimparCamposAbrirChamado();  // Limpa os campos para o próximo chamado
                CarregarChamados();         // ATUALIZA a lista de chamados na Home
                pnlDashboard.Visible = true; // Volta para a tela Home
                pnlAbrirChamado.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro ao salvar o chamado: " + ex.Message, "Erro de Banco de Dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
        // Método auxiliar para limpar os campos após o envio
        private void LimparCamposAbrirChamado()
        {
            //nao mexer!!!!!!!!!
            txtTituloChamado.Text = "";
            txtTituloChamado.ForeColor = Color.Black;
            txtSolicitanteChamado.Text = "";
            txtSolicitanteChamado.ForeColor = Color.Black;
            cmbPrioridadeChamado.Text = "";
            cmbPrioridadeChamado.ForeColor = Color.Black;
            cmbCategoriaChamado.Text = "";
            cmbCategoriaChamado.ForeColor = Color.Black;
            txtEmailContato.Text = "";
            txtEmailContato.ForeColor = Color.Black;
            txtDescricaoChamado.Text = "";
            txtDescricaoChamado.ForeColor = Color.Black;
        }

        private void txtTituloChamado_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvNovosChamados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void pictureEscolhaArquivo_Click(object sender, EventArgs e)
        {
            // 1. Abre a janela do Explorador de Arquivos.
            // 2. O 'if' verifica se o usuário selecionou um arquivo e clicou em "OK".
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Se o usuário escolheu um arquivo, pegamos o caminho completo dele...
                string caminhoDoArquivo = openFileDialog1.FileName;

                // ...e colocamos esse caminho no TextBox.
                // (Lembre-se de usar o nome real do seu TextBox, como 'textBox4')
                textBox4.Text = caminhoDoArquivo;
            }
        }

        private void butaocancelar_Click(object sender, EventArgs e)
        {
            pnlDashboard.Visible = true;
            pnlAbrirChamado.Visible = false;
            pnlRelatorios.Visible = false;
            pnlTodosChamados.Visible = false;
            pnlConfiguracoes.Visible = false;
            pnlPerfil.Visible = false;
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void lblBoasVindas_Click(object sender, EventArgs e)
        {

        }

        private void pnlPerfil_Paint(object sender, PaintEventArgs e)
        {
           
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            pnlPerfil.Visible = true;
            pnlDashboard.Visible = false;
            pnlAbrirChamado.Visible = false;
            pnlRelatorios.Visible = false;
            pnlTodosChamados.Visible = false;
            pnlConfiguracoes.Visible = false;

            lblBoasVindas1.Text = this.usuarioLogado.Nome;


        }

        private void lblBoasVindas1_Click(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pnlPerfil.Visible = false;
            pnlDashboard.Visible = true;
            pnlAbrirChamado.Visible = false;
            pnlRelatorios.Visible = false;
            pnlTodosChamados.Visible = false;
            pnlConfiguracoes.Visible = false;
        }


        private const string PlaceholderTitulo = "Nome";
        
        


        private void txtPerfilNomeUsuario_Enter(object sender, EventArgs e)
        {
            // Se o texto atual é o placeholder...
            if (txtPerfilNomeUsuario.Text == PlaceholderTitulo)
            {
                // ...apaga o texto e muda a cor para preto.
                txtPerfilNomeUsuario.Text = "";
                txtPerfilNomeUsuario.ForeColor = Color.Black;
            }
        }

        private void txtPerfilNomeUsuario_Leave(object sender, EventArgs e)
        {
            // Se o campo ficou vazio...
            if (string.IsNullOrWhiteSpace(txtPerfilNomeUsuario.Text))
            {
                // ...coloca o placeholder de volta e muda a cor para cinza.
                txtPerfilNomeUsuario.Text = PlaceholderTitulo;
                txtPerfilNomeUsuario.ForeColor = Color.Gray;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void txtPerfilNomeCompleto_Leave(object sender, EventArgs e)
        {

        }

        private void txtPerfilNomeCompleto_Enter(object sender, EventArgs e)
        {

        }

        private void txtPerfilEmail_Leave(object sender, EventArgs e)
        {

        }

        private void txtPerfilEmail_Enter(object sender, EventArgs e)
        {

        }

        private void txtPerfilArea_Leave(object sender, EventArgs e)
        {

        }

        private void txtPerfilArea_Enter(object sender, EventArgs e)
        {

        }

        private void txtPerfilTelefone_Leave(object sender, EventArgs e)
        {

        }

        private void txtPerfilTelefone_Enter(object sender, EventArgs e)
        {

        }

        private void txtPerfilDataCadastro_Leave(object sender, EventArgs e)
        {

        }

        private void txtPerfilDataCadastro_Enter(object sender, EventArgs e)
        {

        }
    }
}  
