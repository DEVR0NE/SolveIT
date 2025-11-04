using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using SistemaLogin;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SistemaLogin.Data
{
    public class UsuarioLogado
    {
        public string Nome { get; set; }
        public string Role { get; set; }
        public string NomeEmpresa { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public DateTime DataCadastro { get; set; }
        public byte[] FotoPerfil { get; set; }
    }

    // [IMPORTANTE] A classe Chamado precisa estar aqui (ou em um arquivo 'Chamado.cs')
    // DENTRO do namespace 'SistemaLogin.Data' para corrigir o erro CS0029
    public class Chamado
    {
        public int ID { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string Prioridade { get; set; }
        public string Categoria { get; set; }
        public string Status { get; set; }
        public DateTime Data { get; set; }
        public string NomeEmpresa { get; set; }
        public string Solicitante { get; set; }
        public string AtribuidoA { get; set; }
    }


    internal class Database
    {
        private static string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=SolveIT;Integrated Security=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static string GerarHashSHA256(string senha)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(senha);
                byte[] hash = sha256.ComputeHash(bytes);
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < hash.Length; i++) { builder.Append(hash[i].ToString("x2")); }
                return builder.ToString();
            }
        }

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
                    AuthToken NVARCHAR(256) NULL,     
                    TokenExpires DATETIME NULL,        
                    FotoPerfil VARBINARY(MAX) NULL    
                );";
                string sqlAlterTelefone = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Usuarios' AND COLUMN_NAME = 'Telefone') ALTER TABLE Usuarios ADD Telefone NVARCHAR(20) NULL";
                string sqlAlterData = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Usuarios' AND COLUMN_NAME = 'DataCadastro') ALTER TABLE Usuarios ADD DataCadastro DATETIME NOT NULL DEFAULT GETDATE()";
                string sqlAlterToken = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Usuarios' AND COLUMN_NAME = 'AuthToken') ALTER TABLE Usuarios ADD AuthToken NVARCHAR(256) NULL";
                string sqlAlterExpires = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Usuarios' AND COLUMN_NAME = 'TokenExpires') ALTER TABLE Usuarios ADD TokenExpires DATETIME NULL";
                string sqlAlterFoto = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Usuarios' AND COLUMN_NAME = 'FotoPerfil') ALTER TABLE Usuarios ADD FotoPerfil VARBINARY(MAX) NULL";

                using (var comando = new SqlCommand(sql, conexao)) { comando.ExecuteNonQuery(); }
                using (var comando = new SqlCommand(sqlAlterTelefone, conexao)) { comando.ExecuteNonQuery(); }
                using (var comando = new SqlCommand(sqlAlterData, conexao)) { comando.ExecuteNonQuery(); }
                using (var comando = new SqlCommand(sqlAlterToken, conexao)) { comando.ExecuteNonQuery(); }
                using (var comando = new SqlCommand(sqlAlterExpires, conexao)) { comando.ExecuteNonQuery(); }
                using (var comando = new SqlCommand(sqlAlterFoto, conexao)) { comando.ExecuteNonQuery(); }
            }
        }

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
                                return new UsuarioLogado
                                {
                                    Nome = reader["Nome"].ToString(),
                                    Role = reader["Role"].ToString(),
                                    NomeEmpresa = reader["NomeEmpresa"] == DBNull.Value ? "" : reader["NomeEmpresa"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    Telefone = reader["Telefone"] == DBNull.Value ? "" : reader["Telefone"].ToString(),
                                    DataCadastro = (DateTime)reader["DataCadastro"],
                                    FotoPerfil = reader["FotoPerfil"] == DBNull.Value ? null : (byte[])reader["FotoPerfil"]
                                };
                            }
                        }
                    }
                }
            }
            return null;
        }

        public static void AtualizarPerfilUsuario(string emailAtual, string novoNome, string novoTelefone, byte[] novaFoto)
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = "UPDATE Usuarios SET Nome = @NovoNome, Telefone = @NovoTelefone, FotoPerfil = @NovaFoto WHERE Email = @EmailAtual";

                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@NovoNome", novoNome);
                    comando.Parameters.AddWithValue("@EmailAtual", emailAtual);
                    comando.Parameters.AddWithValue("@NovoTelefone", string.IsNullOrWhiteSpace(novoTelefone) ? (object)DBNull.Value : novoTelefone);

                    SqlParameter fotoParam = new SqlParameter("@NovaFoto", SqlDbType.VarBinary, -1);
                    if (novaFoto != null)
                    {
                        fotoParam.Value = novaFoto;
                    }
                    else
                    {
                        fotoParam.Value = DBNull.Value;
                    }
                    comando.Parameters.Add(fotoParam);

                    comando.ExecuteNonQuery();
                }
            }
        }

        #region MÉTODOS DE CHAMADOS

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

        // 1. MÉTODO PARA TABELA 1 (Novos Chamados)
        public static DataTable BuscarChamadosNovos()
        {
            CriarTabelaChamados();
            DataTable dataTable = new DataTable();
            try
            {
                using (var conexao = GetConnection())
                {
                    // --- [CORREÇÃO AQUI] ---
                    // O seu código antigo estava 'IS NOT NULL'. O correto é 'IS NULL'.
                    string sql = @"SELECT * FROM Chamados 
                                   WHERE AtribuidoA IS NULL 
                                   ORDER BY Id DESC";
                    using (var adapter = new SqlDataAdapter(sql, conexao))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar novos chamados: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }

        // 2. MÉTODO PARA TABELA 2 (Atribuídos)
        public static DataTable BuscarChamadosAtribuidos()
        {
            CriarTabelaChamados();
            DataTable dataTable = new DataTable();
            try
            {
                using (var conexao = GetConnection())
                {
                    string sql = @"SELECT * FROM Chamados 
                                   WHERE AtribuidoA IS NOT NULL 
                                   ORDER BY Id DESC";
                    using (var adapter = new SqlDataAdapter(sql, conexao))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar chamados atribuídos: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }

        // 3. MÉTODO PARA O UPDATE (Mover de Tabela 1 para Tabela 2)
        // [CORREÇÃO] Este é o método de 3 argumentos que o TelaPrincipal.cs precisa
        public static void AtribuirChamado(int idChamado, string nomeAgente, string novoStatus)
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = "UPDATE Chamados SET AtribuidoA = @NomeAgente, Status = @NovoStatus WHERE Id = @IdChamado";
                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@NomeAgente", nomeAgente);
                    comando.Parameters.AddWithValue("@NovoStatus", novoStatus);
                    comando.Parameters.AddWithValue("@IdChamado", idChamado);
                    comando.ExecuteNonQuery();
                }
            }
        }

        // 4. MÉTODO PARA O RELATÓRIO (BUSCA TUDO)
        public static DataTable BuscarTodosOsChamados()
        {
            CriarTabelaChamados();
            DataTable dataTable = new DataTable();
            try
            {
                using (var conexao = GetConnection())
                {
                    string sql = @"SELECT * FROM Chamados 
                                   ORDER BY Id DESC";
                    using (var adapter = new SqlDataAdapter(sql, conexao))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar todos os chamados: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }

        #endregion

        #region MÉTODOS DE TOKEN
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
                            return new UsuarioLogado
                            {
                                Nome = reader["Nome"].ToString(),
                                Role = reader["Role"].ToString(),
                                NomeEmpresa = reader["NomeEmpresa"] == DBNull.Value ? "" : reader["NomeEmpresa"].ToString(),
                                Email = reader["Email"].ToString(),
                                Telefone = reader["Telefone"] == DBNull.Value ? "" : reader["Telefone"].ToString(),
                                DataCadastro = (DateTime)reader["DataCadastro"],
                                FotoPerfil = reader["FotoPerfil"] == DBNull.Value ? null : (byte[])reader["FotoPerfil"]
                            };
                        }
                    }
                }
            }
            return null;
        }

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
        #endregion

        public static List<Chamado> ConverterDataTableParaLista(DataTable dt)
        {
            List<Chamado> listaChamados = new List<Chamado>();

            if (dt == null || dt.Rows.Count == 0)
            {
                return listaChamados;
            }

            foreach (DataRow row in dt.Rows)
            {
                Chamado c = new Chamado
                {
                    ID = Convert.ToInt32(row["Id"]),
                    Titulo = row["Titulo"].ToString(),
                    Descricao = row["Descricao"].ToString(), // <-- Adicionado
                    Prioridade = row["Prioridade"].ToString(),
                    Categoria = row["Categoria"].ToString(),
                    Status = row["Status"].ToString(),
                    Data = Convert.ToDateTime(row["DataCriacao"]),
                    NomeEmpresa = row["NomeEmpresa"].ToString(),
                    Solicitante = row["Solicitante"].ToString(),
                    AtribuidoA = row["AtribuidoA"] != DBNull.Value ? row["AtribuidoA"].ToString() : "Não Atribuído"
                };
                listaChamados.Add(c);
            }
            return listaChamados;
        }
    }
}