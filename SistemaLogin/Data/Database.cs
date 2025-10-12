using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace SistemaLogin.Data
{
    // Esta classe é o nosso "crachá" para carregar os dados do usuário logado
    public class UsuarioLogado
    {
        public string Nome { get; set; }
        public string Role { get; set; }
    }

    internal class Database
    {
        private static string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=SolveIT;Integrated Security=True;";

        // 1. Retorna a conexão com o banco
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        // 2. Gera hash SHA256 da senha
        public static string GerarHashSHA256(string senha)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(senha);
                byte[] hash = sha256.ComputeHash(bytes);

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < hash.Length; i++)
                {
                    builder.Append(hash[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        // 3. Cria a tabela de usuários se ainda não existir
        public static void CriarTabelaUsuarios()
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Usuarios' AND xtype='U')
                    CREATE TABLE Usuarios (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        Nome NVARCHAR(100) NOT NULL,
                        Email NVARCHAR(100) NOT NULL UNIQUE,
                        Senha NVARCHAR(256) NOT NULL,
                        NomeEmpresa NVARCHAR(100),
                        TamanhoEmpresa NVARCHAR(50),
                        Role NVARCHAR(50) NOT NULL DEFAULT 'Usuario'
                    );";
                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.ExecuteNonQuery();
                }
            }
        }

        // 4. Cadastra um novo usuário
        public static void RegistrarUsuario(string nome, string email, string senha, string nomeEmpresa, string tamanhoEmpresa)
        {
            CriarTabelaUsuarios();

            using (var conexao = GetConnection())
            {
                conexao.Open();
                string senhaHash = GerarHashSHA256(senha);

                string sql = "INSERT INTO Usuarios (Nome, Email, Senha, NomeEmpresa, TamanhoEmpresa, Role) VALUES (@Nome, @Email, @Senha, @NomeEmpresa, @TamanhoEmpresa, @Role)";

                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@Nome", nome);
                    comando.Parameters.AddWithValue("@Email", email);
                    comando.Parameters.AddWithValue("@Senha", senhaHash);
                    comando.Parameters.AddWithValue("@NomeEmpresa", nomeEmpresa);
                    comando.Parameters.AddWithValue("@TamanhoEmpresa", tamanhoEmpresa);
                    comando.Parameters.AddWithValue("@Role", "Usuario");

                    comando.ExecuteNonQuery();
                }
            }
        }

        // 5. Valida login 
        public static UsuarioLogado ValidarLogin(string email, string senha)
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = "SELECT Senha, Nome, Role FROM Usuarios WHERE Email = @Email";
                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@Email", email);
                    using (var reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string senhaHashNoBanco = reader["Senha"].ToString();
                            string nomeDoUsuario = reader["Nome"].ToString();
                            string roleDoUsuario = reader["Role"].ToString();
                            string senhaDigitadaHash = GerarHashSHA256(senha);

                            if (senhaHashNoBanco == senhaDigitadaHash)
                            {
                                return new UsuarioLogado { Nome = nomeDoUsuario, Role = roleDoUsuario };
                            }
                        }
                    }
                }
            }
            return null;
        }

        // --- NOVO MÉTODO ADICIONADO ---
        // 6. Cria a tabela de chamados se ainda não existir
        public static void CriarTabelaChamados()
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Chamados' AND xtype='U')
                    CREATE TABLE Chamados (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        Titulo NVARCHAR(200) NOT NULL,
                        Descricao NVARCHAR(MAX) NOT NULL,
                        Prioridade NVARCHAR(50),
                        Categoria NVARCHAR(100),
                        Status NVARCHAR(50),
                        DataCriacao DATETIME NOT NULL,
                        NomeEmpresa NVARCHAR(100),
                        Solicitante NVARCHAR(100),
                        AtribuidoA NVARCHAR(100)
                    );";
                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.ExecuteNonQuery();
                }
            }
        }
        // --- NOVO MÉTODO PARA BUSCAR OS CHAMADOS ---
        public static DataTable BuscarChamados()
        {
            // Garante que a tabela exista antes de tentar buscar dados
            CriarTabelaChamados();

            // O DataTable é como uma tabela do Excel na memória, perfeito para o DataGridView
            DataTable dataTable = new DataTable();

            using (var conexao = GetConnection())
            {
                // Comando SQL para selecionar as colunas que queremos mostrar.
                // ORDER BY Id DESC mostra os chamados mais recentes primeiro.
                string sql = "SELECT Id, Titulo, Prioridade, Categoria, Status, DataCriacao, NomeEmpresa, Solicitante, AtribuidoA FROM Chamados ORDER BY Id DESC";

                // O SqlDataAdapter é a ferramenta ideal para buscar dados e preencher uma tabela
                using (var adapter = new SqlDataAdapter(sql, conexao))
                {
                    // O método Fill executa a consulta e joga os resultados no nosso DataTable
                    adapter.Fill(dataTable);
                }
            }
            return dataTable;
        }
    }
}