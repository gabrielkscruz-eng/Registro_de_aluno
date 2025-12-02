namespace Registro_de_aluno
{
    partial class Registro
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
            this.components = new System.ComponentModel.Container();
            this.cbx_filtro = new System.Windows.Forms.ComboBox();
            this.lbl_nome = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_nt_3bis = new System.Windows.Forms.TextBox();
            this.txt_nt_1bis = new System.Windows.Forms.TextBox();
            this.txt_nt_2bis = new System.Windows.Forms.TextBox();
            this.txt_nt_4bis = new System.Windows.Forms.TextBox();
            this.txt_n_matricula = new System.Windows.Forms.TextBox();
            this.txt_n_serie = new System.Windows.Forms.TextBox();
            this.txt_n_diciplina = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txt_busca = new System.Windows.Forms.TextBox();
            this.Dtg_alunos = new System.Windows.Forms.DataGridView();
            this.nmdiciplinaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.numserieDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.numatriculaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nt1bimestreDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nt2bimestreDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nt3bimestreDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nt4bimestreDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mediaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Bsalunos = new System.Windows.Forms.BindingSource(this.components);
            this.DtsAlunos = new System.Data.DataSet();
            this.Alunos = new System.Data.DataTable();
            this.Nm_diciplina = new System.Data.DataColumn();
            this.num_serie = new System.Data.DataColumn();
            this.Nu_matricula = new System.Data.DataColumn();
            this.nt_1bimestre = new System.Data.DataColumn();
            this.nt_2bimestre = new System.Data.DataColumn();
            this.nt_3bimestre = new System.Data.DataColumn();
            this.nt_4bimestre = new System.Data.DataColumn();
            this.media = new System.Data.DataColumn();
            this.status = new System.Data.DataColumn();
            this.id_aluno = new System.Data.DataColumn();
            this.btn_cadastrar = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.porColunaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.porLinhaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.Dtg_alunos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Bsalunos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DtsAlunos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Alunos)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbx_filtro
            // 
            this.cbx_filtro.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbx_filtro.FormattingEnabled = true;
            this.cbx_filtro.Items.AddRange(new object[] {
            "Nome da disciplina",
            "Série",
            "N° de matrícula",
            "Nota 1° Bis",
            "Nota 2° Bis",
            "Nota 3° Bis",
            "Nota 4° Bis",
            "Média",
            "Status"});
            this.cbx_filtro.Location = new System.Drawing.Point(556, 5);
            this.cbx_filtro.Name = "cbx_filtro";
            this.cbx_filtro.Size = new System.Drawing.Size(183, 41);
            this.cbx_filtro.TabIndex = 0;
            // 
            // lbl_nome
            // 
            this.lbl_nome.AutoSize = true;
            this.lbl_nome.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_nome.Location = new System.Drawing.Point(12, 48);
            this.lbl_nome.Name = "lbl_nome";
            this.lbl_nome.Size = new System.Drawing.Size(317, 37);
            this.lbl_nome.TabIndex = 1;
            this.lbl_nome.Text = "Nome da disciplina:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 158);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 37);
            this.label1.TabIndex = 2;
            this.label1.Text = "Série:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 255);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(262, 37);
            this.label2.TabIndex = 3;
            this.label2.Text = "Nº de matrícula:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 447);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(302, 37);
            this.label3.TabIndex = 4;
            this.label3.Text = "Nota 4º Bismestre:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 334);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(300, 37);
            this.label4.TabIndex = 5;
            this.label4.Text = "Nota 1º Bismestre:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 373);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(302, 37);
            this.label5.TabIndex = 6;
            this.label5.Text = "Nota 2º Bismestre:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(12, 410);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(302, 37);
            this.label6.TabIndex = 7;
            this.label6.Text = "Nota 3º Bismestre:";
            // 
            // txt_nt_3bis
            // 
            this.txt_nt_3bis.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_nt_3bis.Location = new System.Drawing.Point(310, 410);
            this.txt_nt_3bis.Name = "txt_nt_3bis";
            this.txt_nt_3bis.Size = new System.Drawing.Size(123, 40);
            this.txt_nt_3bis.TabIndex = 10;
            // 
            // txt_nt_1bis
            // 
            this.txt_nt_1bis.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_nt_1bis.Location = new System.Drawing.Point(310, 334);
            this.txt_nt_1bis.Name = "txt_nt_1bis";
            this.txt_nt_1bis.Size = new System.Drawing.Size(123, 40);
            this.txt_nt_1bis.TabIndex = 11;
            // 
            // txt_nt_2bis
            // 
            this.txt_nt_2bis.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_nt_2bis.Location = new System.Drawing.Point(310, 373);
            this.txt_nt_2bis.Name = "txt_nt_2bis";
            this.txt_nt_2bis.Size = new System.Drawing.Size(123, 40);
            this.txt_nt_2bis.TabIndex = 12;
            // 
            // txt_nt_4bis
            // 
            this.txt_nt_4bis.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_nt_4bis.Location = new System.Drawing.Point(310, 447);
            this.txt_nt_4bis.Name = "txt_nt_4bis";
            this.txt_nt_4bis.Size = new System.Drawing.Size(123, 40);
            this.txt_nt_4bis.TabIndex = 13;
            // 
            // txt_n_matricula
            // 
            this.txt_n_matricula.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_n_matricula.Location = new System.Drawing.Point(19, 295);
            this.txt_n_matricula.Name = "txt_n_matricula";
            this.txt_n_matricula.Size = new System.Drawing.Size(245, 40);
            this.txt_n_matricula.TabIndex = 14;
            // 
            // txt_n_serie
            // 
            this.txt_n_serie.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_n_serie.Location = new System.Drawing.Point(19, 198);
            this.txt_n_serie.Name = "txt_n_serie";
            this.txt_n_serie.Size = new System.Drawing.Size(245, 40);
            this.txt_n_serie.TabIndex = 15;
            // 
            // txt_n_diciplina
            // 
            this.txt_n_diciplina.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_n_diciplina.Location = new System.Drawing.Point(19, 88);
            this.txt_n_diciplina.Name = "txt_n_diciplina";
            this.txt_n_diciplina.Size = new System.Drawing.Size(285, 40);
            this.txt_n_diciplina.TabIndex = 16;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(445, 9);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(105, 37);
            this.label7.TabIndex = 17;
            this.label7.Text = "Filtro:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(753, 9);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(121, 37);
            this.label8.TabIndex = 18;
            this.label8.Text = "Busca:";
            // 
            // txt_busca
            // 
            this.txt_busca.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_busca.Location = new System.Drawing.Point(880, 8);
            this.txt_busca.Name = "txt_busca";
            this.txt_busca.Size = new System.Drawing.Size(239, 40);
            this.txt_busca.TabIndex = 19;
            this.txt_busca.TextChanged += new System.EventHandler(this.txt_busca_TextChanged);
            // 
            // Dtg_alunos
            // 
            this.Dtg_alunos.AutoGenerateColumns = false;
            this.Dtg_alunos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Dtg_alunos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.nmdiciplinaDataGridViewTextBoxColumn,
            this.numserieDataGridViewTextBoxColumn,
            this.numatriculaDataGridViewTextBoxColumn,
            this.nt1bimestreDataGridViewTextBoxColumn,
            this.nt2bimestreDataGridViewTextBoxColumn,
            this.nt3bimestreDataGridViewTextBoxColumn,
            this.nt4bimestreDataGridViewTextBoxColumn,
            this.mediaDataGridViewTextBoxColumn,
            this.statusDataGridViewTextBoxColumn});
            this.Dtg_alunos.DataSource = this.Bsalunos;
            this.Dtg_alunos.Enabled = false;
            this.Dtg_alunos.Location = new System.Drawing.Point(445, 66);
            this.Dtg_alunos.Name = "Dtg_alunos";
            this.Dtg_alunos.Size = new System.Drawing.Size(674, 443);
            this.Dtg_alunos.TabIndex = 20;
            this.Dtg_alunos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Dtg_alunos_CellContentClick);
            // 
            // nmdiciplinaDataGridViewTextBoxColumn
            // 
            this.nmdiciplinaDataGridViewTextBoxColumn.DataPropertyName = "Nm_diciplina";
            this.nmdiciplinaDataGridViewTextBoxColumn.HeaderText = "N° de Diciplina";
            this.nmdiciplinaDataGridViewTextBoxColumn.Name = "nmdiciplinaDataGridViewTextBoxColumn";
            // 
            // numserieDataGridViewTextBoxColumn
            // 
            this.numserieDataGridViewTextBoxColumn.DataPropertyName = "num_serie";
            this.numserieDataGridViewTextBoxColumn.HeaderText = "N° de Série";
            this.numserieDataGridViewTextBoxColumn.Name = "numserieDataGridViewTextBoxColumn";
            // 
            // numatriculaDataGridViewTextBoxColumn
            // 
            this.numatriculaDataGridViewTextBoxColumn.DataPropertyName = "Nu_matricula";
            this.numatriculaDataGridViewTextBoxColumn.HeaderText = "N° de Matrícula";
            this.numatriculaDataGridViewTextBoxColumn.Name = "numatriculaDataGridViewTextBoxColumn";
            // 
            // nt1bimestreDataGridViewTextBoxColumn
            // 
            this.nt1bimestreDataGridViewTextBoxColumn.DataPropertyName = "nt_1bimestre";
            this.nt1bimestreDataGridViewTextBoxColumn.HeaderText = "Nota 1° Bimestre";
            this.nt1bimestreDataGridViewTextBoxColumn.Name = "nt1bimestreDataGridViewTextBoxColumn";
            // 
            // nt2bimestreDataGridViewTextBoxColumn
            // 
            this.nt2bimestreDataGridViewTextBoxColumn.DataPropertyName = "nt_2bimestre";
            this.nt2bimestreDataGridViewTextBoxColumn.HeaderText = "Nota 2° Bimestre";
            this.nt2bimestreDataGridViewTextBoxColumn.Name = "nt2bimestreDataGridViewTextBoxColumn";
            // 
            // nt3bimestreDataGridViewTextBoxColumn
            // 
            this.nt3bimestreDataGridViewTextBoxColumn.DataPropertyName = "nt_3bimestre";
            this.nt3bimestreDataGridViewTextBoxColumn.HeaderText = "Nota 3° Bimestre";
            this.nt3bimestreDataGridViewTextBoxColumn.Name = "nt3bimestreDataGridViewTextBoxColumn";
            // 
            // nt4bimestreDataGridViewTextBoxColumn
            // 
            this.nt4bimestreDataGridViewTextBoxColumn.DataPropertyName = "nt_4bimestre";
            this.nt4bimestreDataGridViewTextBoxColumn.HeaderText = "Nota 4° Bimestre";
            this.nt4bimestreDataGridViewTextBoxColumn.Name = "nt4bimestreDataGridViewTextBoxColumn";
            // 
            // mediaDataGridViewTextBoxColumn
            // 
            this.mediaDataGridViewTextBoxColumn.DataPropertyName = "media";
            this.mediaDataGridViewTextBoxColumn.HeaderText = "Media";
            this.mediaDataGridViewTextBoxColumn.Name = "mediaDataGridViewTextBoxColumn";
            // 
            // statusDataGridViewTextBoxColumn
            // 
            this.statusDataGridViewTextBoxColumn.DataPropertyName = "status";
            this.statusDataGridViewTextBoxColumn.HeaderText = "Status";
            this.statusDataGridViewTextBoxColumn.Name = "statusDataGridViewTextBoxColumn";
            // 
            // Bsalunos
            // 
            this.Bsalunos.DataMember = "Alunos";
            this.Bsalunos.DataSource = this.DtsAlunos;
            // 
            // DtsAlunos
            // 
            this.DtsAlunos.DataSetName = "DtsPlanilha";
            this.DtsAlunos.Tables.AddRange(new System.Data.DataTable[] {
            this.Alunos});
            // 
            // Alunos
            // 
            this.Alunos.Columns.AddRange(new System.Data.DataColumn[] {
            this.Nm_diciplina,
            this.num_serie,
            this.Nu_matricula,
            this.nt_1bimestre,
            this.nt_2bimestre,
            this.nt_3bimestre,
            this.nt_4bimestre,
            this.media,
            this.status,
            this.id_aluno});
            this.Alunos.Constraints.AddRange(new System.Data.Constraint[] {
            new System.Data.UniqueConstraint("Constraint1", new string[] {
                        "id_aluno"}, false)});
            this.Alunos.TableName = "Alunos";
            // 
            // Nm_diciplina
            // 
            this.Nm_diciplina.ColumnName = "Nm_diciplina";
            // 
            // num_serie
            // 
            this.num_serie.ColumnName = "num_serie";
            // 
            // Nu_matricula
            // 
            this.Nu_matricula.ColumnName = "Nu_matricula";
            // 
            // nt_1bimestre
            // 
            this.nt_1bimestre.ColumnName = "nt_1bimestre";
            // 
            // nt_2bimestre
            // 
            this.nt_2bimestre.Caption = "nt_2bimestre";
            this.nt_2bimestre.ColumnName = "nt_2bimestre";
            // 
            // nt_3bimestre
            // 
            this.nt_3bimestre.ColumnName = "nt_3bimestre";
            // 
            // nt_4bimestre
            // 
            this.nt_4bimestre.ColumnName = "nt_4bimestre";
            // 
            // media
            // 
            this.media.ColumnName = "media";
            // 
            // status
            // 
            this.status.ColumnName = "status";
            // 
            // id_aluno
            // 
            this.id_aluno.AutoIncrement = true;
            this.id_aluno.ColumnName = "id_aluno";
            this.id_aluno.DataType = typeof(int);
            this.id_aluno.ReadOnly = true;
            // 
            // btn_cadastrar
            // 
            this.btn_cadastrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cadastrar.Location = new System.Drawing.Point(137, 534);
            this.btn_cadastrar.Name = "btn_cadastrar";
            this.btn_cadastrar.Size = new System.Drawing.Size(167, 54);
            this.btn_cadastrar.TabIndex = 21;
            this.btn_cadastrar.Text = "Cadastrar";
            this.btn_cadastrar.UseVisualStyleBackColor = true;
            this.btn_cadastrar.Click += new System.EventHandler(this.btn_cadastrar_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1169, 24);
            this.menuStrip1.TabIndex = 22;
            this.menuStrip1.Text = "Exporta";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem2});
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(59, 20);
            this.toolStripMenuItem1.Text = "Exporta";
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.porColunaToolStripMenuItem,
            this.porLinhaToolStripMenuItem});
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(180, 22);
            this.toolStripMenuItem2.Text = "Texto";
            // 
            // porColunaToolStripMenuItem
            // 
            this.porColunaToolStripMenuItem.Name = "porColunaToolStripMenuItem";
            this.porColunaToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.porColunaToolStripMenuItem.Text = "Por Linha";
            this.porColunaToolStripMenuItem.Click += new System.EventHandler(this.porColunaToolStripMenuItem_Click);
            // 
            // porLinhaToolStripMenuItem
            // 
            this.porLinhaToolStripMenuItem.Name = "porLinhaToolStripMenuItem";
            this.porLinhaToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.porLinhaToolStripMenuItem.Text = "Por Coluna";
            this.porLinhaToolStripMenuItem.Click += new System.EventHandler(this.porLinhaToolStripMenuItem_Click);
            // 
            // Registro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1169, 625);
            this.Controls.Add(this.btn_cadastrar);
            this.Controls.Add(this.Dtg_alunos);
            this.Controls.Add(this.txt_busca);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txt_n_diciplina);
            this.Controls.Add(this.txt_n_serie);
            this.Controls.Add(this.txt_n_matricula);
            this.Controls.Add(this.txt_nt_4bis);
            this.Controls.Add(this.txt_nt_2bis);
            this.Controls.Add(this.txt_nt_1bis);
            this.Controls.Add(this.txt_nt_3bis);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbl_nome);
            this.Controls.Add(this.cbx_filtro);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Registro";
            this.Text = "Registro";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Registro_FormClosing);
            this.Load += new System.EventHandler(this.Registro_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Dtg_alunos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Bsalunos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DtsAlunos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Alunos)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbx_filtro;
        private System.Windows.Forms.Label lbl_nome;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txt_nt_3bis;
        private System.Windows.Forms.TextBox txt_nt_1bis;
        private System.Windows.Forms.TextBox txt_nt_2bis;
        private System.Windows.Forms.TextBox txt_nt_4bis;
        private System.Windows.Forms.TextBox txt_n_matricula;
        private System.Windows.Forms.TextBox txt_n_serie;
        private System.Windows.Forms.TextBox txt_n_diciplina;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txt_busca;
        private System.Windows.Forms.DataGridView Dtg_alunos;
        private System.Data.DataSet DtsAlunos;
        private System.Data.DataTable Alunos;
        private System.Data.DataColumn Nm_diciplina;
        private System.Data.DataColumn num_serie;
        private System.Data.DataColumn Nu_matricula;
        private System.Data.DataColumn nt_1bimestre;
        private System.Data.DataColumn nt_2bimestre;
        private System.Data.DataColumn nt_3bimestre;
        private System.Data.DataColumn nt_4bimestre;
        private System.Data.DataColumn media;
        private System.Data.DataColumn status;
        private System.Data.DataColumn id_aluno;
        private System.Windows.Forms.BindingSource Bsalunos;
        private System.Windows.Forms.Button btn_cadastrar;
        private System.Windows.Forms.DataGridViewTextBoxColumn nmdiciplinaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn numserieDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn numatriculaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nt1bimestreDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nt2bimestreDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nt3bimestreDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nt4bimestreDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn mediaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statusDataGridViewTextBoxColumn;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem porColunaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem porLinhaToolStripMenuItem;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
    }
}

