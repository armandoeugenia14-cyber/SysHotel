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
    public partial class FrmLogin : Form
        
    {
        private UtilizadorBLL
            utilizadorBLL = new UtilizadorBLL();
        public FrmLogin()
        {
            InitializeComponent();

            txtPalavraPasse.PasswordChar = '*';
            chkMostrarSenha.Checked = false;
        }

        private void chkMostrarSenha_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMostrarSenha.Checked)
            {
                txtPalavraPasse.PasswordChar = '\0';
            }
            else
            {
                txtPalavraPasse.PasswordChar = '*';
            }
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomeUtilizador.Text) ||
    string.IsNullOrWhiteSpace(txtPalavraPasse.Text))
            {
                MessageBox.Show("Introduza o nome de utilizador e a palavra-passe.");
                return;
            }

            bool acesso = utilizadorBLL.ValidarAcesso(
                txtNomeUtilizador.Text.Trim(),
                txtPalavraPasse.Text );

            if (acesso)
            {
                MessageBox.Show("Acesso autorizado!");
                FrmPrincipal pricipal = new FrmPrincipal();
                pricipal.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Nome de utilizador ou palavra-passe incorretos.");
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            DialogResult resposta = MessageBox.Show(
    "Tem a certeza de que deseja sair do SysHotel?",
    "Confirmar saída",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question
);

            if (resposta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void lblSubtitulo_Click(object sender, EventArgs e)
        {

        }

        private void lblPalavraPasse_Click(object sender, EventArgs e)
        {

        }

        private void lblNomeUtilizador_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click_1(object sender, EventArgs e)
        {

        }
    }
}
