using System.Data;
using System.Data.SqlClient;
using SisHotel.Dados.Modelo;

namespace SisHotel.Dados.DAL
{
    public class TipoQuartoDAL
    {
        private Conexao conexao = new Conexao();

        public DataTable Listar()
        {
            using (SqlConnection ligacao = conexao.ObterConexao())
            {
                string sql = @"SELECT
                                TipoQuartoID,
                                Nome,
                                Descricao,
                                PrecoPorNoite
                               FROM TipoQuarto";

                using (SqlDataAdapter adaptador =
                    new SqlDataAdapter(sql, ligacao))
                {
                    DataTable tabela = new DataTable();
                    adaptador.Fill(tabela);
                    return tabela;
                }
            }
        }
    }
}