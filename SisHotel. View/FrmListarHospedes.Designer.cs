namespace SisHotel.View
{
    partial class FrmListaHospedes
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTituloListaHospedes = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvListaHospedes = new System.Windows.Forms.DataGridView();
            this.btnAtualizarHospede = new System.Windows.Forms.Button();
            this.btnEliminarHospede = new System.Windows.Forms.Button();
            this.btnVoltarHospede = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListaHospedes)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTituloListaHospedes
            // 
            this.lblTituloListaHospedes.AutoSize = true;
            this.lblTituloListaHospedes.BackColor = System.Drawing.Color.Transparent;
            this.lblTituloListaHospedes.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloListaHospedes.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTituloListaHospedes.Location = new System.Drawing.Point(25, 20);
            this.lblTituloListaHospedes.Name = "lblTituloListaHospedes";
            this.lblTituloListaHospedes.Size = new System.Drawing.Size(249, 37);
            this.lblTituloListaHospedes.TabIndex = 0;
            this.lblTituloListaHospedes.Text = "Lista de Hóspedes";
            this.lblTituloListaHospedes.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.Location = new System.Drawing.Point(25, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(313, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Consulte, atualize e elimine os hóspedes registados.\r\n";
            // 
            // dgvListaHospedes
            // 
            this.dgvListaHospedes.AllowUserToAddRows = false;
            this.dgvListaHospedes.AllowUserToDeleteRows = false;
            this.dgvListaHospedes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvListaHospedes.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.DarkGreen;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvListaHospedes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvListaHospedes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.DarkGreen;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvListaHospedes.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvListaHospedes.Location = new System.Drawing.Point(25, 100);
            this.dgvListaHospedes.MultiSelect = false;
            this.dgvListaHospedes.Name = "dgvListaHospedes";
            this.dgvListaHospedes.ReadOnly = true;
            this.dgvListaHospedes.RowHeadersVisible = false;
            this.dgvListaHospedes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvListaHospedes.Size = new System.Drawing.Size(600, 270);
            this.dgvListaHospedes.TabIndex = 2;
            // 
            // btnAtualizarHospede
            // 
            this.btnAtualizarHospede.BackColor = System.Drawing.Color.DarkGreen;
            this.btnAtualizarHospede.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAtualizarHospede.FlatAppearance.BorderSize = 0;
            this.btnAtualizarHospede.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtualizarHospede.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAtualizarHospede.ForeColor = System.Drawing.Color.White;
            this.btnAtualizarHospede.Location = new System.Drawing.Point(25, 376);
            this.btnAtualizarHospede.Name = "btnAtualizarHospede";
            this.btnAtualizarHospede.Size = new System.Drawing.Size(150, 40);
            this.btnAtualizarHospede.TabIndex = 3;
            this.btnAtualizarHospede.Text = "Atualizar";
            this.btnAtualizarHospede.UseVisualStyleBackColor = false;
            this.btnAtualizarHospede.Click += new System.EventHandler(this.btnAtualizarHospede_Click);
            // 
            // btnEliminarHospede
            // 
            this.btnEliminarHospede.BackColor = System.Drawing.Color.DarkGreen;
            this.btnEliminarHospede.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminarHospede.FlatAppearance.BorderSize = 0;
            this.btnEliminarHospede.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminarHospede.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminarHospede.ForeColor = System.Drawing.Color.White;
            this.btnEliminarHospede.Location = new System.Drawing.Point(257, 376);
            this.btnEliminarHospede.Name = "btnEliminarHospede";
            this.btnEliminarHospede.Size = new System.Drawing.Size(150, 40);
            this.btnEliminarHospede.TabIndex = 4;
            this.btnEliminarHospede.Text = "Eliminar";
            this.btnEliminarHospede.UseVisualStyleBackColor = false;
            this.btnEliminarHospede.Click += new System.EventHandler(this.btnEliminarHospede_Click);
            // 
            // btnVoltarHospede
            // 
            this.btnVoltarHospede.BackColor = System.Drawing.Color.DarkGreen;
            this.btnVoltarHospede.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVoltarHospede.FlatAppearance.BorderSize = 0;
            this.btnVoltarHospede.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVoltarHospede.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVoltarHospede.ForeColor = System.Drawing.Color.White;
            this.btnVoltarHospede.Location = new System.Drawing.Point(475, 376);
            this.btnVoltarHospede.Name = "btnVoltarHospede";
            this.btnVoltarHospede.Size = new System.Drawing.Size(150, 40);
            this.btnVoltarHospede.TabIndex = 5;
            this.btnVoltarHospede.Text = "Voltar";
            this.btnVoltarHospede.UseVisualStyleBackColor = false;
            this.btnVoltarHospede.Click += new System.EventHandler(this.btnVoltarHospede_Click);
            // 
            // FrmListaHospedes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(650, 432);
            this.Controls.Add(this.btnVoltarHospede);
            this.Controls.Add(this.btnEliminarHospede);
            this.Controls.Add(this.btnAtualizarHospede);
            this.Controls.Add(this.dgvListaHospedes);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblTituloListaHospedes);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmListaHospedes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lista de Hóspedes";
            ((System.ComponentModel.ISupportInitialize)(this.dgvListaHospedes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTituloListaHospedes;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvListaHospedes;
        private System.Windows.Forms.Button btnAtualizarHospede;
        private System.Windows.Forms.Button btnEliminarHospede;
        private System.Windows.Forms.Button btnVoltarHospede;
    }
}