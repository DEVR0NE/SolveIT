using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace SistemaLogin.Data
{
    // Classe "crachá" atualizada com todos os dados do perfil
    public class UsuarioLogado
    {
        public string Nome { get; set; }
        public string Role { get; set; }
        public string NomeEmpresa { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public DateTime DataCadastro { get; set; }
    }

    internal class Database
    {
        private static string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=SolveIT;Integrated Security=True;";
            // Se estiver usando o .mdf local, use a outra string:
            // @"Data Source=(localdb)\MSSQLLocalDB;AttachDbFilename=" + System.IO.Path.GetFullPath(@"..\..\SolveIT.mdf") + ";Integrated Security=True;";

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

        // 3. Cria a tabela de usuários (ATUALIZADO com colunas de Token)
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
                    Role NVARCHAR(50) NOT NULL DEFAULT 'Usuario',
                    Telefone NVARCHAR(20) NULL,
                    DataCadastro DATETIME NOT NULL DEFAULT GETDATE(),
                    AuthToken NVARCHAR(256) NULL,    -- <-- COLUNA NOVA
                    TokenExpires DATETIME NULL       -- <-- COLUNA NOVA
                );";
                
                // Comandos para adicionar colunas se a tabela já existir (garantia)
                string sqlAlterTelefone = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Usuarios' AND COLUMN_NAME = 'Telefone') ALTER TABLE Usuarios ADD Telefone NVARCHAR(20) NULL";
                string sqlAlterData = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Usuarios' AND COLUMN_NAME = 'DataCadastro') ALTER TABLE Usuarios ADD DataCadastro DATETIME NOT NULL DEFAULT GETDATE()";
                string sqlAlterToken = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Usuarios' AND COLUMN_NAME = 'AuthToken') ALTER TABLE Usuarios ADD AuthToken NVARCHAR(256) NULL";
                string sqlAlterExpires = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Usuarios' AND COLUMN_NAME = 'TokenExpires') ALTER TABLE Usuarios ADD TokenExpires DATETIME NULL";

                using (var comando = new SqlCommand(sql, conexao)) { comando.ExecuteNonQuery(); }
                using (var comando = new SqlCommand(sqlAlterTelefone, conexao)) { comando.ExecuteNonQuery(); }
                using (var comando = new SqlCommand(sqlAlterData, conexao)) { comando.ExecuteNonQuery(); }
                using (var comando = new SqlCommand(sqlAlterToken, conexao)) { comando.ExecuteNonQuery(); }
                using (var comando = new SqlCommand(sqlAlterExpires, conexao)) { comando.ExecuteNonQuery(); }
            }
        }

        // 4. Cadastra um novo usuário
        public static int RegistrarUsuario(string nome, string email, string senha, string nomeEmpresa, string tamanhoEmpresa)
        {
            CriarTabelaUsuarios();
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string senhaHash = GerarHashSHA256(senha);
                string sql = "INSERT INTO Usuarios (Nome, Email, Senha, NomeEmpresa, TamanhoEmpresa, Role, DataCadastro) VALUES (@Nome, @Email, @Senha, @NomeEmpresa, @TamanhoEmpresa, @Role, @DataCadastro)";
                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@Nome", nome);
                    comando.Parameters.AddWithValue("@Email", email);
                    comando.Parameters.AddWithValue("@Senha", senhaHash);
                    comando.Parameters.AddWithValue("@NomeEmpresa", nomeEmpresa);
                    comando.Parameters.AddWithValue("@TamanhoEmpresa", tamanhoEmpresa);
                    comando.Parameters.AddWithValue("@Role", "Usuario");
                    comando.Parameters.AddWithValue("@DataCadastro", DateTime.Now);
                    return comando.ExecuteNonQuery();
                }
            }
        }

        // 5. Valida login (com senha)
        public static UsuarioLogado ValidarLogin(string email, string senha)
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = "SELECT * FROM Usuarios WHERE Email = @Email";
                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@Email", email);
                    using (var reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string senhaHashNoBanco = reader["Senha"].ToString();
                            string senhaDigitadaHash = GerarHashSHA256(senha);
                            if (senhaHashNoBanco == senhaDigitadaHash)
                            {
                                return new UsuarioLogado {
                                    Nome = reader["Nome"].ToString(),
                                    Role = reader["Role"].ToString(),
                                    NomeEmpresa = reader["NomeEmpresa"] == DBNull.Value ? "" : reader["NomeEmpresa"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    Telefone = reader["Telefone"] == DBNull.Value ? "" : reader["Telefone"].ToString(),
                                    DataCadastro = (DateTime)reader["DataCadastro"]
                                };
                            }
                        }
                    }
                }
            }
            return null;
        }
        
        // 6. Atualiza o perfil do usuário
        public static void AtualizarPerfilUsuario(string emailAtual, string novoNome, string novoTelefone)
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = "UPDATE Usuarios SET Nome = @NovoNome, Telefone = @NovoTelefone WHERE Email = @EmailAtual";
                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@NovoNome", novoNome);
                    comando.Parameters.AddWithValue("@NovoTelefone", string.IsNullOrWhiteSpace(novoTelefone) ? (object)DBNull.Value : novoTelefone);
                    comando.Parameters.AddWithValue("@EmailAtual", emailAtual);
                    comando.ExecuteNonQuery();
                }
            }
        }
        
        // --- MÉTODOS DE CHAMADOS ---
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
                using (var comando = new SqlCommand(sql, conexao)) { comando.ExecuteNonQuery(); }
            }
        }

        public static void AbrirChamado(string titulo, string solicitante, string prioridade, string categoria, string emailContato, string descricao, string nomeEmpresa)
        {
            CriarTabelaChamados();
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = @"INSERT INTO Chamados 
                                (Titulo, Solicitante, Prioridade, Categoria, Descricao, Status, DataCriacao, NomeEmpresa) 
                               VALUES 
                                (@Titulo, @Solicitante, @Prioridade, @Categoria, @Descricao, @Status, @DataCriacao, @NomeEmpresa)";
                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@Titulo", titulo);
                    comando.Parameters.AddWithValue("@Solicitante", solicitante);
                    comando.Parameters.AddWithValue("@Prioridade", prioridade);
                    comando.Parameters.AddWithValue("@Categoria", categoria);
                    comando.Parameters.AddWithValue("@Descricao", descricao);
                    comando.Parameters.AddWithValue("@Status", "Aberto");
                    comando.Parameters.AddWithValue("@DataCriacao", DateTime.Now);
                    comando.Parameters.AddWithValue("@NomeEmpresa", nomeEmpresa);
                    comando.ExecuteNonQuery();
                }
            }
        }
        
        public static DataTable BuscarChamados()
        {
            CriarTabelaChamados();
            DataTable dataTable = new DataTable();
            try
            {
                using (var conexao = GetConnection())
                {
                    string sql = "SELECT Id, Titulo, Prioridade, Categoria, Status, DataCriacao, NomeEmpresa, Solicitante, AtribuidoA FROM Chamados ORDER BY Id DESC";
                    using (var adapter = new SqlDataAdapter(sql, conexao))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar chamados: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }

        // --- MÉTODOS NOVOS PARA LOGIN SEGURO COM TOKEN ---
        
        // 9. Salva um novo "crachá" (token) para o usuário no banco
        public static void SalvarToken(string email, string token, DateTime dataExpiracao)
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = "UPDATE Usuarios SET AuthToken = @Token, TokenExpires = @DataExpiracao WHERE Email = @Email";
                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@Token", token);
                    comando.Parameters.AddWithValue("@DataExpiracao", dataExpiracao);
                    comando.Parameters.AddWithValue("@Email", email);
                    comando.ExecuteNonQuery();
                }
            }
        }

        // 10. Valida um login usando o "crachá" (token) salvo
        public static UsuarioLogado ValidarLoginComToken(string email, string token)
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = "SELECT * FROM Usuarios WHERE Email = @Email AND AuthToken = @Token AND TokenExpires > @DataAtual";
                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@Email", email);
                    comando.Parameters.AddWithValue("@Token", token);
                    comando.Parameters.AddWithValue("@DataAtual", DateTime.Now); 
                    using (var reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Sucesso! Retorna o "crachá" completo
                            return new UsuarioLogado {
                                Nome = reader["Nome"].ToString(),
                                Role = reader["Role"].ToString(),
                                NomeEmpresa = reader["NomeEmpresa"] == DBNull.Value ? "" : reader["NomeEmpresa"].ToString(),
                                Email = reader["Email"].ToString(),
                                Telefone = reader["Telefone"] == DBNull.Value ? "" : reader["Telefone"].ToString(),
                                DataCadastro = (DateTime)reader["DataCadastro"]
                            };
                        }
                    }
                }
            }
            return null; // Token inválido, expirado ou não encontrado
        }

        // 11. Limpa o "crachá" (token) do banco de dados (para Logout)
        public static void LimparToken(string email)
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = "UPDATE Usuarios SET AuthToken = NULL, TokenExpires = NULL WHERE Email = @Email";
                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@Email", email);
                    comando.ExecuteNonQuery();
                }
            }
        }
    } // Fim da classe Database
} // Fim do namespace