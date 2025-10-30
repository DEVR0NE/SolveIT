using System;

namespace SistemaLogin
{
    // Estrutura de dados para um chamado
    public class Chamado
    {
        public int ID { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string Prioridade { get; set; }
        public string Categoria { get; set; }
        public string Status { get; set; }
        public DateTime Data { get; set; }
        public string NomeEmpresa { get; set; } // O nome exato da coluna no SQL
        public string Solicitante { get; set; }
        public string AtribuidoA { get; set; }
    }
}