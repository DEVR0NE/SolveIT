using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using SistemaLogin;
using SistemaLogin.Data;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SistemaLogin.Data
{
    public class UsuarioLogado
    {
        public int ID { get; set; }
        public string Nome { get; set; }
        public string Role { get; set; }
        public string NomeEmpresa { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public DateTime DataCadastro { get; set; }
        public byte[] FotoPerfil { get; set; }
        public string Login { get; set; }
        public string Area { get; set; }
    }

    public class Chamado
    {
        public int ID { get; set; }
        public DateTime? DataCancelamento { get; set; } //tempo para reverter o cancelamento do chamado
        public string ComentarioFeedback { get; set; } // NOVO
        public string Resolvido { get; set; } // NOVO (Sim/Não)
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string TelaFone { get; set; } // (Campo antigo, mantido)
        public DateTime DataAbertura { get; set; } // (Campo antigo, mantido)
        public byte[] Imagem { get; set; } // (Campo antigo, mantido)
        public string Prioridade { get; set; }
        public string Categoria { get; set; }
        public string Status { get; set; }
        public DateTime Data { get; set; }
        public string NomeEmpresa { get; set; }
        public string Solicitante { get; set; }
        public string AtribuidoA { get; set; }
        public string Avaliacao { get; set; } // <-- NOVO
        public string EmailContato { get; set; } 
    }

    public class UsuarioListado
    {
        public int ID { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public string NomeEmpresa { get; set; }
        public string Status { get; set; }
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
                    FotoPerfil VARBINARY(MAX) NULL,
                    CPF NVARCHAR(14) NULL,            
                    Login NVARCHAR(100) NULL UNIQUE   
                );";

                string sqlAlterTelefone = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Usuarios' AND COLUMN_NAME = 'Telefone') ALTER TABLE Usuarios ADD Telefone NVARCHAR(20) NULL";
                string sqlAlterData = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Usuarios' AND COLUMN_NAME = 'DataCadastro') ALTER TABLE Usuarios ADD DataCadastro DATETIME NOT NULL DEFAULT GETDATE()";
                string sqlAlterToken = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Usuarios' AND COLUMN_NAME = 'AuthToken') ALTER TABLE Usuarios ADD AuthToken NVARCHAR(256) NULL";
                string sqlAlterExpires = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Usuarios' AND COLUMN_NAME = 'TokenExpires') ALTER TABLE Usuarios ADD TokenExpires DATETIME NULL";
                string sqlAlterFoto = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Usuarios' AND COLUMN_NAME = 'FotoPerfil') ALTER TABLE Usuarios ADD FotoPerfil VARBINARY(MAX) NULL";
                string sqlAlterCPF = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Usuarios' AND COLUMN_NAME = 'CPF') ALTER TABLE Usuarios ADD CPF NVARCHAR(14) NULL";
                string sqlAlterLogin = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Usuarios' AND COLUMN_NAME = 'Login') ALTER TABLE Usuarios ADD Login NVARCHAR(100) NULL";
                string sqlAlterLoginUnique = "IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'UQ_Usuarios_Login' AND object_id = OBJECT_ID('Usuarios')) ALTER TABLE Usuarios ADD CONSTRAINT UQ_Usuarios_Login UNIQUE (Login)";


                using (var comando = new SqlCommand(sql, conexao)) { comando.ExecuteNonQuery(); }

                using (var comando = new SqlCommand(sqlAlterTelefone, conexao)) { comando.ExecuteNonQuery(); }
                using (var comando = new SqlCommand(sqlAlterData, conexao)) { comando.ExecuteNonQuery(); }
                using (var comando = new SqlCommand(sqlAlterToken, conexao)) { comando.ExecuteNonQuery(); }
                using (var comando = new SqlCommand(sqlAlterExpires, conexao)) { comando.ExecuteNonQuery(); }
                using (var comando = new SqlCommand(sqlAlterFoto, conexao)) { comando.ExecuteNonQuery(); }
                using (var comando = new SqlCommand(sqlAlterCPF, conexao)) { comando.ExecuteNonQuery(); }
                using (var comando = new SqlCommand(sqlAlterLogin, conexao)) { comando.ExecuteNonQuery(); }
                try { using (var comando = new SqlCommand(sqlAlterLoginUnique, conexao)) { comando.ExecuteNonQuery(); } }
                catch (Exception) { /* Ignora */ }
            }
        }

        // Sobrecarga antiga (mantida para compatibilidade, mas redireciona)
        public static int RegistrarUsuario(string nome, string email, string senha, string nomeEmpresa, string tamanhoEmpresa)
        {
            return RegistrarUsuario(nome, email, senha, nomeEmpresa, null, email);
        }

        public static int RegistrarUsuario(string nome, string email, string senha, string nomeEmpresa, string cpf, string login)
        {
            CriarTabelaUsuarios();
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string senhaHash = GerarHashSHA256(senha);
                string sql = "INSERT INTO Usuarios (Nome, Email, Senha, NomeEmpresa, Role, DataCadastro, CPF, Login) VALUES (@Nome, @Email, @Senha, @NomeEmpresa, @Role, @DataCadastro, @CPF, @Login)";
                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@Nome", nome);
                    comando.Parameters.AddWithValue("@Email", email);
                    comando.Parameters.AddWithValue("@Senha", senhaHash);
                    comando.Parameters.AddWithValue("@NomeEmpresa", nomeEmpresa);
                    comando.Parameters.AddWithValue("@Role", "Usuario");
                    comando.Parameters.AddWithValue("@DataCadastro", DateTime.Now);
                    comando.Parameters.AddWithValue("@CPF", (object)cpf ?? DBNull.Value);
                    comando.Parameters.AddWithValue("@Login", (object)login ?? DBNull.Value);
                    return comando.ExecuteNonQuery();
                }
            }
        }

        public static bool LoginJaExiste(string login)
        {
            try
            {
                using (var conexao = GetConnection())
                {
                    conexao.Open();
                    string sql = "SELECT COUNT(1) FROM Usuarios WHERE Login = @Login";
                    using (var comando = new SqlCommand(sql, conexao))
                    {
                        comando.Parameters.AddWithValue("@Login", login);
                        int count = (int)comando.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception) { return false; }
        }

        public static bool EmailJaExiste(string email)
        {
            try
            {
                using (var conexao = GetConnection())
                {
                    conexao.Open();
                    string sql = "SELECT COUNT(1) FROM Usuarios WHERE Email = @Email";
                    using (var comando = new SqlCommand(sql, conexao))
                    {
                        comando.Parameters.AddWithValue("@Email", email);
                        int count = (int)comando.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception) { return false; }
        }

        public static UsuarioLogado ValidarLogin(string loginOuEmail, string senha)
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = "SELECT * FROM Usuarios WHERE Email = @LoginOuEmail OR Login = @LoginOuEmail";

                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@LoginOuEmail", loginOuEmail);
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
                                    ID = Convert.ToInt32(reader["Id"]),
                                    Nome = reader["Nome"].ToString(),
                                    Role = reader["Role"].ToString(),
                                    NomeEmpresa = reader["NomeEmpresa"] == DBNull.Value ? "" : reader["NomeEmpresa"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    Telefone = reader["Telefone"] == DBNull.Value ? "" : reader["Telefone"].ToString(),
                                    DataCadastro = (DateTime)reader["DataCadastro"],
                                    FotoPerfil = reader["FotoPerfil"] == DBNull.Value ? null : (byte[])reader["FotoPerfil"],
                                    Login = reader["Login"] == DBNull.Value ? "" : reader["Login"].ToString()
                                };
                            }
                        }
                    }
                }
            }
            return null;
        }

        // Sobrecarga antiga (mantida para compatibilidade)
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
                    if (novaFoto != null) { fotoParam.Value = novaFoto; }
                    else { fotoParam.Value = DBNull.Value; }
                    comando.Parameters.Add(fotoParam);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public static void AtualizarPerfilUsuario(string emailAtual, string novoNome, string novoTelefone, byte[] novaFoto, string novoLogin, string novaArea, DateTime novaData)
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();

                // 1. GARANTIA: Cria a coluna 'Area' se ela não existir no banco
                string sqlAlter = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Usuarios' AND COLUMN_NAME = 'Area') ALTER TABLE Usuarios ADD Area NVARCHAR(100) NULL";
                using (var cmdAlter = new SqlCommand(sqlAlter, conexao))
                {
                    cmdAlter.ExecuteNonQuery();
                }

                // 2. Verificação de Login duplicado (igual você já tinha)
                string checkSql = "SELECT COUNT(1) FROM Usuarios WHERE Login = @NovoLogin AND Email != @EmailAtual";
                using (var checkCmd = new SqlCommand(checkSql, conexao))
                {
                    checkCmd.Parameters.AddWithValue("@NovoLogin", novoLogin);
                    checkCmd.Parameters.AddWithValue("@EmailAtual", emailAtual);
                    if ((int)checkCmd.ExecuteScalar() > 0)
                    {
                        throw new Exception("Este nome de usuário (Login) já está em uso.");
                    }
                }

                // 3. ATUALIZAÇÃO (Incluindo Area e DataCadastro)
                string sql = @"UPDATE Usuarios 
                       SET Nome = @NovoNome, 
                           Telefone = @NovoTelefone, 
                           FotoPerfil = @NovaFoto,
                           Login = @NovoLogin,
                           Area = @NovaArea,
                           DataCadastro = @NovaData
                       WHERE Email = @EmailAtual";

                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@NovoNome", novoNome);
                    comando.Parameters.AddWithValue("@EmailAtual", emailAtual);
                    comando.Parameters.AddWithValue("@NovoTelefone", string.IsNullOrWhiteSpace(novoTelefone) ? (object)DBNull.Value : novoTelefone);
                    comando.Parameters.AddWithValue("@NovoLogin", novoLogin);

                    // Novos Parâmetros
                    comando.Parameters.AddWithValue("@NovaArea", string.IsNullOrWhiteSpace(novaArea) ? (object)DBNull.Value : novaArea);
                    comando.Parameters.AddWithValue("@NovaData", novaData);

                    SqlParameter fotoParam = new SqlParameter("@NovaFoto", SqlDbType.VarBinary, -1);
                    if (novaFoto != null) { fotoParam.Value = novaFoto; }
                    else { fotoParam.Value = DBNull.Value; }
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

                // 1. Cria a tabela se não existir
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
            AtribuidoA NVARCHAR(100),
            Avaliacao NVARCHAR(50) NULL,
            EmailContato NVARCHAR(100) NULL, 
            Imagem VARBINARY(MAX) NULL,
            DataCancelamento DATETIME NULL 
        );";

                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.ExecuteNonQuery();
                }

                // 2. ATUALIZAÇÃO AUTOMÁTICA: Adiciona DataCancelamento se faltar
                string sqlAlterData = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Chamados' AND COLUMN_NAME = 'DataCancelamento') ALTER TABLE Chamados ADD DataCancelamento DATETIME NULL";
                using (var comando = new SqlCommand(sqlAlterData, conexao))
                {
                    comando.ExecuteNonQuery();
                }

                // 3. Outras colunas (Email, Imagem...)
                string sqlAlterEmail = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Chamados' AND COLUMN_NAME = 'EmailContato') ALTER TABLE Chamados ADD EmailContato NVARCHAR(100) NULL";
                using (var comando = new SqlCommand(sqlAlterEmail, conexao))
                {
                    comando.ExecuteNonQuery();
                }

                string sqlAlterImagem = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Chamados' AND COLUMN_NAME = 'Imagem') ALTER TABLE Chamados ADD Imagem VARBINARY(MAX) NULL";
                using (var comando = new SqlCommand(sqlAlterImagem, conexao))
                {
                    comando.ExecuteNonQuery();
                }
                string sqlAlterComentario = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Chamados' AND COLUMN_NAME = 'ComentarioFeedback') ALTER TABLE Chamados ADD ComentarioFeedback NVARCHAR(MAX) NULL";
                using (var cmd = new SqlCommand(sqlAlterComentario, conexao)) { cmd.ExecuteNonQuery(); }

                string sqlAlterResolvido = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Chamados' AND COLUMN_NAME = 'Resolvido') ALTER TABLE Chamados ADD Resolvido NVARCHAR(10) NULL";
                using (var cmd = new SqlCommand(sqlAlterResolvido, conexao)) { cmd.ExecuteNonQuery(); }
            }
        }

        public static int AbrirChamado(string titulo, string solicitante, string prioridade, string categoria, string emailContato, string descricao, string nomeEmpresa, byte[] imagem)
        {
            CriarTabelaChamados(); // Garante que a tabela existe
            using (var conexao = GetConnection())
            {
                conexao.Open();

                // ATENÇÃO: Adicionei o campo "Imagem" no INSERT abaixo
                string sql = @"INSERT INTO Chamados 
                       (Titulo, Solicitante, Prioridade, Categoria, Descricao, Status, DataCriacao, NomeEmpresa, EmailContato, Imagem) 
                       VALUES 
                       (@Titulo, @Solicitante, @Prioridade, @Categoria, @Descricao, @Status, @DataCriacao, @NomeEmpresa, @EmailContato, @Imagem);
                       SELECT CAST(scope_identity() AS int);";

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
                    comando.Parameters.AddWithValue("@EmailContato", emailContato);

                    // Lógica para salvar a imagem (se houver) ou NULL
                    SqlParameter paramImagem = new SqlParameter("@Imagem", SqlDbType.VarBinary);
                    if (imagem != null && imagem.Length > 0)
                    {
                        paramImagem.Value = imagem;
                    }
                    else
                    {
                        paramImagem.Value = DBNull.Value;
                    }
                    comando.Parameters.Add(paramImagem);

                    object result = comando.ExecuteScalar();
                    return Convert.ToInt32(result);
                }
            }
        }

        public static void AtualizarChamadoCompleto(int idChamado, string titulo, string solicitante, string prioridade, string categoria, string email, string descricao, string quemAtuou)
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = @"UPDATE Chamados SET
                            Titulo = @Titulo,
                            Solicitante = @Solicitante,
                            Prioridade = @Prioridade,
                            Categoria = @Categoria,
                            EmailContato = @EmailContato,
                            Descricao = @Descricao,
                            AtribuidoA = @AtribuidoA
                       WHERE Id = @IdChamado";

                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@IdChamado", idChamado);
                    comando.Parameters.AddWithValue("@Titulo", titulo);
                    comando.Parameters.AddWithValue("@Solicitante", solicitante);
                    comando.Parameters.AddWithValue("@Prioridade", prioridade);
                    comando.Parameters.AddWithValue("@Categoria", categoria);
                    comando.Parameters.AddWithValue("@EmailContato", email);
                    comando.Parameters.AddWithValue("@Descricao", descricao);
                    comando.Parameters.AddWithValue("@AtribuidoA", quemAtuou);
                    comando.ExecuteNonQuery();
                }
            }
        }

        // Para Admin/Agente (Tabela 1)
        public static DataTable BuscarChamadosNovos()
        {
            CriarTabelaChamados();
            DataTable dataTable = new DataTable();
            try
            {
                using (var conexao = GetConnection())
                {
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

        // --- NOVO MÉTODO ---
        // Para a Tabela 1 (Minhas Solicitações) do Usuário
        public static DataTable BuscarMinhasSolicitacoes(string nomeSolicitante)
        {
            CriarTabelaChamados();
            DataTable dataTable = new DataTable();
            try
            {
                using (var conexao = GetConnection())
                {
                    string sql = @"SELECT * FROM Chamados 
                                   WHERE Solicitante = @NomeSolicitante 
                                   AND (Status != 'Encerrado' AND Status != 'Resolvido' AND Status != 'Fechado' AND Status != 'Cancelado')
                                   ORDER BY Id DESC";
                    using (var adapter = new SqlDataAdapter(sql, conexao))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@NomeSolicitante", nomeSolicitante);
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar 'Minhas Solicitações': " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }

        // --- NOVO MÉTODO ---
        // Para a Tabela 2 (Encerrados) do Usuário
        public static DataTable BuscarMeusEncerrados(string nomeSolicitante)
        {
            CriarTabelaChamados();
            DataTable dataTable = new DataTable();
            try
            {
                using (var conexao = GetConnection())
                {
                    string sql = @"SELECT * FROM Chamados 
                                   WHERE Solicitante = @NomeSolicitante 
                                   AND (Status = 'Encerrado' OR Status = 'Resolvido' OR Status = 'Fechado' OR Status = 'Cancelado')
                                   ORDER BY Id DESC";
                    using (var adapter = new SqlDataAdapter(sql, conexao))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@NomeSolicitante", nomeSolicitante);
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar 'Meus Encerrados': " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }

        // Para Admin/Agente (Tabela 2)
        public static DataTable BuscarChamadosAtribuidos(string nomeAgente = null)
        {
            CriarTabelaChamados();
            DataTable dataTable = new DataTable();
            string sql;
            var parametros = new List<SqlParameter>();

            if (string.IsNullOrEmpty(nomeAgente))
            {
                // Admin vê todos
                sql = @"SELECT * FROM Chamados 
                        WHERE AtribuidoA IS NOT NULL 
                        ORDER BY Id DESC";
            }
            else
            {
                // Agente vê apenas os dele
                sql = @"SELECT * FROM Chamados 
                        WHERE AtribuidoA = @NomeAgente 
                        ORDER BY Id DESC";
                parametros.Add(new SqlParameter("@NomeAgente", nomeAgente));
            }

            try
            {
                using (var conexao = GetConnection())
                {
                    using (var comando = new SqlCommand(sql, conexao))
                    {
                        if (parametros.Count > 0)
                        {
                            comando.Parameters.AddRange(parametros.ToArray());
                        }
                        using (var adapter = new SqlDataAdapter(comando))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar chamados atribuídos: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }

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

        // Sobrecarga mantida (embora não usada ativamente pelo fluxo principal do Admin)
        public static DataTable BuscarTodosOsChamados(string nomeAgente)
        {
            CriarTabelaChamados();
            DataTable dataTable = new DataTable();
            string sql;
            var parametros = new List<SqlParameter>();

            sql = @"SELECT * FROM Chamados 
                    WHERE AtribuidoA = @NomeAgente 
                    ORDER BY Id DESC";
            parametros.Add(new SqlParameter("@NomeAgente", nomeAgente));

            try
            {
                using (var conexao = GetConnection())
                {
                    using (var comando = new SqlCommand(sql, conexao))
                    {
                        comando.Parameters.AddRange(parametros.ToArray());
                        using (var adapter = new SqlDataAdapter(comando))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar 'Meus Chamados': " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                                ID = Convert.ToInt32(reader["Id"]),
                                Nome = reader["Nome"].ToString(),
                                Role = reader["Role"].ToString(),
                                NomeEmpresa = reader["NomeEmpresa"] == DBNull.Value ? "" : reader["NomeEmpresa"].ToString(),
                                Email = reader["Email"].ToString(),
                                Telefone = reader["Telefone"] == DBNull.Value ? "" : reader["Telefone"].ToString(),
                                DataCadastro = (DateTime)reader["DataCadastro"],
                                FotoPerfil = reader["FotoPerfil"] == DBNull.Value ? null : (byte[])reader["FotoPerfil"],
                                Login = reader["Login"] == DBNull.Value ? "" : reader["Login"].ToString()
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

        

        public static DataTable BuscarProfissionais()
        {
            CriarTabelaUsuarios();
            DataTable dataTable = new DataTable();
            try
            {
                using (var conexao = GetConnection())
                {
                    string sql = "SELECT Nome FROM Usuarios WHERE Role = 'admin' OR Role = 'agente'";
                    using (var adapter = new SqlDataAdapter(sql, conexao))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar profissionais: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }

        // Método para buscar TODOS os usuários para a lista
        public static DataTable BuscarTodosOsUsuarios()
        {
            CriarTabelaUsuarios(); // Garante que a tabela (e a coluna Status) exista
            DataTable dataTable = new DataTable();
            try
            {
                using (var conexao = GetConnection())
                {
                    // Note que estamos pegando o ID e o novo campo Status
                    string sql = @"SELECT Id, Nome, Email, Telefone, NomeEmpresa, Status 
                           FROM Usuarios 
                           ORDER BY Nome ASC";
                    using (var adapter = new SqlDataAdapter(sql, conexao))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar todos os usuários: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }

        // Conversor para a nova classe UsuarioListado
        public static List<UsuarioListado> ConverterDataTableParaListaDeUsuarios(DataTable dt)
        {
            List<UsuarioListado> listaUsuarios = new List<UsuarioListado>();
            if (dt == null || dt.Rows.Count == 0)
            {
                return listaUsuarios;
            }

            foreach (DataRow row in dt.Rows)
            {
                UsuarioListado u = new UsuarioListado
                {
                    ID = Convert.ToInt32(row["Id"]),
                    Nome = row["Nome"].ToString(),
                    Email = row["Email"].ToString(),
                    Telefone = row["Telefone"] == DBNull.Value ? "" : row["Telefone"].ToString(),
                    NomeEmpresa = row["NomeEmpresa"] == DBNull.Value ? "" : row["NomeEmpresa"].ToString(),
                    Status = row["Status"].ToString()
                };
                listaUsuarios.Add(u);
            }
            return listaUsuarios;
        }

        public static void AtualizarStatusUsuario(int idUsuario, string novoStatus)
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = "UPDATE Usuarios SET Status = @NovoStatus WHERE Id = @IdUsuario";
                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@NovoStatus", novoStatus);
                    comando.Parameters.AddWithValue("@IdUsuario", idUsuario);
                    comando.ExecuteNonQuery();
                }
            }
        }

        // --- Métodos de Filtro ---
        public static DataTable BuscarValoresUnicos(string coluna)
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (var conexao = GetConnection())
                {
                    string sql;
                    if (coluna == "Avaliacao")
                    {
                        sql = $"SELECT DISTINCT ISNULL(NULLIF({coluna}, ''), 'Sem Avaliação') AS {coluna} FROM Chamados";
                    }
                    else
                    {
                        sql = $"SELECT DISTINCT {coluna} FROM Chamados WHERE {coluna} IS NOT NULL AND {coluna} != ''";
                    }

                    using (var adapter = new SqlDataAdapter(sql, conexao))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao buscar valores para o filtro '{coluna}': " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }

        // Filtro do Admin/Agente
        public static DataTable BuscarChamadosAtribuidosFiltrados(
            string prioridade, string categoria, string solicitante,
            string status, string empresa, string quemAtuou, DateTime? data)
        {
            DataTable dataTable = new DataTable();
            string sql = "SELECT * FROM Chamados WHERE AtribuidoA IS NOT NULL";
            var parametros = new List<SqlParameter>();

            if (!string.IsNullOrEmpty(prioridade))
            {
                sql += " AND Prioridade = @Prioridade";
                parametros.Add(new SqlParameter("@Prioridade", prioridade));
            }
            if (!string.IsNullOrEmpty(categoria))
            {
                sql += " AND Categoria = @Categoria";
                parametros.Add(new SqlParameter("@Categoria", categoria));
            }
            if (!string.IsNullOrEmpty(solicitante))
            {
                sql += " AND Solicitante = @Solicitante";
                parametros.Add(new SqlParameter("@Solicitante", solicitante));
            }
            if (!string.IsNullOrEmpty(status))
            {
                sql += " AND Status = @Status";
                parametros.Add(new SqlParameter("@Status", status));
            }
            if (!string.IsNullOrEmpty(empresa))
            {
                sql += " AND NomeEmpresa = @NomeEmpresa";
                parametros.Add(new SqlParameter("@NomeEmpresa", empresa));
            }
            if (!string.IsNullOrEmpty(quemAtuou))
            {
                sql += " AND AtribuidoA = @AtribuidoA";
                parametros.Add(new SqlParameter("@AtribuidoA", quemAtuou));
            }
            if (data.HasValue)
            {
                sql += " AND CONVERT(date, DataCriacao) = CONVERT(date, @Data)";
                parametros.Add(new SqlParameter("@Data", data.Value.Date));
            }

            sql += " ORDER BY Id DESC";

            try
            {
                using (var conexao = GetConnection())
                {
                    using (var comando = new SqlCommand(sql, conexao))
                    {
                        comando.Parameters.AddRange(parametros.ToArray());
                        using (var adapter = new SqlDataAdapter(comando))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao aplicar os filtros: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }

        // --- [NOVO MÉTODO] ---
        // Filtro do Usuário (Encerrados)
        public static DataTable BuscarChamadosEncerradosFiltrados(
    string nomeSolicitante, string prioridade, string categoria,
    string quemAtuou, string avaliacao, DateTime? data)
        {
            // Garante que a tabela existe (segurança)
            CriarTabelaChamados();

            DataTable dataTable = new DataTable();

            // 1. Query Base: Filtra pelo solicitante E pelos status de encerramento
            string sql = @"SELECT * FROM Chamados 
                   WHERE Solicitante = @Solicitante 
                   AND (Status = 'Fechado' OR Status = 'Resolvido' OR Status = 'Cancelado' OR Status = 'Encerrado')";

            var parametros = new List<SqlParameter>();
            parametros.Add(new SqlParameter("@Solicitante", nomeSolicitante));

            // 2. Filtros Dinâmicos (Só adiciona se o usuário preencheu)
            if (!string.IsNullOrEmpty(prioridade))
            {
                sql += " AND Prioridade = @Prioridade";
                parametros.Add(new SqlParameter("@Prioridade", prioridade));
            }
            if (!string.IsNullOrEmpty(categoria))
            {
                sql += " AND Categoria = @Categoria";
                parametros.Add(new SqlParameter("@Categoria", categoria));
            }
            if (!string.IsNullOrEmpty(quemAtuou))
            {
                sql += " AND AtribuidoA = @AtribuidoA";
                parametros.Add(new SqlParameter("@AtribuidoA", quemAtuou));
            }

            // 3. Lógica Especial da Avaliação
            if (!string.IsNullOrEmpty(avaliacao))
            {
                if (avaliacao == "Sem Avaliação" || avaliacao == "-")
                {
                    // Busca quem não tem avaliação (Nulo, vazio ou traço)
                    sql += " AND (Avaliacao IS NULL OR Avaliacao = '-' OR Avaliacao = '')";
                }
                else
                {
                    // Busca pela nota específica (ex: "Ótimo")
                    sql += " AND Avaliacao = @Avaliacao";
                    parametros.Add(new SqlParameter("@Avaliacao", avaliacao));
                }
            }

            // 4. Lógica da Data (Ignorando as horas)
            if (data.HasValue)
            {
                // O comando CONVERT(date, ...) faz o SQL olhar apenas para o dia/mês/ano
                sql += " AND CONVERT(date, DataCriacao) = CONVERT(date, @Data)";
                parametros.Add(new SqlParameter("@Data", data.Value.Date));
            }

            // 5. Ordenação (Mais recentes primeiro)
            sql += " ORDER BY Id DESC";

            try
            {
                using (var conexao = GetConnection())
                {
                    using (var comando = new SqlCommand(sql, conexao))
                    {
                        // Adiciona todos os parâmetros acumulados na lista
                        comando.Parameters.AddRange(parametros.ToArray());

                        using (var adapter = new SqlDataAdapter(comando))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao aplicar os filtros de usuário: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dataTable;
        }
        public static DataTable BuscarMensagens(int idChamado)
        {
            CriarTabelaMensagens(); // Garante que a tabela exista
            DataTable dataTable = new DataTable();
            try
            {
                using (var conexao = GetConnection())
                {
                    // Pega as mais novas primeiro
                    string sql = "SELECT * FROM Mensagens WHERE IdChamado = @IdChamado ORDER BY DataEnvio ASC";
                    using (var adapter = new SqlDataAdapter(sql, conexao))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@IdChamado", idChamado);
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar mensagens: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }

        // ### INÍCIO DO CÓDIGO ADICIONADO ###

        public static void CriarTabelaMensagens()
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Mensagens' AND xtype='U')
                CREATE TABLE Mensagens (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    IdChamado INT NOT NULL,
                    AutorNome NVARCHAR(100),
                    Texto NVARCHAR(MAX),
                    DataEnvio DATETIME NOT NULL,
                    AutorRole NVARCHAR(50) NULL, 
                    FOREIGN KEY (IdChamado) REFERENCES Chamados(Id)
                );";

                // Script para adicionar a nova coluna se a tabela já existir
                string sqlAlter = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Mensagens' AND COLUMN_NAME = 'AutorRole') ALTER TABLE Mensagens ADD AutorRole NVARCHAR(50) NULL";

                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.ExecuteNonQuery();
                }
                using (var comandoAlter = new SqlCommand(sqlAlter, conexao))
                {
                    comandoAlter.ExecuteNonQuery();
                }
            }
        }

        // ATUALIZADO: Agora aceita 'autorRole'
        public static int SalvarMensagem(int idChamado, string autor, string texto, string autorRole)
        {
            CriarTabelaMensagens();

            using (var conexao = GetConnection())
            {
                conexao.Open();
                // Modificado para retornar o ID recém-criado
                string sql = @"INSERT INTO Mensagens (IdChamado, AutorNome, Texto, DataEnvio, AutorRole) 
                               VALUES (@IdChamado, @AutorNome, @Texto, @DataEnvio, @AutorRole);
                               SELECT SCOPE_IDENTITY();"; // Pega o último ID inserido
                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@IdChamado", idChamado);
                    comando.Parameters.AddWithValue("@AutorNome", autor);
                    comando.Parameters.AddWithValue("@Texto", texto);
                    comando.Parameters.AddWithValue("@DataEnvio", DateTime.Now);
                    comando.Parameters.AddWithValue("@AutorRole", autorRole);

                    // Executa e pega o ID retornado
                    object result = comando.ExecuteScalar();
                    return Convert.ToInt32(result);
                }
            }
        }

        // ### NOVO MÉTODO (Para o botão Encerrar) ###
        public static void AtualizarStatusChamado(int idChamado, string novoStatus)
        {
            // Este método é mais simples que o 'AtribuirChamado'
            // porque ele só muda o status, mais nada.
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = "UPDATE Chamados SET Status = @NovoStatus WHERE Id = @IdChamado";
                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@NovoStatus", novoStatus);
                    comando.Parameters.AddWithValue("@IdChamado", idChamado);
                    comando.ExecuteNonQuery();
                }
            }
        }

        // ### NOVO MÉTODO (Para o botão Cancelar) ###
        public static void DeletarChamado(int idChamado)
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();

                // IMPORTANTE: 1. Apagar as mensagens filhas PRIMEIRO
                // (Se não fizermos isso, o SQL dará um erro de chave estrangeira)
                string sqlMensagens = "DELETE FROM Mensagens WHERE IdChamado = @IdChamado";
                using (var comandoMsg = new SqlCommand(sqlMensagens, conexao))
                {
                    comandoMsg.Parameters.AddWithValue("@IdChamado", idChamado);
                    comandoMsg.ExecuteNonQuery();
                }

                // 2. Apagar o chamado pai DEPOIS
                string sqlChamado = "DELETE FROM Chamados WHERE Id = @IdChamado";
                using (var comandoChamado = new SqlCommand(sqlChamado, conexao))
                {
                    comandoChamado.Parameters.AddWithValue("@IdChamado", idChamado);
                    comandoChamado.ExecuteNonQuery();
                }
            }
        }
        public static void CriarTabelaAnexos()
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Anexos' AND xtype='U')
                CREATE TABLE Anexos (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    IdMensagem INT NOT NULL,
                    NomeArquivo NVARCHAR(255),
                    DadosArquivo VARBINARY(MAX),
                    FOREIGN KEY (IdMensagem) REFERENCES Mensagens(Id)
                );";
                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.ExecuteNonQuery();
                }
            }
        }
        public static void SalvarAnexo(int idMensagem, string nomeArquivo, byte[] dadosArquivo)
        {
            CriarTabelaAnexos(); // Garante que a tabela exista
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = @"INSERT INTO Anexos (IdMensagem, NomeArquivo, DadosArquivo) 
                               VALUES (@IdMensagem, @NomeArquivo, @DadosArquivo)";
                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@IdMensagem", idMensagem);
                    comando.Parameters.AddWithValue("@NomeArquivo", nomeArquivo);
                    comando.Parameters.AddWithValue("@DadosArquivo", dadosArquivo);
                    comando.ExecuteNonQuery();
                }
            }
        }
        public class Notificacao
        {
            public int Id { get; set; }
            public int UsuarioIdPara { get; set; } // O ID do usuário que VAI VER a notificação
            public string Mensagem { get; set; }
            public bool Lida { get; set; }
            public DateTime DataCriacao { get; set; }
            public int? IdChamado { get; set; } // (Opcional) Para onde o clique vai levar
        }


        public static void CriarTabelaNotificacoes()
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Notificacoes' AND xtype='U')
                CREATE TABLE Notificacoes (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    UsuarioIdPara INT NOT NULL,
                    Mensagem NVARCHAR(500) NOT NULL,
                    Lida BIT NOT NULL DEFAULT 0,
                    DataCriacao DATETIME NOT NULL DEFAULT GETDATE(),
                    IdChamado INT NULL,
                    FOREIGN KEY (UsuarioIdPara) REFERENCES Usuarios(Id) ON DELETE CASCADE,
                    FOREIGN KEY (IdChamado) REFERENCES Chamados(Id) ON DELETE CASCADE
                );";
                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// 2. Insere uma nova notificação no banco
        /// </summary>
        public static void CriarNotificacao(int usuarioIdPara, string mensagem, int? idChamado)
        {
            // Garante que a tabela exista
            CriarTabelaNotificacoes();

            using (var conexao = GetConnection())
            {
                conexao.Open();

                // 1. LÓGICA DE AGRUPAMENTO (O PULO DO GATO)
                // Verificamos se já existe uma notificação NÃO LIDA (Lida=0) para este mesmo usuário e chamado.
                string sqlCheck = "SELECT Id FROM Notificacoes WHERE UsuarioIdPara = @UsuarioIdPara AND IdChamado = @IdChamado AND Lida = 0";

                int idExistente = -1;

                // Só faz sentido agrupar se tiver um ID de chamado vinculado
                if (idChamado != null)
                {
                    using (var cmdCheck = new SqlCommand(sqlCheck, conexao))
                    {
                        cmdCheck.Parameters.AddWithValue("@UsuarioIdPara", usuarioIdPara);
                        cmdCheck.Parameters.AddWithValue("@IdChamado", idChamado);

                        object result = cmdCheck.ExecuteScalar();
                        if (result != null)
                        {
                            idExistente = Convert.ToInt32(result);
                        }
                    }
                }

                if (idExistente != -1)
                {
                    // 2. CENÁRIO A: JÁ EXISTE UMA NOTIFICAÇÃO PENDENTE
                    // Em vez de criar outra, nós ATUALIZAMOS a existente (mudamos o texto e a data para 'Agora')
                    // Assim ela sobe para o topo da lista e substitui a antiga.
                    string sqlUpdate = "UPDATE Notificacoes SET Mensagem = @Mensagem, DataCriacao = @DataCriacao WHERE Id = @Id";
                    using (var cmdUpdate = new SqlCommand(sqlUpdate, conexao))
                    {
                        cmdUpdate.Parameters.AddWithValue("@Mensagem", mensagem);
                        cmdUpdate.Parameters.AddWithValue("@DataCriacao", DateTime.Now);
                        cmdUpdate.Parameters.AddWithValue("@Id", idExistente);
                        cmdUpdate.ExecuteNonQuery();
                    }
                }
                else
                {
                    // 3. CENÁRIO B: NÃO EXISTE PENDÊNCIA (Ou é uma notificação sem chamado vinculado)
                    // Cria uma nova normalmente.
                    string sqlInsert = @"INSERT INTO Notificacoes (UsuarioIdPara, Mensagem, Lida, DataCriacao, IdChamado) 
                               VALUES (@UsuarioIdPara, @Mensagem, 0, @DataCriacao, @IdChamado)";
                    using (var cmdInsert = new SqlCommand(sqlInsert, conexao))
                    {
                        cmdInsert.Parameters.AddWithValue("@UsuarioIdPara", usuarioIdPara);
                        cmdInsert.Parameters.AddWithValue("@Mensagem", mensagem);
                        cmdInsert.Parameters.AddWithValue("@DataCriacao", DateTime.Now);
                        cmdInsert.Parameters.AddWithValue("@IdChamado", (object)idChamado ?? DBNull.Value);
                        cmdInsert.ExecuteNonQuery();
                    }
                }
            }
        }

        /// <summary>
        /// 3. Busca as notificações AINDA NÃO LIDAS de um usuário
        /// </summary>
        public static DataTable BuscarNotificacoesNaoLidas(int usuarioIdPara)
        {
            CriarTabelaNotificacoes(); // Garante que a tabela exista
            DataTable dataTable = new DataTable();
            try
            {
                using (var conexao = GetConnection())
                {
                    // Pega as mais novas primeiro
                    string sql = "SELECT * FROM Notificacoes WHERE UsuarioIdPara = @UsuarioIdPara AND Lida = 0 ORDER BY DataCriacao DESC";
                    using (var adapter = new SqlDataAdapter(sql, conexao))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@UsuarioIdPara", usuarioIdPara);
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar notificações: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }

        /// <summary>
        /// 4. Marca todas as notificações de um usuário como 'Lidas'
        /// </summary>
        public static void MarcarNotificacoesComoLidas(int usuarioIdPara)
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();
                // Atualiza apenas as que ainda não foram lidas
                string sql = "UPDATE Notificacoes SET Lida = 1 WHERE UsuarioIdPara = @UsuarioIdPara AND Lida = 0";
                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@UsuarioIdPara", usuarioIdPara);
                    comando.ExecuteNonQuery();
                }
            }
        }
        /// <summary>
        /// Busca o ID de um usuário com base no seu nome completo.
        /// </summary>
        public static int BuscarIdUsuarioPorNome(string nome)
        {
            try
            {
                using (var conexao = GetConnection())
                {
                    conexao.Open();
                    string sql = "SELECT Id FROM Usuarios WHERE Nome = @Nome";
                    using (var comando = new SqlCommand(sql, conexao))
                    {
                        comando.Parameters.AddWithValue("@Nome", nome);
                        object result = comando.ExecuteScalar();
                        if (result != null)
                        {
                            return Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch { /* Ignora erro */ }
            return -1; // Retorna -1 se não encontrar
        }

        /// <summary>
        /// Busca uma lista de IDs de todos os Admins e Agentes.
        /// </summary>
        public static List<int> BuscarIdsDeProfissionais() // (Admins e Agentes)
        {
            List<int> ids = new List<int>();
            try
            {
                using (var conexao = GetConnection())
                {
                    conexao.Open();
                    string sql = "SELECT Id FROM Usuarios WHERE Role = 'admin' OR Role = 'adm' OR Role = 'agente'";
                    using (var comando = new SqlCommand(sql, conexao))
                    {
                        using (var reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ids.Add(Convert.ToInt32(reader["Id"]));
                            }
                        }
                    }
                }
            }
            catch { /* Ignora erro */ }
            return ids;
        }
        /// <summary>
        /// Busca TODAS as notificações de um usuário (lidas e não lidas)
        /// </summary>
        public static DataTable BuscarTodasNotificacoes(int usuarioIdPara)
        {
            {
                CriarTabelaNotificacoes();
                DataTable dataTable = new DataTable();
                using (var conexao = GetConnection())
                {
                    conexao.Open();

                    // --- CORREÇÃO AQUI: Removemos qualquer "AND Lida = 0" ---
                    // Queremos ver o histórico completo, ordenado por data
                    string sql = "SELECT * FROM Notificacoes WHERE UsuarioIdPara = @UsuarioIdPara ORDER BY DataCriacao DESC";

                    using (var adapter = new SqlDataAdapter(sql, conexao))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@UsuarioIdPara", usuarioIdPara);
                        adapter.Fill(dataTable);
                    }
                }
                return dataTable;
            }
        }

        public static List<Chamado> ConverterDataTableParaLista(DataTable dt)
        {
            List<Chamado> listaChamados = new List<Chamado>();

            if (dt == null || dt.Rows.Count == 0)
                return listaChamados;

            foreach (DataRow row in dt.Rows)
            {
                Chamado c = new Chamado
                {
                    ID = Convert.ToInt32(row["Id"]),
                    Titulo = row["Titulo"].ToString(),
                    Descricao = row["Descricao"].ToString(),
                    Prioridade = row["Prioridade"].ToString(),
                    Categoria = row["Categoria"].ToString(),
                    Status = row["Status"].ToString(),
                    Data = Convert.ToDateTime(row["DataCriacao"]),
                    NomeEmpresa = row["NomeEmpresa"].ToString(),
                    Solicitante = row["Solicitante"].ToString(),
                    AtribuidoA = row["AtribuidoA"] != DBNull.Value ? row["AtribuidoA"].ToString() : "Não Atribuído",

                    // --- DADOS DE FEEDBACK ---
                    Avaliacao = row.Table.Columns.Contains("Avaliacao") && row["Avaliacao"] != DBNull.Value ? row["Avaliacao"].ToString() : "",
                    Resolvido = row.Table.Columns.Contains("Resolvido") && row["Resolvido"] != DBNull.Value ? row["Resolvido"].ToString() : "",
                    ComentarioFeedback = row.Table.Columns.Contains("ComentarioFeedback") && row["ComentarioFeedback"] != DBNull.Value ? row["ComentarioFeedback"].ToString() : "",

                    EmailContato = row.Table.Columns.Contains("EmailContato") && row["EmailContato"] != DBNull.Value ? row["EmailContato"].ToString() : ""
                };

                if (row.Table.Columns.Contains("Imagem") && row["Imagem"] != DBNull.Value)
                {
                    c.Imagem = (byte[])row["Imagem"];
                }

                if (row.Table.Columns.Contains("DataCancelamento") && row["DataCancelamento"] != DBNull.Value)
                {
                    c.DataCancelamento = Convert.ToDateTime(row["DataCancelamento"]);
                }

                listaChamados.Add(c);
            }
            return listaChamados;
        }

        public static DataTable BuscarAnexosPorMensagem(int idMensagem)
        {
            // Garante que a tabela existe
            CriarTabelaAnexos();

            DataTable dataTable = new DataTable();
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = "SELECT NomeArquivo, DadosArquivo FROM Anexos WHERE IdMensagem = @IdMensagem";
                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@IdMensagem", idMensagem);
                    using (var adapter = new SqlDataAdapter(comando))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            return dataTable;
        }
        // Em Database.cs

        public static Chamado BuscarChamadoPorId(int id)
        {
            // Reutiliza a estrutura que já existe
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = "SELECT * FROM Chamados WHERE Id = @Id";

                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@Id", id);

                    DataTable dt = new DataTable();
                    using (var adapter = new SqlDataAdapter(comando))
                    {
                        adapter.Fill(dt);
                    }

                    // Se encontrou, converte usando seu método existente
                    var lista = ConverterDataTableParaLista(dt);
                    if (lista.Count > 0)
                    {
                        return lista[0]; // Retorna o primeiro (e único) chamado encontrado
                    }
                }
            }
            return null; // Retorna nulo se não achar nada
        }
        // Marca como excluído (Soft Delete)
        public static void CancelarChamadoSuave(int idChamado)
        {
            // 1. PRIMEIRO: Garante que a coluna existe
            CriarTabelaChamados();

            // 2. DEPOIS: Executa o Update
            using (var conexao = GetConnection())
            {
                conexao.Open();
                string sql = "UPDATE Chamados SET Status = 'Excluido', DataCancelamento = @Data WHERE Id = @Id";
                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@Data", DateTime.Now);
                    comando.Parameters.AddWithValue("@Id", idChamado);
                    comando.ExecuteNonQuery();
                }
            }
        }

        // Restaura o chamado
        public static void RestaurarChamado(int idChamado)
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();
                // Volta para Aberto e limpa a data de cancelamento
                string sql = "UPDATE Chamados SET Status = 'Aberto', DataCancelamento = NULL WHERE Id = @Id";
                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@Id", idChamado);
                    comando.ExecuteNonQuery();
                }
            }
        }

        // (Opcional) Exclusão Definitiva - se passar os 10 min e você quiser limpar do banco
        public static void ExcluirDefinitivamente(int idChamado)
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();
                // Apaga mensagens primeiro (FK)
                using (var cmdMsg = new SqlCommand("DELETE FROM Mensagens WHERE IdChamado = @Id", conexao))
                {
                    cmdMsg.Parameters.AddWithValue("@Id", idChamado);
                    cmdMsg.ExecuteNonQuery();
                }
                // Apaga o chamado
                using (var cmdChamado = new SqlCommand("DELETE FROM Chamados WHERE Id = @Id", conexao))
                {
                    cmdChamado.Parameters.AddWithValue("@Id", idChamado);
                    cmdChamado.ExecuteNonQuery();
                }
            }
        }
        // Em Database.cs

        public static void AtribuirEEditarChamado(int idChamado, string nomeAgente, string novoStatus, string titulo, string solicitante, string descricao)
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();

                // Atualiza Agente, Status E TAMBÉM Título, Solicitante e Descrição
                string sql = @"UPDATE Chamados 
                       SET AtribuidoA = @NomeAgente, 
                           Status = @NovoStatus,
                           Titulo = @Titulo,
                           Solicitante = @Solicitante,
                           Descricao = @Descricao
                       WHERE Id = @IdChamado";

                using (var comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@NomeAgente", nomeAgente);
                    comando.Parameters.AddWithValue("@NovoStatus", novoStatus);
                    comando.Parameters.AddWithValue("@Titulo", titulo);
                    comando.Parameters.AddWithValue("@Solicitante", solicitante);
                    comando.Parameters.AddWithValue("@Descricao", descricao);
                    comando.Parameters.AddWithValue("@IdChamado", idChamado);

                    comando.ExecuteNonQuery();
                }
            }
        }
        public static void LiberarChamado(int idChamado, string nomeAgente, string motivo)
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();

                // 1. Atualiza o chamado (Remove agente e volta para Aberto)
                string sqlUpdate = "UPDATE Chamados SET AtribuidoA = NULL, Status = 'Aberto' WHERE Id = @Id";
                using (var cmdUpdate = new SqlCommand(sqlUpdate, conexao))
                {
                    cmdUpdate.Parameters.AddWithValue("@Id", idChamado);
                    cmdUpdate.ExecuteNonQuery();
                }

                // 2. Registra no histórico do chat (Log do Sistema)
                string textoLog = $"--- CHAMADO LIBERADO ---\nDevolvido por: {nomeAgente}\nMotivo: {motivo}";
                // Chama seu método existente de salvar mensagem
                SalvarMensagem(idChamado, "SISTEMA", textoLog, "Sistema");

                // --- 3. NOVA PARTE: NOTIFICAR TODOS OS ADMINS ---

                // A) Busca a lista de IDs de quem é Admin
                List<int> idsAdmins = new List<int>();
                string sqlAdmins = "SELECT Id FROM Usuarios WHERE Role = 'admin' OR Role = 'adm'";

                using (var cmdAdmins = new SqlCommand(sqlAdmins, conexao))
                {
                    using (var reader = cmdAdmins.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            idsAdmins.Add(reader.GetInt32(0));
                        }
                    }
                }

                // B) Cria a notificação para cada Admin encontrado
                // Mensagem: "O Agente X liberou o chamado #123. Motivo: ..."
                string textoNotificacao = $"O Agente {nomeAgente} liberou o chamado #{idChamado}. Motivo: {motivo}";

                foreach (int idAdmin in idsAdmins)
                {
                    // Evita notificar o próprio agente se ele também for admin (opcional)
                    // Mas geralmente o Admin quer saber de tudo, então mandamos pra todos.
                    CriarNotificacao(idAdmin, textoNotificacao, idChamado);
                }
            }
        }
        public static void SalvarFeedback(int idChamado, string avaliacao, string resolvido, string comentario, string nomeUsuario)
        {
            using (var conexao = GetConnection())
            {
                conexao.Open();

                // 1. Salva o feedback no chamado
                string sql = "UPDATE Chamados SET Avaliacao = @Avaliacao, Resolvido = @Resolvido, ComentarioFeedback = @Comentario WHERE Id = @Id";
                using (var cmd = new SqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@Avaliacao", avaliacao); // Ex: "5 Estrelas"
                    cmd.Parameters.AddWithValue("@Resolvido", resolvido); // Ex: "Sim"
                    cmd.Parameters.AddWithValue("@Comentario", comentario);
                    cmd.Parameters.AddWithValue("@Id", idChamado);
                    cmd.ExecuteNonQuery();
                }

                // 2. Descobre quem é o Agente desse chamado para notificar
                string nomeAgente = "";
                using (var cmdBusca = new SqlCommand("SELECT AtribuidoA FROM Chamados WHERE Id = @Id", conexao))
                {
                    cmdBusca.Parameters.AddWithValue("@Id", idChamado);
                    object result = cmdBusca.ExecuteScalar();
                    if (result != DBNull.Value) nomeAgente = result.ToString();
                }

                // 3. Notifica o AGENTE (se existir)
                if (!string.IsNullOrEmpty(nomeAgente) && nomeAgente != "Não Atribuído")
                {
                    int idAgente = BuscarIdUsuarioPorNome(nomeAgente);
                    if (idAgente > 0)
                    {
                        CriarNotificacao(idAgente, $"O usuário {nomeUsuario} avaliou o chamado #{idChamado}: {avaliacao} - {resolvido}", idChamado);
                    }
                }

                // 4. Notifica TODOS OS ADMINS
                List<int> admins = BuscarIdsDeProfissionais(); // Seu método que busca admins
                foreach (int idAdmin in admins)
                {
                    // Evita notificar o agente duas vezes se ele for admin
                    int idAgente = BuscarIdUsuarioPorNome(nomeAgente);
                    if (idAdmin != idAgente)
                    {
                        CriarNotificacao(idAdmin, $"Novo Feedback no chamado #{idChamado} (Nota: {avaliacao}).", idChamado);
                    }
                }
            }
        }

    }
}