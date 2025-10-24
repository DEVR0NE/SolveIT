using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace SistemaLogin.Data
{
    // Classe atualizada para incluir Email e Telefone
    public class UsuarioLogado
    {
        public string Nome { get; set; }
        public string Role { get; set; }
        public string NomeEmpresa { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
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

        // 3. Cria a tabela de usuários (ATUALIZADO com Telefone)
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
                        Telefone NVARCHAR(20) NULL  -- <-- NOVA COLUNA ADICIONADA
                    );";
                // Comando para adicionar a coluna caso a tabela já exista (executa apenas uma vez)
                string sqlAlter = @"
                    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Usuarios' AND COLUMN_NAME = 'Telefone')
                    ALTER TABLE Usuarios ADD Telefone NVARCHAR(20) NULL;";

                using (var comandoCreate = new SqlCommand(sql, conexao))
                {
                    comandoCreate.ExecuteNonQuery();
                }
                using (var comandoAlter = new SqlCommand(sqlAlter, conexao))
                {
                    comandoAlter.ExecuteNonQuery();
                }
            }
        }

        // 4. Cadastra um novo usuário
        public static int RegistrarUsuario(string nome, string email, string senha, string nomeEmpresa, string tamanhoEmpresa)
        {
            CriarTabelaUsuarios(); // Garante que a coluna Telefone exista
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string senhaHash = GerarHashSHA256(senha);
                // O INSERT não precisa mudar, pois Telefone permite NULL
                string sql = "INSERT INTO Usuarios (Nome, Email, Senha, NomeEmpresa, TamanhoEmpresa, Role) VALUES (@Nome, @Email, @Senha, @NomeEmpresa, @TamanhoEmpresa, @Role)";

                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@Nome", nome);
                    comando.Parameters.AddWithValue("@Email", email);
                    comando.Parameters.AddWithValue("@Senha", senhaHash);
                    comando.Parameters.AddWithValue("@NomeEmpresa", nomeEmpresa);
                    comando.Parameters.AddWithValue("@TamanhoEmpresa", tamanhoEmpresa);
                    comando.Parameters.AddWithValue("@Role", "Usuario");
                    return comando.ExecuteNonQuery();
                }
            }
        }

        // 5. Valida login (ATUALIZADO para incluir Email e Telefone)
        public static UsuarioLogado ValidarLogin(string email, string senha)
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();
                // Busca também Email e Telefone
                string sql = "SELECT Senha, Nome, Role, NomeEmpresa, Email, Telefone FROM Usuarios WHERE Email = @Email";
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
                            string nomeEmpresaDoUsuario = reader["NomeEmpresa"] == DBNull.Value ? "" : reader["NomeEmpresa"].ToString();
                            string emailDoUsuario = reader["Email"].ToString();
                            string telefoneDoUsuario = reader["Telefone"] == DBNull.Value ? "" : reader["Telefone"].ToString(); // Trata se o telefone for NULL
                            string senhaDigitadaHash = GerarHashSHA256(senha);
                            if (senhaHashNoBanco == senhaDigitadaHash)
                            {
                                // Retorna o objeto completo
                                return new UsuarioLogado
                                {
                                    Nome = nomeDoUsuario,
                                    Role = roleDoUsuario,
                                    NomeEmpresa = nomeEmpresaDoUsuario,
                                    Email = emailDoUsuario,
                                    Telefone = telefoneDoUsuario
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
            // ... (seu código de criar tabela de chamados)
        }

        // 7. Salva um novo chamado
        public static void AbrirChamado(string titulo, string solicitante, string prioridade, string categoria, string emailContato, string descricao, string nomeEmpresa)
        {
            // ... (seu código de abrir chamado)
        }

        // 8. Busca os chamados
        public static DataTable BuscarChamados()
        {
            // ... (seu código de buscar chamados)
            // Garante que a tabela exista antes de tentar buscar dados
            CriarTabelaChamados();

            // Cria a tabela que vamos preencher e retornar
            DataTable dataTable = new DataTable();

            try // Adicionado Try/Catch para lidar com possíveis erros de conexão
            {
                using (var conexao = GetConnection())
                {
                    // O comando SQL para buscar os dados
                    string sql = "SELECT Id, Titulo, Prioridade, Categoria, Status, DataCriacao, NomeEmpresa, Solicitante, AtribuidoA FROM Chamados ORDER BY Id DESC";

                    // O SqlDataAdapter busca os dados e preenche a tabela
                    using (var adapter = new SqlDataAdapter(sql, conexao))
                    {
                        // Abre a conexão implicitamente e preenche o dataTable
                        adapter.Fill(dataTable);
                    }
                    // A conexão é fechada automaticamente pelo 'using'
                }
            }
            catch (Exception ex)
            {
                // Se der erro, mostra uma mensagem, mas ainda retorna a tabela vazia
                MessageBox.Show("Erro ao buscar chamados no banco de dados: " + ex.Message, "Erro de Banco de Dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // --- GARANTIA DE RETORNO ---
            // Esta linha está FORA do try/using, garantindo que SEMPRE será executada.
            // O método devolverá a tabela preenchida (se tudo deu certo) ou vazia (se deu erro).
            return dataTable;
        }
    }
}