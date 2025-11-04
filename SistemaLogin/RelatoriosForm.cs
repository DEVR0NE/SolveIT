using SistemaLogin.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;


namespace SistemaLogin
{
    public partial class RelatoriosForm : Form
    {
        public RelatoriosForm()
        {
            InitializeComponent();
        }

        private void RelatoriosForm_Load(object sender, EventArgs e)
        {
            {
                // 1. BUSCA E CONVERTE OS DADOS DO BANCO
                DataTable todosChamadosDT = Database.BuscarTodosOsChamados();

                // [CORREÇÃO CS0029] Trocamos 'List<Chamado>' por 'var' 
                // para o C# identificar a classe do namespace 'SistemaLogin.Data'
                var todosOsChamados = Database.ConverterDataTableParaLista(todosChamadosDT);

                // 2. CALCULA AS CONTAGENS USANDO LINQ
                int abertos = todosOsChamados.Count(c => c.Status != null && c.Status.Trim().ToLower() == "aberto");
                int emAndamento = todosOsChamados.Count(c => c.Status != null && c.Status.Trim().ToLower() == "em andamento");
                int reabertos = todosOsChamados.Count(c => c.Status != null && c.Status.Trim().ToLower() == "reaberto");
                int encerrados = todosOsChamados.Count(c => c.Status != null && c.Status.Trim().ToLower() == "encerrado");

                // 3. ATUALIZA OS LABELS DE RESUMO 
                // (O designer deste form DEVE ter estes labels)
                lblTotalAbertos.Text = abertos.ToString();
                lblTotalEmAndamento.Text = emAndamento.ToString();
                lblTotalReabertos.Text = reabertos.ToString();
                lblTotalEncerrados.Text = encerrados.ToString();

                // 4. CRIAR O GRÁFICO DE PIZZA (RESUMO DE STATUS)
                string nomeSeriePizza = "Status";
                chtResumoStatus.Series.Clear();
                chtResumoStatus.Series.Add(nomeSeriePizza);
                chtResumoStatus.Series[nomeSeriePizza].ChartType = SeriesChartType.Pie;

                if (abertos > 0) chtResumoStatus.Series[nomeSeriePizza].Points.AddXY("Aberto", abertos);
                if (emAndamento > 0) chtResumoStatus.Series[nomeSeriePizza].Points.AddXY("Em Andamento", emAndamento);
                if (reabertos > 0) chtResumoStatus.Series[nomeSeriePizza].Points.AddXY("Reaberto", reabertos);
                if (encerrados > 0) chtResumoStatus.Series[nomeSeriePizza].Points.AddXY("Encerrado", encerrados);

                // 5. CRIAR O GRÁFICO DE LINHAS (CHAMADOS POR MÊS)
                string nomeSerieLinha = "Chamados";
                chtChamadosPorMes.Series.Clear();
                chtChamadosPorMes.Series.Add(nomeSerieLinha);
                chtChamadosPorMes.Series[nomeSerieLinha].ChartType = SeriesChartType.Line;

                var chamadosPorMes = todosOsChamados
                    .Where(c => c.Data != DateTime.MinValue)
                    .GroupBy(c => c.Data.ToString("MMM/yy"))
                    .OrderBy(g => g.Min(c => c.Data))
                    .Select(g => new { Mes = g.Key, Contagem = g.Count() })
                    .ToList();

                foreach (var item in chamadosPorMes)
                {
                    chtChamadosPorMes.Series[nomeSerieLinha].Points.AddXY(item.Mes, item.Contagem);
                }
            }
        }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        // [CORREÇÃO] Removido o 'label5_Click' e 'panel1_Paint' 
        // que estavam aqui por causa do 'merge' errado.
    }
}