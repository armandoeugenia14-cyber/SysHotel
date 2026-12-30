using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SisHotel.Negocio.BLL;


namespace SisHotel.View
{
    public partial class FrmUtilizadores : Form
    {
        private UtilizadorBLL utilizadorBLL = new Negocio.BLL.UtilizadorBLL();
        private PerfilBLL perfilBLL = new PerfilBLL();
        private Label label2;
        private TextBox txtNomeCompleto;
        private Label label3;
        private TextBox txtNomeUtilizador;
        private Label label4;
        private TextBox txtPalavraPasse;
        private Label label5;
        private ComboBox cboPerfil;
        private Button btnRegistar;
        private Button btnLimpar;
        private Label label1;

        public FrmUtilizadores()
        {
            InitializeComponent();

            cboPerfil.DisplayMember = "nome";
            cboPerfil.ValueMember = "perfil_id";
            cboPerfil.DataSource = perfilBLL.Listar();
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNomeCompleto = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtNomeUtilizador = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtPalavraPasse = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cboPerfil = new System.Windows.Forms.ComboBox();
            this.btnRegistar = new System.Windows.Forms.Button();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkGreen;
            this.label1.Location = new System.Drawing.Point(25, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(356, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "GESTÃO DE UTILIZADORES";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 57);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nome Completo";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // txtNomeCompleto
            // 
            this.txtNomeCompleto.Location = new System.Drawing.Point(12, 77);
            this.txtNomeCompleto.Name = "txtNomeCompleto";
            this.txtNomeCompleto.Size = new System.Drawing.Size(150, 20);
            this.txtNomeCompleto.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 110);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(96, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Nome do utlilizador";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // txtNomeUtilizador
            // 
            this.txtNomeUtilizador.Location = new System.Drawing.Point(12, 126);
            this.txtNomeUtilizador.Name = "txtNomeUtilizador";
            this.txtNomeUtilizador.Size = new System.Drawing.Size(150, 20);
            this.txtNomeUtilizador.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(9, 160);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "Palavra-Passe";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // txtPalavraPasse
            // 
            this.txtPalavraPasse.Location = new System.Drawing.Point(12, 176);
            this.txtPalavraPasse.Name = "txtPalavraPasse";
            this.txtPalavraPasse.PasswordChar = '*';
            this.txtPalavraPasse.Size = new System.Drawing.Size(150, 20);
            this.txtPalavraPasse.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(9, 216);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(30, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "Perfil";
            // 
            // cboPerfil
            // 
            this.cboPerfil.FormattingEnabled = true;
            this.cboPerfil.Location = new System.Drawing.Point(12, 232);
            this.cboPerfil.Name = "cboPerfil";
            this.cboPerfil.Size = new System.Drawing.Size(150, 21);
            this.cboPerfil.TabIndex = 8;
            // 
            // btnRegistar
            // 
            this.btnRegistar.Location = new System.Drawing.Point(87, 274);
            this.btnRegistar.Name = "btnRegistar";
            this.btnRegistar.Size = new System.Drawing.Size(75, 23);
            this.btnRegistar.TabIndex = 9;
            this.btnRegistar.Text = "Registar Utilizador";
            this.btnRegistar.UseVisualStyleBackColor = true;
            this.btnRegistar.Click += new System.EventHandler(this.btnRegistar_Click);
            // 
            // btnLimpar
            // 
            this.btnLimpar.Location = new System.Drawing.Point(271, 274);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(75, 23);
            this.btnLimpar.TabIndex = 10;
            this.btnLimpar.Text = "Limpar";
            this.btnLimpar.UseVisualStyleBackColor = true;
            this.btnLimpar.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // FrmUtilizadores
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.ClientSize = new System.Drawing.Size(518, 318);
            this.Controls.Add(this.btnLimpar);
            this.Controls.Add(this.btnRegistar);
            this.Controls.Add(this.cboPerfil);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtPalavraPasse);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtNomeUtilizador);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtNomeCompleto);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmUtilizadores";
            this.Load += new System.EventHandler(this.FrmUtilizador_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void FrmUtilizador_Load(object sender, EventArgs e)
        {
             
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            txtNomeCompleto.Clear();
            txtNomeUtilizador.Clear();
            txtPalavraPasse.Clear();
            cboPerfil.SelectedIndex = -1;
        }

        private void btnRegistar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomeCompleto.Text) ||
    string.IsNullOrWhiteSpace(txtNomeUtilizador.Text) ||
    string.IsNullOrWhiteSpace(txtPalavraPasse.Text) ||
    cboPerfil.SelectedValue == null)
            {
                MessageBox.Show("Preencha todos os campos.");
                
                return;
                
            }

            int perfilID = Convert.ToInt32(cboPerfil.SelectedValue);

            utilizadorBLL.Registar(
                txtNomeCompleto.Text.Trim(),
                txtNomeUtilizador.Text.Trim(),
                txtPalavraPasse.Text,
                perfilID
            );

            MessageBox.Show("Utilizador registado com sucesso!");
            txtNomeCompleto.Clear();
            txtNomeUtilizador.Clear();
            txtPalavraPasse.Clear();
            cboPerfil.SelectedIndex = -1;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
