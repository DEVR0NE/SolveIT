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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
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
            this.panel1.Location = new System.Drawing.Point(9, 10);
            this.panel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1190, 504);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // lblTotalEncerrados
            // 
            this.lblTotalEncerrados.AutoSize = true;
            this.lblTotalEncerrados.Location = new System.Drawing.Point(385, 53);
            this.lblTotalEncerrados.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalEncerrados.Name = "lblTotalEncerrados";
            this.lblTotalEncerrados.Size = new System.Drawing.Size(13, 13);
            this.lblTotalEncerrados.TabIndex = 9;
            this.lblTotalEncerrados.Text = "0";
            // 
            // lblTotalReabertos
            // 
            this.lblTotalReabertos.AutoSize = true;
            this.lblTotalReabertos.Location = new System.Drawing.Point(286, 51);
            this.lblTotalReabertos.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalReabertos.Name = "lblTotalReabertos";
            this.lblTotalReabertos.Size = new System.Drawing.Size(13, 13);
            this.lblTotalReabertos.TabIndex = 8;
            this.lblTotalReabertos.Text = "0";
            // 
            // lblTotalEmAndamento
            // 
            this.lblTotalEmAndamento.AutoSize = true;
            this.lblTotalEmAndamento.Location = new System.Drawing.Point(172, 51);
            this.lblTotalEmAndamento.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalEmAndamento.Name = "lblTotalEmAndamento";
            this.lblTotalEmAndamento.Size = new System.Drawing.Size(13, 13);
            this.lblTotalEmAndamento.TabIndex = 7;
            this.lblTotalEmAndamento.Text = "0";
            // 
            // lblTotalAbertos
            // 
            this.lblTotalAbertos.AutoSize = true;
            this.lblTotalAbertos.Location = new System.Drawing.Point(64, 51);
            this.lblTotalAbertos.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalAbertos.Name = "lblTotalAbertos";
            this.lblTotalAbertos.Size = new System.Drawing.Size(13, 13);
            this.lblTotalAbertos.TabIndex = 6;
            this.lblTotalAbertos.Text = "0";
            // 
            // chtResumoStatus
            // 
            chartArea3.Name = "Resumo Status";
            this.chtResumoStatus.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.chtResumoStatus.Legends.Add(legend3);
            this.chtResumoStatus.Location = new System.Drawing.Point(761, 206);
            this.chtResumoStatus.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chtResumoStatus.Name = "chtResumoStatus";
            this.chtResumoStatus.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Pastel;
            series3.ChartArea = "Resumo Status";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.chtResumoStatus.Series.Add(series3);
            this.chtResumoStatus.Size = new System.Drawing.Size(225, 244);
            this.chtResumoStatus.TabIndex = 5;
            this.chtResumoStatus.Text = "Resumo Status";
            // 
            // chtChamadosPorMes
            // 
            chartArea4.Name = "ChartArea1";
            this.chtChamadosPorMes.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            this.chtChamadosPorMes.Legends.Add(legend4);
            this.chtChamadosPorMes.Location = new System.Drawing.Point(16, 130);
            this.chtChamadosPorMes.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chtChamadosPorMes.Name = "chtChamadosPorMes";
            series4.ChartArea = "ChartArea1";
            series4.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series4.Legend = "Legend1";
            series4.Name = "Chamados por Mês";
            this.chtChamadosPorMes.Series.Add(series4);
            this.chtChamadosPorMes.Size = new System.Drawing.Size(670, 328);
            this.chtChamadosPorMes.TabIndex = 4;
            this.chtChamadosPorMes.Text = "Chamados Por Mês";
            // 
            // lblEncerrados
            // 
            this.lblEncerrados.AutoSize = true;
            this.lblEncerrados.Location = new System.Drawing.Point(364, 66);
            this.lblEncerrados.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEncerrados.Name = "lblEncerrados";
            this.lblEncerrados.Size = new System.Drawing.Size(61, 13);
            this.lblEncerrados.TabIndex = 3;
            this.lblEncerrados.Text = "Encerrados";
            // 
            // lblReabertos
            // 
            this.lblReabertos.AutoSize = true;
            this.lblReabertos.Location = new System.Drawing.Point(270, 66);
            this.lblReabertos.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblReabertos.Name = "lblReabertos";
            this.lblReabertos.Size = new System.Drawing.Size(56, 13);
            this.lblReabertos.TabIndex = 2;
            this.lblReabertos.Text = "Reabertos";
            // 
            // lblEmAndamento
            // 
            this.lblEmAndamento.AutoSize = true;
            this.lblEmAndamento.Location = new System.Drawing.Point(140, 66);
            this.lblEmAndamento.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEmAndamento.Name = "lblEmAndamento";
            this.lblEmAndamento.Size = new System.Drawing.Size(79, 13);
            this.lblEmAndamento.TabIndex = 1;
            this.lblEmAndamento.Text = "Em Andamento";
            // 
            // lblAbertos
            // 
            this.lblAbertos.AutoSize = true;
            this.lblAbertos.BackColor = System.Drawing.Color.Transparent;
            this.lblAbertos.Location = new System.Drawing.Point(52, 66);
            this.lblAbertos.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAbertos.Name = "lblAbertos";
            this.lblAbertos.Size = new System.Drawing.Size(43, 13);
            this.lblAbertos.TabIndex = 0;
            this.lblAbertos.Text = "Abertos";
            // 
            // RelatoriosForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1208, 523);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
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