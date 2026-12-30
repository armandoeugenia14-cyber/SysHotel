namespace SisHotel.View
{
    partial class FrmQuartos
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
            this.lblTituloQuartos = new System.Windows.Forms.Label();
            this.lblSubtituloQuartos = new System.Windows.Forms.Label();
            this.pnlDadosQuartos = new System.Windows.Forms.Panel();
            this.btnRegistarQuartos = new System.Windows.Forms.Button();
            this.btnConsultarQuarto = new System.Windows.Forms.Button();
            this.cmbTipoQuarto = new System.Windows.Forms.ComboBox();
            this.cmbEstadoQuarto = new System.Windows.Forms.ComboBox();
            this.txtNumeroQuarto = new System.Windows.Forms.TextBox();
            this.lblEstadoQuarto = new System.Windows.Forms.Label();
            this.lblTipoQuarto = new System.Windows.Forms.Label();
            this.lblNumeroQuarto = new System.Windows.Forms.Label();
            this.pnlDadosQuartos.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTituloQuartos
            // 
            this.lblTituloQuartos.AutoSize = true;
            this.lblTituloQuartos.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloQuartos.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTituloQuartos.Location = new System.Drawing.Point(25, 20);
            this.lblTituloQuartos.Name = "lblTituloQuartos";
            this.lblTituloQuartos.Size = new System.Drawing.Size(255, 37);
            this.lblTituloQuartos.TabIndex = 0;
            this.lblTituloQuartos.Text = "Gestão de Quartos";
            this.lblTituloQuartos.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblSubtituloQuartos
            // 
            this.lblSubtituloQuartos.AutoSize = true;
            this.lblSubtituloQuartos.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtituloQuartos.ForeColor = System.Drawing.Color.DimGray;
            this.lblSubtituloQuartos.Location = new System.Drawing.Point(25, 55);
            this.lblSubtituloQuartos.Name = "lblSubtituloQuartos";
            this.lblSubtituloQuartos.Size = new System.Drawing.Size(335, 17);
            this.lblSubtituloQuartos.TabIndex = 1;
            this.lblSubtituloQuartos.Text = "Registe, Consulte e atualize as informações dos quartos\r\n";
            this.lblSubtituloQuartos.Click += new System.EventHandler(this.label2_Click);
            // 
            // pnlDadosQuartos
            // 
            this.pnlDadosQuartos.Controls.Add(this.btnRegistarQuartos);
            this.pnlDadosQuartos.Controls.Add(this.btnConsultarQuarto);
            this.pnlDadosQuartos.Controls.Add(this.cmbTipoQuarto);
            this.pnlDadosQuartos.Controls.Add(this.cmbEstadoQuarto);
            this.pnlDadosQuartos.Controls.Add(this.txtNumeroQuarto);
            this.pnlDadosQuartos.Controls.Add(this.lblEstadoQuarto);
            this.pnlDadosQuartos.Controls.Add(this.lblTipoQuarto);
            this.pnlDadosQuartos.Controls.Add(this.lblNumeroQuarto);
            this.pnlDadosQuartos.Location = new System.Drawing.Point(12, 90);
            this.pnlDadosQuartos.Name = "pnlDadosQuartos";
            this.pnlDadosQuartos.Size = new System.Drawing.Size(506, 391);
            this.pnlDadosQuartos.TabIndex = 2;
            this.pnlDadosQuartos.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDadosQuartos_Paint);
            // 
            // btnRegistarQuartos
            // 
            this.btnRegistarQuartos.BackColor = System.Drawing.Color.DarkGreen;
            this.btnRegistarQuartos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistarQuartos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistarQuartos.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistarQuartos.ForeColor = System.Drawing.Color.White;
            this.btnRegistarQuartos.Location = new System.Drawing.Point(23, 330);
            this.btnRegistarQuartos.Name = "btnRegistarQuartos";
            this.btnRegistarQuartos.Size = new System.Drawing.Size(140, 40);
            this.btnRegistarQuartos.TabIndex = 3;
            this.btnRegistarQuartos.Text = "Registar";
            this.btnRegistarQuartos.UseVisualStyleBackColor = false;
            this.btnRegistarQuartos.Click += new System.EventHandler(this.btnRegistarQuarto_Click);
            // 
            // btnConsultarQuarto
            // 
            this.btnConsultarQuarto.BackColor = System.Drawing.Color.DarkGreen;
            this.btnConsultarQuarto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConsultarQuarto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsultarQuarto.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConsultarQuarto.ForeColor = System.Drawing.Color.White;
            this.btnConsultarQuarto.Location = new System.Drawing.Point(180, 330);
            this.btnConsultarQuarto.Name = "btnConsultarQuarto";
            this.btnConsultarQuarto.Size = new System.Drawing.Size(140, 40);
            this.btnConsultarQuarto.TabIndex = 4;
            this.btnConsultarQuarto.Text = "Consultar";
            this.btnConsultarQuarto.UseVisualStyleBackColor = false;
            this.btnConsultarQuarto.Click += new System.EventHandler(this.button2_Click);
            // 
            // cmbTipoQuarto
            // 
            this.cmbTipoQuarto.FormattingEnabled = true;
            this.cmbTipoQuarto.Location = new System.Drawing.Point(20, 189);
            this.cmbTipoQuarto.Name = "cmbTipoQuarto";
            this.cmbTipoQuarto.Size = new System.Drawing.Size(121, 21);
            this.cmbTipoQuarto.TabIndex = 7;
            this.cmbTipoQuarto.SelectedIndexChanged += new System.EventHandler(this.cmbTipoQuarto_SelectedIndexChanged);
            // 
            // cmbEstadoQuarto
            // 
            this.cmbEstadoQuarto.FormattingEnabled = true;
            this.cmbEstadoQuarto.Location = new System.Drawing.Point(20, 118);
            this.cmbEstadoQuarto.Name = "cmbEstadoQuarto";
            this.cmbEstadoQuarto.Size = new System.Drawing.Size(121, 21);
            this.cmbEstadoQuarto.TabIndex = 6;
            this.cmbEstadoQuarto.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // txtNumeroQuarto
            // 
            this.txtNumeroQuarto.Location = new System.Drawing.Point(20, 40);
            this.txtNumeroQuarto.MaxLength = 20;
            this.txtNumeroQuarto.Name = "txtNumeroQuarto";
            this.txtNumeroQuarto.Size = new System.Drawing.Size(100, 20);
            this.txtNumeroQuarto.TabIndex = 3;
            this.txtNumeroQuarto.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // lblEstadoQuarto
            // 
            this.lblEstadoQuarto.AutoSize = true;
            this.lblEstadoQuarto.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstadoQuarto.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblEstadoQuarto.Location = new System.Drawing.Point(17, 169);
            this.lblEstadoQuarto.Name = "lblEstadoQuarto";
            this.lblEstadoQuarto.Size = new System.Drawing.Size(111, 17);
            this.lblEstadoQuarto.TabIndex = 2;
            this.lblEstadoQuarto.Text = "Estado do quarto";
            this.lblEstadoQuarto.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblTipoQuarto
            // 
            this.lblTipoQuarto.AutoSize = true;
            this.lblTipoQuarto.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoQuarto.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTipoQuarto.Location = new System.Drawing.Point(17, 89);
            this.lblTipoQuarto.Name = "lblTipoQuarto";
            this.lblTipoQuarto.Size = new System.Drawing.Size(96, 17);
            this.lblTipoQuarto.TabIndex = 1;
            this.lblTipoQuarto.Text = "Tipo de quarto";
            // 
            // lblNumeroQuarto
            // 
            this.lblNumeroQuarto.AutoSize = true;
            this.lblNumeroQuarto.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumeroQuarto.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblNumeroQuarto.Location = new System.Drawing.Point(20, 20);
            this.lblNumeroQuarto.Name = "lblNumeroQuarto";
            this.lblNumeroQuarto.Size = new System.Drawing.Size(118, 17);
            this.lblNumeroQuarto.TabIndex = 0;
            this.lblNumeroQuarto.Text = "Número de quarto";
            this.lblNumeroQuarto.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // FrmQuartos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(530, 484);
            this.Controls.Add(this.pnlDadosQuartos);
            this.Controls.Add(this.lblSubtituloQuartos);
            this.Controls.Add(this.lblTituloQuartos);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmQuartos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestão de Quartos";
            this.Load += new System.EventHandler(this.FrmQuartos_Load);
            this.pnlDadosQuartos.ResumeLayout(false);
            this.pnlDadosQuartos.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTituloQuartos;
        private System.Windows.Forms.Label lblSubtituloQuartos;
        private System.Windows.Forms.Panel pnlDadosQuartos;
        private System.Windows.Forms.Label lblEstadoQuarto;
        private System.Windows.Forms.Label lblTipoQuarto;
        private System.Windows.Forms.Label lblNumeroQuarto;
        private System.Windows.Forms.TextBox txtNumeroQuarto;
        private System.Windows.Forms.ComboBox cmbTipoQuarto;
        private System.Windows.Forms.ComboBox cmbEstadoQuarto;
        private System.Windows.Forms.Button btnRegistarQuartos;
        private System.Windows.Forms.Button btnConsultarQuarto;
    }
}