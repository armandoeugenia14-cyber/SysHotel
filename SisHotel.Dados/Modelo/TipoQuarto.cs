using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SisHotel.Dados.Modelo
{
    public class TipoQuarto
    {
        public int TipoQuartoID { get; set; }

        public string Nome { get; set; }

        public string Descricao { get; set; }

        public decimal PrecoPorNoite { get; set; }
    }
}
