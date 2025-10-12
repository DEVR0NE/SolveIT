using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaLogin.Data; // Adicionado para reconhecer a classe 'UsuarioLogado'

namespace SistemaLogin
{
    public partial class TelaPrincipal : Form
    {
        // --- CONSTRUTOR ATUALIZADO ---
        // Ele agora recebe um objeto 'UsuarioLogado' com os dados de quem entrou
        public TelaPrincipal(UsuarioLogado usuario)
        {
            InitializeComponent();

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
                if (roundedButton1 != null)
                {
                    roundedButton1.Visible = false;
                }
                // Você pode esconder outros botões aqui também
            }
            // Se for "Agente" ou "Adm", não escondemos nada neste exemplo.
        }

        private void TelaPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void roundedButton1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            roundedButton1.PerformClick();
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

        private void label3_Click_1(object sender, EventArgs e)
        {
            // Torna o painel do Dashboard (com as listas) visível
            pnlDashboard.Visible = true;

            // Garante que o painel de Abrir Chamado esteja escondido
            pnlAbrirChamado.Visible = false;
        }
        // Use o nome real do seu botão "+ Abrir Chamado"
        
        private void btnAbrirChamado_Click_1(object sender, EventArgs e)
        {
            pnlDashboard.Visible = false;    // Esconde a Home
            pnlAbrirChamado.Visible = true;  // Mostra a tela de abrir chamado
        }

        private void pnlAbrirChamado_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void roundedButton2_Click(object sender, EventArgs e)
        {

        }
    }
}