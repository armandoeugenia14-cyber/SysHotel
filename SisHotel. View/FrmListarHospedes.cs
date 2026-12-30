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
using SisHotel.Dados.Modelo;


namespace SisHotel.View
{
    public partial class FrmListaHospedes : Form
    {
        private HospedeBLL hospedeBLL = new HospedeBLL();
        private void CarregarHospedes()
        {
            try
            {
                dgvListaHospedes.DataSource = hospedeBLL.Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Erro ao carregar hóspedes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        public FrmListaHospedes()
        {
            InitializeComponent();
            CarregarHospedes();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnVoltarHospede_Click(object sender, EventArgs e)
        {
            Control Painel = this.Parent;

            FrmHospedes frm = new FrmHospedes();

            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            Painel.Controls.Clear();
            Painel.Controls.Add(frm);

            frm.Show();
            frm.BringToFront();
       
        }

        private void btnEliminarHospede_Click(object sender, EventArgs e)
        {
            if (dgvListaHospedes.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Selecione um hóspede para eliminar.",
                    "SysHotel",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int hospedeID = Convert.ToInt32(
                dgvListaHospedes.SelectedRows[0].Cells["HospedeID"].Value);

            DialogResult resposta = MessageBox.Show(
                "Tem a certeza de que deseja eliminar este hóspede?",
                "Confirmar eliminação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resposta == DialogResult.Yes)
            {
                try
                {
                    hospedeBLL.Eliminar(hospedeID);

                    MessageBox.Show(
                        "Hóspede eliminado com sucesso!",
                        "SysHotel",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    CarregarHospedes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Erro ao eliminar hóspede",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void btnAtualizarHospede_Click(object sender, EventArgs e)
        {
            if (dgvListaHospedes.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Selecione um hóspede para atualizar.",
                    "SysHotel",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int hospedeID = Convert.ToInt32(
                dgvListaHospedes.SelectedRows[0].Cells["HospedeID"].Value);

            Hospede hospede = new Hospede();

            hospede.HospedeID = hospedeID;
            hospede.Nome = dgvListaHospedes.SelectedRows[0].Cells["Nome"].Value.ToString();
            hospede.BI = dgvListaHospedes.SelectedRows[0].Cells["BI"].Value.ToString();
            hospede.Telefone = dgvListaHospedes.SelectedRows[0].Cells["Telefone"].Value.ToString();
            hospede.Email = dgvListaHospedes.SelectedRows[0].Cells["Email"].Value.ToString();
            hospede.Endereco = dgvListaHospedes.SelectedRows[0].Cells["Endereco"].Value.ToString();

            Control painel = this.Parent;

            FrmHospedes frm = new FrmHospedes(hospede);

            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;

            painel.Controls.Clear();
            painel.Controls.Add(frm);

            frm.Show();
            frm.BringToFront();
        }
    }
}
