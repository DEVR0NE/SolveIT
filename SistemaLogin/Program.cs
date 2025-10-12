using System;
using System.Windows.Forms;
using SistemaLogin.Data; // Adicione este using para acessar a classe Database

namespace SistemaLogin
{
    internal static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Garante que a tabela de usuários exista
            Database.CriarTabelaUsuarios();

            // ADICIONADO: Garante que a tabela de chamados exista
            Database.CriarTabelaChamados();

            // Inicia a tela de login
            Application.Run(new TelaLogin());
        }
    }
}