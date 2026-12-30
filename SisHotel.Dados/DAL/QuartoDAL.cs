using System;
using System.Data;
using System.Data.SqlClient;
using SisHotel.Dados.Modelo;

namespace SisHotel.Dados.DAL
{
    public class QuartoDAL
    {
        private Conexao conexao = new Conexao();

        // INSERIR QUARTO
        public void Inserir(Quarto quarto)
        {
            using (SqlConnection ligacao = conexao.ObterConexao())
            {
                string sql = @"INSERT INTO Quarto
                    (Numero, TipoQuartoID, Estado)
                    VALUES
                    (@Numero, @TipoQuartoID, @Estado)";

                using (SqlCommand comando = new SqlCommand(sql, ligacao))
                {
                    comando.Parameters.AddWithValue("@Numero", quarto.Numero);
                    comando.Parameters.AddWithValue("@TipoQuartoID", quarto.TipoQuartoID);
                    comando.Parameters.AddWithValue("@Estado", quarto.Estado);

                    ligacao.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }

        // LISTAR QUARTOS
        public DataTable Listar()
        {
            using (SqlConnection ligacao = conexao.ObterConexao())
            {
                string sql = "SELECT * FROM Quarto";

                using (SqlDataAdapter adaptador =
                    new SqlDataAdapter(sql, ligacao))
                {
                    DataTable tabela = new DataTable();
                    adaptador.Fill(tabela);

                    return tabela;
                }
            }
        }

        // ATUALIZAR QUARTO
        public void Atualizar(Quarto quarto)
        {
            using (SqlConnection ligacao = conexao.ObterConexao())
            {
                string sql = @"UPDATE Quarto SET
                    Numero = @Numero,
                    TipoQuartoID = @TipoQuartoID,
                    Estado = @Estado
                    WHERE QuartoID = @QuartoID";

                using (SqlCommand comando = new SqlCommand(sql, ligacao))
                {
                    comando.Parameters.AddWithValue("@QuartoID", quarto.QuartoID);
                    comando.Parameters.AddWithValue("@Numero", quarto.Numero);
                    comando.Parameters.AddWithValue("@TipoQuartoID", quarto.TipoQuartoID);
                    comando.Parameters.AddWithValue("@Estado", quarto.Estado);

                    ligacao.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }

        // ELIMINAR QUARTO
        public void Eliminar(int quartoID)
        {
            using (SqlConnection ligacao = conexao.ObterConexao())
            {
                string sql = "DELETE FROM Quarto WHERE QuartoID = @QuartoID";

                using (SqlCommand comando = new SqlCommand(sql, ligacao))
                {
                    comando.Parameters.AddWithValue("@QuartoID", quartoID);

                    ligacao.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }
    }
}
