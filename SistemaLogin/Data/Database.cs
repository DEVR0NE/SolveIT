using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace SistemaLogin.Data
{
    // Classe atualizada para incluir Email, Telefone e DataCadastro
    public class UsuarioLogado
    {
        public string Nome { get; set; }
        public string Role { get; set; }
        public string NomeEmpresa { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public DateTime DataCadastro { get; set; } // Nova propriedade
    }

    internal class Database
    {
        private static string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=SolveIT;Integrated Security=True;";
        // Se estiver usando o arquivo .mdf local, use a outra connectionString:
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

        // 3. Cria a tabela de usuários (ATUALIZADO com Telefone e DataCadastro)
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
                        DataCadastro DATETIME NOT NULL DEFAULT GETDATE() -- <-- NOVA COLUNA
                    );";

                // Comandos para adicionar colunas se a tabela já existir (executa apenas uma vez)
                string sqlAlterTelefone = @"
                    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Usuarios' AND COLUMN_NAME = 'Telefone')
                    ALTER TABLE Usuarios ADD Telefone NVARCHAR(20) NULL;";
                string sqlAlterData = @"
                    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Usuarios' AND COLUMN_NAME = 'DataCadastro')
                    ALTER TABLE Usuarios ADD DataCadastro DATETIME NOT NULL DEFAULT GETDATE();";

                using (var comandoCreate = new SqlCommand(sql, conexao)) { comandoCreate.ExecuteNonQuery(); }
                using (var comandoAlter = new SqlCommand(sqlAlterTelefone, conexao)) { comandoAlter.ExecuteNonQuery(); }
                using (var comandoAlterData = new SqlCommand(sqlAlterData, conexao)) { comandoAlterData.ExecuteNonQuery(); }
            }
        }

        // 4. Cadastra um novo usuário (ATUALIZADO para incluir DataCadastro)
        public static int RegistrarUsuario(string nome, string email, string senha, string nomeEmpresa, string tamanhoEmpresa)
        {
            CriarTabelaUsuarios(); // Garante que as novas colunas existam
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string senhaHash = GerarHashSHA256(senha);
                // Adiciona DataCadastro ao inserir
                string sql = "INSERT INTO Usuarios (Nome, Email, Senha, NomeEmpresa, TamanhoEmpresa, Role, DataCadastro) VALUES (@Nome, @Email, @Senha, @NomeEmpresa, @TamanhoEmpresa, @Role, @DataCadastro)";

                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@Nome", nome);
                    comando.Parameters.AddWithValue("@Email", email);
                    comando.Parameters.AddWithValue("@Senha", senhaHash);
                    comando.Parameters.AddWithValue("@NomeEmpresa", nomeEmpresa);
                    comando.Parameters.AddWithValue("@TamanhoEmpresa", tamanhoEmpresa);
                    comando.Parameters.AddWithValue("@Role", "Usuario");
                    comando.Parameters.AddWithValue("@DataCadastro", DateTime.Now); // Salva a data atual
                    return comando.ExecuteNonQuery();
                }
            }
        }

        // 5. Valida login (ATUALIZADO para incluir Email, Telefone e DataCadastro)
        public static UsuarioLogado ValidarLogin(string email, string senha)
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();
                // Busca todos os campos do "crachá"
                string sql = "SELECT Senha, Nome, Role, NomeEmpresa, Email, Telefone, DataCadastro FROM Usuarios WHERE Email = @Email";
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
                                // Retorna o objeto "crachá" completo
                                return new UsuarioLogado
                                {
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

        // --- NOVO MÉTODO PARA ATUALIZAR O PERFIL ---
        public static void AtualizarPerfilUsuario(string emailAtual, string novoNome, string novoTelefone)
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = "UPDATE Usuarios SET Nome = @NovoNome, Telefone = @NovoTelefone WHERE Email = @EmailAtual";

                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@NovoNome", novoNome);
                    // Se o telefone vier vazio, salva NULL no banco
                    if (string.IsNullOrWhiteSpace(novoTelefone))
                    {
                        comando.Parameters.AddWithValue("@NovoTelefone", DBNull.Value);
                    }
                    else
                    {
                        comando.Parameters.AddWithValue("@NovoTelefone", novoTelefone);
                    }
                    comando.Parameters.AddWithValue("@EmailAtual", emailAtual);

                    comando.ExecuteNonQuery();
                }
            }
        }

        // 6. Cria a tabela de chamados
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

        // 7. Salva um novo chamado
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

        // 8. Busca os chamados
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
                MessageBox.Show("Erro ao buscar chamados no banco de dados: " + ex.Message, "Erro de Banco de Dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }
    }
}