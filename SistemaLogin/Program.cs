using System;
using System.Windows.Forms;
using SistemaLogin.Data;
using SistemaLogin.Properties;

namespace SistemaLogin
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Database.CriarTabelaUsuarios();
            Database.CriarTabelaChamados();

            UsuarioLogado usuario = null;

            // 1. Tenta o Auto-Login com Token
            if (Settings.Default.RememberMe && !string.IsNullOrEmpty(Settings.Default.RememberedToken))
            {
                try { usuario = Database.ValidarLoginComToken(Settings.Default.RememberedEmail, Settings.Default.RememberedToken); }
                catch (Exception ex) { MessageBox.Show("Erro no auto-login: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }

            // 2. Decide qual tela abrir
            if (usuario != null)
            {
                // Auto-login funcionou, abre a TelaPrincipal
                Application.Run(new TelaPrincipal(usuario));
            }
            else
            {
                // Auto-login falhou, abre a TelaLogin e ESPERA
                TelaLogin telaLogin = new TelaLogin();
                telaLogin.ShowDialog(); // ShowDialog() pausa o código aqui até a tela fechar

                // 3. O código continua DEPOIS que a TelaLogin fecha.
                //    Verificamos se o login foi bem-sucedido.
                if (telaLogin.UsuarioLogadoComSucesso != null)
                {
                    // Login teve sucesso! Agora sim, inicia a TelaPrincipal
                    Application.Run(new TelaPrincipal(telaLogin.UsuarioLogadoComSucesso));
                }
                // Se UsuarioLogadoComSucesso for nulo (ex: usuário clicou no "X"),
                // o 'Main' termina e a aplicação fecha graciosamente, sem abrir mais nada.
            }
        }
    }
}