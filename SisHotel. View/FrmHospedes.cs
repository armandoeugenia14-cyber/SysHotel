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
    public partial class FrmHospedes : Form
    {
        private HospedeBLL hospedeBLL = new HospedeBLL();

        private int hospedeIDEmEdicao = 0;

        public FrmHospedes()
        {
            InitializeComponent();
        }
        public FrmHospedes(Hospede hospede)
        {
            InitializeComponent();

            hospedeIDEmEdicao = hospede.HospedeID;

            txtNomeHospede.Text = hospede.Nome;
            txtBIHospede.Text = hospede.BI;
            txtTelefoneHospede.Text = hospede.Telefone;
            txtEmailHospede.Text = hospede.Email;
            txtEnderecoHospede.Text = hospede.Endereco;

            btnRegistarHospede.Text = "Guardar Alterações";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pnlDadosHospede_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FrmHospedes_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void lblEnderecoHospede_Click(object sender, EventArgs e)
        {

        }

        private void btnConsultarHospede_Click(object sender, EventArgs e)
        {
            Control painel = this.Parent;

            FrmListaHospedes frm = new
                FrmListaHospedes();

            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;

            painel.Controls.Clear();
            painel.Controls.Add(frm);

            frm.Show();
            frm.BringToFront();
        }

        private void btnRegistarHospede_Click(object sender, EventArgs e)
        {
            try
            {
                Hospede hospede = new Hospede();

                hospede.Nome = txtNomeHospede.Text.Trim();
                hospede.BI = txtBIHospede.Text.Trim();
                hospede.Telefone = txtTelefoneHospede.Text.Trim();
                hospede.Email = txtEmailHospede.Text.Trim();
                hospede.Endereco = txtEnderecoHospede.Text.Trim();

                if (hospedeIDEmEdicao == 0)
                {
                    hospedeBLL.Inserir(hospede);

                    MessageBox.Show(
                        "Hóspede registado com sucesso!",
                        "SysHotel",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    hospede.HospedeID = hospedeIDEmEdicao;

                    hospedeBLL.Atualizar(hospede);

                    MessageBox.Show(
                        "Hóspede atualizado com sucesso!",
                        "SysHotel",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    Control painel = this.Parent;

                    FrmListaHospedes frm = new FrmListaHospedes();

                    frm.TopLevel = false;
                    frm.FormBorderStyle = FormBorderStyle.None;
                    frm.Dock = DockStyle.Fill;

                    painel.Controls.Clear();
                    painel.Controls.Add(frm);

                    frm.Show();
                    frm.BringToFront();

                    return;
                }

                txtNomeHospede.Clear();
                txtBIHospede.Clear();
                txtTelefoneHospede.Clear();
                txtEmailHospede.Clear();
                txtEnderecoHospede.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
       