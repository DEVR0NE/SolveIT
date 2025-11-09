using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLogin
{
    internal class Chamados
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
}
