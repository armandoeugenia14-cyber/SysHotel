namespace SisHotel.View
{
    partial class FrmHospedes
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
            this.lblTituloHospedes = new System.Windows.Forms.Label();
            this.lblSubtituloHospedes = new System.Windows.Forms.Label();
            this.pnlDadosHospede = new System.Windows.Forms.Panel();
            this.btnConsultarHospede = new System.Windows.Forms.Button();
            this.btnRegistarHospede = new System.Windows.Forms.Button();
            this.txtEnderecoHospede = new System.Windows.Forms.TextBox();
            this.lblEnderecoHospede = new System.Windows.Forms.Label();
            this.txtEmailHospede = new System.Windows.Forms.TextBox();
            this.lblEmailHospede = new System.Windows.Forms.Label();
            this.txtTelefoneHospede = new System.Windows.Forms.TextBox();
            this.txtBIHospede = new System.Windows.Forms.TextBox();
            this.lblTelefoneHospede = new System.Windows.Forms.Label();
            this.lblBIHospede = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.lblDocumentoHospede = new System.Windows.Forms.Label();
            this.txtNomeHospede = new System.Windows.Forms.TextBox();
            this.lblNomeHospede = new System.Windows.Forms.Label();
            this.pnlDadosHospede.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTituloHospedes
            // 
            this.lblTituloHospedes.AutoSize = true;
            this.lblTituloHospedes.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloHospedes.Location = new System.Drawing.Point(25, 20);
            this.lblTituloHospedes.Name = "lblTituloHospedes";
            this.lblTituloHospedes.Size = new System.Drawing.Size(278, 37);
            this.lblTituloHospedes.TabIndex = 0;
            this.lblTituloHospedes.Text = "Gestão de Hóspedes";
            // 
            // lblSubtituloHospedes
            // 
            this.lblSubtituloHospedes.AutoSize = true;
            this.lblSubtituloHospedes.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtituloHospedes.ForeColor = System.Drawing.Color.DimGray;
            this.lblSubtituloHospedes.Location = new System.Drawing.Point(25, 55);
            this.lblSubtituloHospedes.Name = "lblSubtituloHospedes";
            this.lblSubtituloHospedes.Size = new System.Drawing.Size(350, 17);
            this.lblSubtituloHospedes.TabIndex = 1;
            this.lblSubtituloHospedes.Text = "Registe, Consulte e atualize as informações dos hóspedes.";
            this.lblSubtituloHospedes.Click += new System.EventHandler(this.label1_Click);
            // 
            // pnlDadosHospede
            // 
            this.pnlDadosHospede.BackColor = System.Drawing.Color.White;
            this.pnlDadosHospede.Controls.Add(this.btnConsultarHospede);
            this.pnlDadosHospede.Controls.Add(this.btnRegistarHospede);
            this.pnlDadosHospede.Controls.Add(this.txtEnderecoHospede);
            this.pnlDadosHospede.Controls.Add(this.lblEnderecoHospede);
            this.pnlDadosHospede.Controls.Add(this.txtEmailHospede);
            this.pnlDadosHospede.Controls.Add(this.lblEmailHospede);
            this.pnlDadosHospede.Controls.Add(this.txtTelefoneHospede);
            this.pnlDadosHospede.Controls.Add(this.txtBIHospede);
            this.pnlDadosHospede.Controls.Add(this.lblTelefoneHospede);
            this.pnlDadosHospede.Controls.Add(this.lblBIHospede);
            this.pnlDadosHospede.Controls.Add(this.textBox1);
            this.pnlDadosHospede.Controls.Add(this.lblDocumentoHospede);
            this.pnlDadosHospede.Controls.Add(this.txtNomeHospede);
            this.pnlDadosHospede.Controls.Add(this.lblNomeHospede);
            this.pnlDadosHospede.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.pnlDadosHospede.Location = new System.Drawing.Point(2, 93);
            this.pnlDadosHospede.Name = "pnlDadosHospede";
            this.pnlDadosHospede.Size = new System.Drawing.Size(679, 444);
            this.pnlDadosHospede.TabIndex = 2;
            this.pnlDadosHospede.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDadosHospede_Paint);
            // 
            // btnConsultarHospede
            // 
            this.btnConsultarHospede.BackColor = System.Drawing.Color.DarkGreen;
            this.btnConsultarHospede.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConsultarHospede.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsultarHospede.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConsultarHospede.ForeColor = System.Drawing.Color.White;
            this.btnConsultarHospede.Location = new System.Drawing.Point(470, 253);
            this.btnConsultarHospede.Name = "btnConsultarHospede";
            this.btnConsultarHospede.Size = new System.Drawing.Size(130, 40);
            this.btnConsultarHospede.TabIndex = 13;
            this.btnConsultarHospede.Text = "Consultar";
            this.btnConsultarHospede.UseVisualStyleBackColor = false;
            this.btnConsultarHospede.Click += new System.EventHandler(this.btnConsultarHospede_Click);
            // 
            // btnRegistarHospede
            // 
            this.btnRegistarHospede.BackColor = System.Drawing.Color.DarkGreen;
            this.btnRegistarHospede.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistarHospede.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistarHospede.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistarHospede.ForeColor = System.Drawing.Color.White;
            this.btnRegistarHospede.Location = new System.Drawing.Point(20, 253);
            this.btnRegistarHospede.Name = "btnRegistarHospede";
            this.btnRegistarHospede.Size = new System.Drawing.Size(130, 40);
            this.btnRegistarHospede.TabIndex = 12;
            this.btnRegistarHospede.Text = "Registar";
            this.btnRegistarHospede.UseVisualStyleBackColor = false;
            this.btnRegistarHospede.Click += new System.EventHandler(this.btnRegistarHospede_Click);
            // 
            // txtEnderecoHospede
            // 
            this.txtEnderecoHospede.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEnderecoHospede.Location = new System.Drawing.Point(330, 190);
            this.txtEnderecoHospede.MaxLength = 150;
            this.txtEnderecoHospede.Name = "txtEnderecoHospede";
            this.txtEnderecoHospede.Size = new System.Drawing.Size(280, 20);
            this.txtEnderecoHospede.TabIndex = 11;
            this.txtEnderecoHospede.TextChanged += new System.EventHandler(this.textBox2_TextChanged_1);
            // 
            // lblEnderecoHospede
            // 
            this.lblEnderecoHospede.AutoSize = true;
            this.lblEnderecoHospede.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEnderecoHospede.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblEnderecoHospede.Location = new System.Drawing.Point(330, 165);
            this.lblEnderecoHospede.Name = "lblEnderecoHospede";
            this.lblEnderecoHospede.Size = new System.Drawing.Size(63, 17);
            this.lblEnderecoHospede.TabIndex = 10;
            this.lblEnderecoHospede.Text = "Endereco";
            this.lblEnderecoHospede.Click += new System.EventHandler(this.lblEnderecoHospede_Click);
            // 
            // txtEmailHospede
            // 
            this.txtEmailHospede.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmailHospede.Location = new System.Drawing.Point(20, 190);
            this.txtEmailHospede.MaxLength = 100;
            this.txtEmailHospede.Name = "txtEmailHospede";
            this.txtEmailHospede.Size = new System.Drawing.Size(280, 20);
            this.txtEmailHospede.TabIndex = 0;
            // 
            // lblEmailHospede
            // 
            this.lblEmailHospede.AutoSize = true;
            this.lblEmailHospede.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmailHospede.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblEmailHospede.Location = new System.Drawing.Point(20, 165);
            this.lblEmailHospede.Name = "lblEmailHospede";
            this.lblEmailHospede.Size = new System.Drawing.Size(39, 17);
            this.lblEmailHospede.TabIndex = 9;
            this.lblEmailHospede.Text = "Email";
            // 
            // txtTelefoneHospede
            // 
            this.txtTelefoneHospede.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTelefoneHospede.Location = new System.Drawing.Point(330, 115);
            this.txtTelefoneHospede.MaxLength = 20;
            this.txtTelefoneHospede.Name = "txtTelefoneHospede";
            this.txtTelefoneHospede.Size = new System.Drawing.Size(280, 20);
            this.txtTelefoneHospede.TabIndex = 8;
            this.txtTelefoneHospede.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // txtBIHospede
            // 
            this.txtBIHospede.BackColor = System.Drawing.Color.White;
            this.txtBIHospede.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBIHospede.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBIHospede.ForeColor = System.Drawing.Color.Black;
            this.txtBIHospede.Location = new System.Drawing.Point(20, 115);
            this.txtBIHospede.MaxLength = 30;
            this.txtBIHospede.Name = "txtBIHospede";
            this.txtBIHospede.Size = new System.Drawing.Size(280, 25);
            this.txtBIHospede.TabIndex = 7;
            // 
            // lblTelefoneHospede
            // 
            this.lblTelefoneHospede.AutoSize = true;
            this.lblTelefoneHospede.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTelefoneHospede.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTelefoneHospede.Location = new System.Drawing.Point(330, 90);
            this.lblTelefoneHospede.Name = "lblTelefoneHospede";
            this.lblTelefoneHospede.Size = new System.Drawing.Size(57, 17);
            this.lblTelefoneHospede.TabIndex = 6;
            this.lblTelefoneHospede.Text = "Telefone";
            // 
            // lblBIHospede
            // 
            this.lblBIHospede.AutoSize = true;
            this.lblBIHospede.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBIHospede.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblBIHospede.Location = new System.Drawing.Point(20, 90);
            this.lblBIHospede.Name = "lblBIHospede";
            this.lblBIHospede.Size = new System.Drawing.Size(18, 17);
            this.lblBIHospede.TabIndex = 5;
            this.lblBIHospede.Text = "BI";
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.White;
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.ForeColor = System.Drawing.Color.Black;
            this.textBox1.Location = new System.Drawing.Point(330, 45);
            this.textBox1.MaxLength = 30;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(280, 25);
            this.textBox1.TabIndex = 4;
            // 
            // lblDocumentoHospede
            // 
            this.lblDocumentoHospede.AutoSize = true;
            this.lblDocumentoHospede.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDocumentoHospede.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblDocumentoHospede.Location = new System.Drawing.Point(330, 20);
            this.lblDocumentoHospede.Name = "lblDocumentoHospede";
            this.lblDocumentoHospede.Size = new System.Drawing.Size(114, 17);
            this.lblDocumentoHospede.TabIndex = 3;
            this.lblDocumentoHospede.Text = "Nº do documento";
            // 
            // txtNomeHospede
            // 
            this.txtNomeHospede.BackColor = System.Drawing.Color.White;
            this.txtNomeHospede.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNomeHospede.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNomeHospede.ForeColor = System.Drawing.Color.Black;
            this.txtNomeHospede.Location = new System.Drawing.Point(20, 45);
            this.txtNomeHospede.Name = "txtNomeHospede";
            this.txtNomeHospede.Size = new System.Drawing.Size(280, 25);
            this.txtNomeHospede.TabIndex = 2;
            // 
            // lblNomeHospede
            // 
            this.lblNomeHospede.AutoSize = true;
            this.lblNomeHospede.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomeHospede.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblNomeHospede.Location = new System.Drawing.Point(20, 20);
            this.lblNomeHospede.Name = "lblNomeHospede";
            this.lblNomeHospede.Size = new System.Drawing.Size(105, 17);
            this.lblNomeHospede.TabIndex = 1;
            this.lblNomeHospede.Text = "Nome Completo";
            // 
            // FrmHospedes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(661, 423);
            this.Controls.Add(this.pnlDadosHospede);
            this.Controls.Add(this.lblSubtituloHospedes);
            this.Controls.Add(this.lblTituloHospedes);
            this.ForeColor = System.Drawing.Color.DarkGreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmHospedes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestão de Hóspedes";
            this.Load += new System.EventHandler(this.FrmHospedes_Load);
            this.pnlDadosHospede.ResumeLayout(false);
            this.pnlDadosHospede.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTituloHospedes;
        private System.Windows.Forms.Label lblSubtituloHospedes;
        private System.Windows.Forms.Panel pnlDadosHospede;
        private System.Windows.Forms.Label lblNomeHospede;
        private System.Windows.Forms.TextBox txtNomeHospede;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label lblDocumentoHospede;
        private System.Windows.Forms.Label lblTelefoneHospede;
        private System.Windows.Forms.Label lblBIHospede;
        private System.Windows.Forms.TextBox txtBIHospede;
        private System.Windows.Forms.TextBox txtTelefoneHospede;
        private System.Windows.Forms.TextBox txtEnderecoHospede;
        private System.Windows.Forms.Label lblEnderecoHospede;
        private System.Windows.Forms.TextBox txtEmailHospede;
        private System.Windows.Forms.Label lblEmailHospede;
        private System.Windows.Forms.Button btnConsultarHospede;
        private System.Windows.Forms.Button btnRegistarHospede;
    }
}