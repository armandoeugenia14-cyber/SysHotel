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
    public partial class FrmQuartos : Form
    {
        private QuartoBLL quartoBLL = new QuartoBLL();
        private TipoQuartoBLL tipoQuartoBLL = new TipoQuartoBLL();

        public FrmQuartos()
        {
            InitializeComponent();

            CarregarTipoQuarto(); 

            cmbEstadoQuarto.Items.AddRange(new object[]
                {

                "Disponível",
                "Ocupado",
                "Manutenção"
            });
            cmbEstadoQuarto.SelectedIndex = 0;

        }

        private void CarregarTipoQuarto()
        {
            DataTable tabela = tipoQuartoBLL.Listar();

            cmbEstadoQuarto.DataSource = tabela;
            cmbEstadoQuarto.DisplayMember = "Nome";
            cmbEstadoQuarto.ValueMember = "TipoQuartoID";
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FrmQuartos_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbTipoQuarto_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnRegistarQuarto_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNumeroQuarto.Text))
            {
                MessageBox.Show(
                    "Introduza o número do quarto.",
                    "SysHotel",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNumeroQuarto.Focus();
                return;
            }

            if (cmbTipoQuarto.SelectedValue == null)
            {
                MessageBox.Show(
                    "Selecione o tipo de quarto.",
                    "SysHotel",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (cmbEstadoQuarto.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Selecione o estado do quarto.",
                    "SysHotel",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            Quarto quarto = new Quarto();

            quarto.Numero = txtNumeroQuarto.Text.Trim();

            quarto.TipoQuartoID = Convert.ToInt32(
                cmbTipoQuarto.SelectedValue);

            quarto.Estado = cmbEstadoQuarto.Text;

            quartoBLL.Inserir(quarto);

            MessageBox.Show(
                "Quarto registado com sucesso!",
                "SysHotel",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            txtNumeroQuarto.Clear();

            if (cmbTipoQuarto.Items.Count > 0)
                cmbTipoQuarto.SelectedIndex = 0;

            cmbEstadoQuarto.SelectedIndex = 0;
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void pnlDadosQuartos_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
