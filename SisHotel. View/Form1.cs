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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnTestarConexao_Click(object sender, EventArgs e)
        {

            try
            {
                SisHotel.Negocio.TesteConexao teste =
                    new
                    SisHotel.Negocio.TesteConexao();
                bool resultado = teste.Testar();
                
                if (resultado)
                {
                    MessageBox.Show(" Ligação à base de dados SysHotel realizada com sucesso!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
