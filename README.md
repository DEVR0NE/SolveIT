# SolveIT — Sistema de Help Desk

Sistema de gestão de chamados técnicos desenvolvido em **C# (.NET / Visual Studio 2022)** com **SQL Server**, focado em usabilidade (UX), triagem de tickets e apoio ao atendimento ao usuário.

## ✨ Funcionalidades
- **Gestão de usuários** com controle de status (`Ativo` / `Inativo`).
- **Abertura e acompanhamento de chamados** com categorização e triagem.
- **Chat de apoio com IA (Gemini)** integrado para dúvidas rápidas antes da abertura do chamado.
- **Suporte a mensagens e anexos** no histórico do atendimento.
- **Interface front-end** com foco em experiência do usuário (UX) e *tooltips* informativos.

## 🛠️ Tecnologias Utilizadas
- **Linguagem / IDE:** C# (Visual Studio 2022)
- **Banco de Dados:** SQL Server (SSMS)
- **IA:** Integração com Gemini

## 📸 Capturas de Tela
> *(Adicione aqui 2 ou 3 prints das telas principais do sistema — ex.: tela de login, painel de chamados e chat)*

## ⚙️ Configuração do Banco de Dados

1. Crie um banco de dados chamado `SolveIT` no **SQL Server Management Studio (SSMS)**.
2. Execute a aplicação C# uma vez (ela criará automaticamente as tabelas `Usuarios` e `Chamados`).
3. No SSMS, abra uma **Nova Consulta** no banco `SolveIT` e execute os 3 scripts abaixo:

```sql
-- Script 1: Adiciona a coluna 'Status' (para ativar/desativar usuários)
ALTER TABLE Usuarios
ADD Status NVARCHAR(10) NOT NULL DEFAULT 'Ativo';
GO

-- Script 2: Cria a tabela 'Mensagens' (para o chat da IA e do usuário)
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

