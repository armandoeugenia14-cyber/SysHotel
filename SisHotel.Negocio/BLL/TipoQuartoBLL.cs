using System.Data;
using SisHotel.Dados.DAL;

namespace SisHotel.Negocio.BLL
{
    public class TipoQuartoBLL
    {
        private TipoQuartoDAL tipoQuartoDAL = new TipoQuartoDAL();

        public DataTable Listar()
        {
            return tipoQuartoDAL.Listar();
        }
    }
}