using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SisHotel.View
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlConteudo.Controls.Clear();

            FrmHospedes frm = new FrmHospedes();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;

            pnlConteudo.Controls.Add(frm);
            frm.Show();
            frm.BringToFront();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void lblBoasVindas_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            pnlConteudo.Controls.Clear ();
            lblBoasVindas.Text = "Bem-Vindo ao SysHotel!";
            lblDescricao.Text = "Gerencie as operações do seu hotel de forma simples e eficiente.";
            pnlConteudo.Controls.Add(lblBoasVindas);
            pnlConteudo.Controls.Add(lblDescricao);
        }

        private void btnQuartos_Click(object sender, EventArgs e)
        {
            lblBoasVindas.Text = "Gestão de Quartos";
            lblDescricao.Text = "Consulte e gerencie os quartos do hotel.";
        }

        private void btnReservas_Click(object sender, EventArgs e)
        {
            lblBoasVindas.Text = "Gestão de Reservas";
            lblDescricao.Text = "Consulte e gerencie as Reservas do hotel.";
        }

        private void bntEstadias_Click(object sender, EventArgs e)
        {
            lblBoasVindas.Text = " Gestão de Estadias";
            lblDescricao.Text = "Consulte e gerencie as estadias do hotel.";
        }

        private void btnPagamentos_Click(object sender, EventArgs e)
        {
            lblBoasVindas.Text = "Gestão de Pagamentos";
            lblDescricao.Text = "Consulte e gerencie os pagamentos do hotel.";
        }

        private void btnUtilizadores_Click(object sender, EventArgs e)
        {

            pnlConteudo.Controls.OfType<FrmUtilizadores>().ToList().ForEach(f => f.Dispose());

            FrmUtilizadores frm = new FrmUtilizadores();

            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;

            pnlConteudo.Controls.Add(frm);
            frm.Show();
            frm.BringToFront();
        }
    }
}
