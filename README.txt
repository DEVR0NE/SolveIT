## README - Configuração do Banco de Dados SolveIT

Professor Eder, para rodar o projeto SolveIT, é necessário executar os scripts SQL abaixo no SQL Server Management Studio (SSMS).

Estes scripts irão:
1. Adicionar a coluna 'Status' na tabela 'Usuarios' (que é criada automaticamente pelo C#).
2. Criar as tabelas 'Mensagens' e 'Anexos' (necessárias para o chat).

**Instruções:**
1. Crie um banco de dados chamado `SolveIT`.
2. Rode a aplicação C# uma vez (ela criará as tabelas 'Usuarios' e 'Chamados').
3. No SSMS, abra uma "Nova Consulta" no banco `SolveIT` e execute os 3 scripts abaixo.

Obrigado!

---------------------------------------------------------------------

### Scripts SQL para Executar:


-- Script 1: Adiciona a coluna 'Status' (para ativar/desativar usuários)

ALTER TABLE Usuarios
ADD Status NVARCHAR(10) NOT NULL DEFAULT 'Ativo';
GO



-- Script 2: Cria a tabela 'Mensagens' (para o chat da IA e do usuário)
-- (Adicionada a coluna 'AutorRole' que é usada no código C#)

CREATE TABLE Mensagens (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    IdChamado INT NOT NULL,
    AutorNome NVARCHAR(100),
    Texto NVARCHAR(MAX),
    DataEnvio DATETIME NOT NULL,
    AutorRole NVARCHAR(50) NULL, 
    FOREIGN KEY (IdChamado) REFERENCES Chamados(Id)
);
GO



-- Script 3: Cria a tabela 'Anexos' (para os anexos do chat)

CREATE TABLE Anexos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    IdMensagem INT NOT NULL,
    NomeArquivo NVARCHAR(255),
    DadosArquivo VARBINARY(MAX),
    FOREIGN KEY (IdMensagem) REFERENCES Mensagens(Id)
);
GO