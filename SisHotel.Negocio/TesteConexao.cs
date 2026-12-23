using System.Data.SqlClient;
using SisHotel.Dados;

namespace SisHotel.Negocio
{
   public class TesteConexao
    {
        public bool Testar()
        {
            Conexao conexao = new Conexao();

            using (SqlConnection
                Ligacao = conexao.ObterConexao())
            {

                Ligacao.Open();
                return Ligacao.State == System.Data.ConnectionState.Open;
            }

        }
    }
}
