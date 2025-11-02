namespace SistemaLogin
{
    partial class RelatoriosForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTotalEncerrados = new System.Windows.Forms.Label();
            this.lblTotalReabertos = new System.Windows.Forms.Label();
            this.lblTotalEmAndamento = new System.Windows.Forms.Label();
            this.lblTotalAbertos = new System.Windows.Forms.Label();
            this.chtResumoStatus = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chtChamadosPorMes = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblEncerrados = new System.Windows.Forms.Label();
            this.lblReabertos = new System.Windows.Forms.Label();
            this.lblEmAndamento = new System.Windows.Forms.Label();
            this.lblAbertos = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chtResumoStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chtChamadosPorMes)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblTotalEncerrados);
            this.panel1.Controls.Add(this.lblTotalReabertos);
            this.panel1.Controls.Add(this.lblTotalEmAndamento);
            this.panel1.Controls.Add(this.lblTotalAbertos);
            this.panel1.Controls.Add(this.chtResumoStatus);
            this.panel1.Controls.Add(this.chtChamadosPorMes);
            this.panel1.Controls.Add(this.lblEncerrados);
            this.panel1.Controls.Add(this.lblReabertos);
            this.panel1.Controls.Add(this.lblEmAndamento);
            this.panel1.Controls.Add(this.lblAbertos);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1587, 620);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // lblTotalEncerrados
            // 
            this.lblTotalEncerrados.AutoSize = true;
            this.lblTotalEncerrados.Location = new System.Drawing.Point(513, 65);
            this.lblTotalEncerrados.Name = "lblTotalEncerrados";
            this.lblTotalEncerrados.Size = new System.Drawing.Size(14, 16);
            this.lblTotalEncerrados.TabIndex = 9;
            this.lblTotalEncerrados.Text = "0";
            // 
            // lblTotalReabertos
            // 
            this.lblTotalReabertos.AutoSize = true;
            this.lblTotalReabertos.Location = new System.Drawing.Point(381, 63);
            this.lblTotalReabertos.Name = "lblTotalReabertos";
            this.lblTotalReabertos.Size = new System.Drawing.Size(14, 16);
            this.lblTotalReabertos.TabIndex = 8;
            this.lblTotalReabertos.Text = "0";
            // 
            // lblTotalEmAndamento
            // 
            this.lblTotalEmAndamento.AutoSize = true;
            this.lblTotalEmAndamento.Location = new System.Drawing.Point(229, 63);
            this.lblTotalEmAndamento.Name = "lblTotalEmAndamento";
            this.lblTotalEmAndamento.Size = new System.Drawing.Size(14, 16);
            this.lblTotalEmAndamento.TabIndex = 7;
            this.lblTotalEmAndamento.Text = "0";
            // 
            // lblTotalAbertos
            // 
            this.lblTotalAbertos.AutoSize = true;
            this.lblTotalAbertos.Location = new System.Drawing.Point(86, 65);
            this.lblTotalAbertos.Name = "lblTotalAbertos";
            this.lblTotalAbertos.Size = new System.Drawing.Size(14, 16);
            this.lblTotalAbertos.TabIndex = 6;
            this.lblTotalAbertos.Text = "0";
            // 
            // chtResumoStatus
            // 
            chartArea1.Name = "Resumo Status";
            this.chtResumoStatus.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chtResumoStatus.Legends.Add(legend1);
            this.chtResumoStatus.Location = new System.Drawing.Point(1015, 254);
            this.chtResumoStatus.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chtResumoStatus.Name = "chtResumoStatus";
            this.chtResumoStatus.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Pastel;
            series1.ChartArea = "Resumo Status";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chtResumoStatus.Series.Add(series1);
            this.chtResumoStatus.Size = new System.Drawing.Size(300, 300);
            this.chtResumoStatus.TabIndex = 5;
            this.chtResumoStatus.Text = "Resumo Status";
            // 
            // chtChamadosPorMes
            // 
            chartArea2.Name = "ChartArea1";
            this.chtChamadosPorMes.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chtChamadosPorMes.Legends.Add(legend2);
            this.chtChamadosPorMes.Location = new System.Drawing.Point(21, 160);
            this.chtChamadosPorMes.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chtChamadosPorMes.Name = "chtChamadosPorMes";
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series2.Legend = "Legend1";
            series2.Name = "Chamados por Mês";
            this.chtChamadosPorMes.Series.Add(series2);
            this.chtChamadosPorMes.Size = new System.Drawing.Size(893, 404);
            this.chtChamadosPorMes.TabIndex = 4;
            this.chtChamadosPorMes.Text = "Chamados Por Mês";
            // 
            // lblEncerrados
            // 
            this.lblEncerrados.AutoSize = true;
            this.lblEncerrados.Location = new System.Drawing.Point(485, 81);
            this.lblEncerrados.Name = "lblEncerrados";
            this.lblEncerrados.Size = new System.Drawing.Size(77, 16);
            this.lblEncerrados.TabIndex = 3;
            this.lblEncerrados.Text = "Encerrados";
            // 
            // lblReabertos
            // 
            this.lblReabertos.AutoSize = true;
            this.lblReabertos.Location = new System.Drawing.Point(360, 81);
            this.lblReabertos.Name = "lblReabertos";
            this.lblReabertos.Size = new System.Drawing.Size(71, 16);
            this.lblReabertos.TabIndex = 2;
            this.lblReabertos.Text = "Reabertos";
            // 
            // lblEmAndamento
            // 
            this.lblEmAndamento.AutoSize = true;
            this.lblEmAndamento.Location = new System.Drawing.Point(187, 81);
            this.lblEmAndamento.Name = "lblEmAndamento";
            this.lblEmAndamento.Size = new System.Drawing.Size(99, 16);
            this.lblEmAndamento.TabIndex = 1;
            this.lblEmAndamento.Text = "Em Andamento";
            // 
            // lblAbertos
            // 
            this.lblAbertos.AutoSize = true;
            this.lblAbertos.BackColor = System.Drawing.Color.Transparent;
            this.lblAbertos.Location = new System.Drawing.Point(69, 81);
            this.lblAbertos.Name = "lblAbertos";
            this.lblAbertos.Size = new System.Drawing.Size(54, 16);
            this.lblAbertos.TabIndex = 0;
            this.lblAbertos.Text = "Abertos";
            // 
            // RelatoriosForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1611, 644);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "RelatoriosForm";
            this.Text = "RelatoriosForm";
            this.Load += new System.EventHandler(this.RelatoriosForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chtResumoStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chtChamadosPorMes)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblEncerrados;
        private System.Windows.Forms.Label lblReabertos;
        private System.Windows.Forms.Label lblEmAndamento;
        private System.Windows.Forms.Label lblAbertos;
        private System.Windows.Forms.DataVisualization.Charting.Chart chtResumoStatus;
        private System.Windows.Forms.DataVisualization.Charting.Chart chtChamadosPorMes;
        private System.Windows.Forms.Label lblTotalEncerrados;
        private System.Windows.Forms.Label lblTotalReabertos;
        private System.Windows.Forms.Label lblTotalEmAndamento;
        private System.Windows.Forms.Label lblTotalAbertos;
    }
}