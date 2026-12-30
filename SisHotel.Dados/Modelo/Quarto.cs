using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SisHotel.Dados.Modelo
{
    public class Quarto
    {
        public int QuartoID { get; set; }

        public string Numero { get; set; }

        public int TipoQuartoID { get; set; }

        public string Estado { get; set; }
    }
}
