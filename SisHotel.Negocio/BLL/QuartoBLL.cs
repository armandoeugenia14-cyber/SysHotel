using System.Data;
using SisHotel.Dados.DAL;
using SisHotel.Dados.Modelo;

namespace SisHotel.Negocio.BLL
{
    public class QuartoBLL
    {
        private QuartoDAL quartoDAL = new QuartoDAL();

        public void Inserir(Quarto quarto)
        {
            quartoDAL.Inserir(quarto);
        }

        public DataTable Listar()
        {
            return quartoDAL.Listar();
        }

        public void Atualizar(Quarto quarto)
        {
            quartoDAL.Atualizar(quarto);
        }

        public void Eliminar(int quartoID)
        {
            quartoDAL.Eliminar(quartoID);
        }
    }
}