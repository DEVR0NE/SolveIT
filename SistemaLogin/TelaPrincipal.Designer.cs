namespace SistemaLogin
{
    partial class TelaPrincipal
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
            this.pnlDashboard = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.dgvNovosChamados = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Coltitulo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colprioridade = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colcategoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colstatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.coldata = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colempresa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colsolicitante = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colatribuicao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlAbrirChamado = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblBoasVindas = new System.Windows.Forms.Label();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.btnAbrirChamado = new RoundedButton();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.roundedButton1 = new RoundedButton();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pnlDashboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNovosChamados)).BeginInit();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlDashboard
            // 
            this.pnlDashboard.Controls.Add(this.label6);
            this.pnlDashboard.Controls.Add(this.dgvNovosChamados);
            this.pnlDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDashboard.Location = new System.Drawing.Point(0, 0);
            this.pnlDashboard.Name = "pnlDashboard";
            this.pnlDashboard.Size = new System.Drawing.Size(1924, 1024);
            this.pnlDashboard.TabIndex = 17;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(20, 72);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(182, 25);
            this.label6.TabIndex = 31;
            this.label6.Text = "Novos Chamados";
            // 
            // dgvNovosChamados
            // 
            this.dgvNovosChamados.AllowUserToAddRows = false;
            this.dgvNovosChamados.AllowUserToDeleteRows = false;
            this.dgvNovosChamados.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNovosChamados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNovosChamados.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.Coltitulo,
            this.colprioridade,
            this.colcategoria,
            this.colstatus,
            this.coldata,
            this.colempresa,
            this.colsolicitante,
            this.colatribuicao});
            this.dgvNovosChamados.Location = new System.Drawing.Point(25, 100);
            this.dgvNovosChamados.Name = "dgvNovosChamados";
            this.dgvNovosChamados.ReadOnly = true;
            this.dgvNovosChamados.Size = new System.Drawing.Size(1875, 510);
            this.dgvNovosChamados.TabIndex = 30;
            // 
            // colId
            // 
            this.colId.DataPropertyName = "ID";
            this.colId.HeaderText = "ID";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            // 
            // Coltitulo
            // 
            this.Coltitulo.DataPropertyName = "Título";
            this.Coltitulo.HeaderText = "Título";
            this.Coltitulo.Name = "Coltitulo";
            this.Coltitulo.ReadOnly = true;
            // 
            // colprioridade
            // 
            this.colprioridade.DataPropertyName = "Prioridade";
            this.colprioridade.HeaderText = "Prioridade";
            this.colprioridade.Name = "colprioridade";
            this.colprioridade.ReadOnly = true;
            // 
            // colcategoria
            // 
            this.colcategoria.DataPropertyName = "Categoria";
            this.colcategoria.HeaderText = "Categoria";
            this.colcategoria.Name = "colcategoria";
            this.colcategoria.ReadOnly = true;
            // 
            // colstatus
            // 
            this.colstatus.DataPropertyName = "Status";
            this.colstatus.HeaderText = "Status";
            this.colstatus.Name = "colstatus";
            this.colstatus.ReadOnly = true;
            // 
            // coldata
            // 
            this.coldata.DataPropertyName = "Data";
            this.coldata.HeaderText = "Data";
            this.coldata.Name = "coldata";
            this.coldata.ReadOnly = true;
            // 
            // colempresa
            // 
            this.colempresa.DataPropertyName = "Empresa";
            this.colempresa.HeaderText = "Empresa";
            this.colempresa.Name = "colempresa";
            this.colempresa.ReadOnly = true;
            // 
            // colsolicitante
            // 
            this.colsolicitante.DataPropertyName = "Solicitante";
            this.colsolicitante.HeaderText = "Solicitante";
            this.colsolicitante.Name = "colsolicitante";
            this.colsolicitante.ReadOnly = true;
            // 
            // colatribuicao
            // 
            this.colatribuicao.DataPropertyName = "Atribuição";
            this.colatribuicao.HeaderText = "Atribuição";
            this.colatribuicao.Name = "colatribuicao";
            this.colatribuicao.ReadOnly = true;
            // 
            // pnlAbrirChamado
            // 
            this.pnlAbrirChamado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAbrirChamado.Location = new System.Drawing.Point(0, 0);
            this.pnlAbrirChamado.Name = "pnlAbrirChamado";
            this.pnlAbrirChamado.Size = new System.Drawing.Size(1924, 1024);
            this.pnlAbrirChamado.TabIndex = 32;
            this.pnlAbrirChamado.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlAbrirChamado_Paint);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.pnlHeader.Controls.Add(this.lblBoasVindas);
            this.pnlHeader.Controls.Add(this.pictureBox4);
            this.pnlHeader.Controls.Add(this.pictureBox3);
            this.pnlHeader.Controls.Add(this.btnAbrirChamado);
            this.pnlHeader.Controls.Add(this.pictureBox2);
            this.pnlHeader.Controls.Add(this.roundedButton1);
            this.pnlHeader.Controls.Add(this.label5);
            this.pnlHeader.Controls.Add(this.label4);
            this.pnlHeader.Controls.Add(this.label3);
            this.pnlHeader.Controls.Add(this.label2);
            this.pnlHeader.Controls.Add(this.pictureBox1);
            this.pnlHeader.Controls.Add(this.panel1);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1924, 52);
            this.pnlHeader.TabIndex = 33;
            // 
            // lblBoasVindas
            // 
            this.lblBoasVindas.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.lblBoasVindas.Font = new System.Drawing.Font("Nirmala UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBoasVindas.ForeColor = System.Drawing.Color.White;
            this.lblBoasVindas.Location = new System.Drawing.Point(1722, 11);
            this.lblBoasVindas.Name = "lblBoasVindas";
            this.lblBoasVindas.Size = new System.Drawing.Size(145, 32);
            this.lblBoasVindas.TabIndex = 43;
            this.lblBoasVindas.Text = "Olá, (Nome)";
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.pictureBox4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox4.Image = global::SistemaLogin.Properties.Resources.sino__1_;
            this.pictureBox4.Location = new System.Drawing.Point(1537, 13);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(29, 33);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 42;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.pictureBox3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox3.Image = global::SistemaLogin.Properties.Resources.mais__button_;
            this.pictureBox3.Location = new System.Drawing.Point(1232, 17);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(24, 24);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 41;
            this.pictureBox3.TabStop = false;
            // 
            // btnAbrirChamado
            // 
            this.btnAbrirChamado.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnAbrirChamado.CornerRadius = 20;
            this.btnAbrirChamado.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAbrirChamado.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnAbrirChamado.FlatAppearance.BorderSize = 3;
            this.btnAbrirChamado.Font = new System.Drawing.Font("Nirmala UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAbrirChamado.ForeColor = System.Drawing.Color.White;
            this.btnAbrirChamado.Location = new System.Drawing.Point(1216, 9);
            this.btnAbrirChamado.Name = "btnAbrirChamado";
            this.btnAbrirChamado.Size = new System.Drawing.Size(173, 37);
            this.btnAbrirChamado.TabIndex = 40;
            this.btnAbrirChamado.Text = "     Abrir Chamado";
            this.btnAbrirChamado.UseVisualStyleBackColor = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.pictureBox2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox2.Image = global::SistemaLogin.Properties.Resources.engrenagem__1_;
            this.pictureBox2.Location = new System.Drawing.Point(1050, 17);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(21, 24);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 39;
            this.pictureBox2.TabStop = false;
            // 
            // roundedButton1
            // 
            this.roundedButton1.BackColor = System.Drawing.SystemColors.Highlight;
            this.roundedButton1.CornerRadius = 20;
            this.roundedButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.roundedButton1.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.roundedButton1.FlatAppearance.BorderSize = 3;
            this.roundedButton1.Font = new System.Drawing.Font("Nirmala UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.roundedButton1.ForeColor = System.Drawing.Color.White;
            this.roundedButton1.Location = new System.Drawing.Point(1035, 9);
            this.roundedButton1.Name = "roundedButton1";
            this.roundedButton1.Size = new System.Drawing.Size(163, 37);
            this.roundedButton1.TabIndex = 38;
            this.roundedButton1.Text = "     Configurações";
            this.roundedButton1.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.label5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label5.Font = new System.Drawing.Font("Nirmala UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(838, 10);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(104, 32);
            this.label5.TabIndex = 37;
            this.label5.Text = "Relatórios";
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.label4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label4.Font = new System.Drawing.Font("Nirmala UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(553, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(199, 32);
            this.label4.TabIndex = 36;
            this.label4.Text = "Todos os Chamados";
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.label3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label3.Font = new System.Drawing.Font("Nirmala UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(402, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 32);
            this.label3.TabIndex = 35;
            this.label3.Text = "Home";
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.label2.Font = new System.Drawing.Font("Franklin Gothic Medium", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(84, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 32);
            this.label2.TabIndex = 34;
            this.label2.Text = "SolveIT";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.pictureBox1.Image = global::SistemaLogin.Properties.Resources.logo_azul_fundo;
            this.pictureBox1.Location = new System.Drawing.Point(25, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(53, 52);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 33;
            this.pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.panel1.Controls.Add(this.pictureBox5);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1924, 52);
            this.panel1.TabIndex = 44;
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.pictureBox5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox5.Image = global::SistemaLogin.Properties.Resources.perfil_do_usuario;
            this.pictureBox5.Location = new System.Drawing.Point(1873, 9);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(27, 33);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox5.TabIndex = 45;
            this.pictureBox5.TabStop = false;
            // 
            // TelaPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1024);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlDashboard);
            this.Controls.Add(this.pnlAbrirChamado);
            this.Name = "TelaPrincipal";
            this.Text = "SolveIT";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.TelaPrincipal_Load);
            this.Click += new System.EventHandler(this.roundedButton1_Click);
            this.pnlDashboard.ResumeLayout(false);
            this.pnlDashboard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNovosChamados)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnlDashboard;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView dgvNovosChamados;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn Coltitulo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colprioridade;
        private System.Windows.Forms.DataGridViewTextBoxColumn colcategoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn colstatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn coldata;
        private System.Windows.Forms.DataGridViewTextBoxColumn colempresa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colsolicitante;
        private System.Windows.Forms.DataGridViewTextBoxColumn colatribuicao;
        private System.Windows.Forms.Panel pnlAbrirChamado;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBoasVindas;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox3;
        private RoundedButton btnAbrirChamado;
        private System.Windows.Forms.PictureBox pictureBox2;
        private RoundedButton roundedButton1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox5;
    }
}