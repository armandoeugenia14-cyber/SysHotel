using System;
using System.Data;
using System.Data.SqlClient;
using SisHotel.Dados.Modelo;

namespace SisHotel.Dados.DAL
{
   public class HospedeDAL
    {
        private Conexao conexao = new Conexao();

        public void Inserir(Hospede hospede)
        {
            using (SqlConnection ligacao = conexao.ObterConexao())
            {
                string sql = @"INSERT INTO Hospede
                       (Nome, BI, Telefone, Email, Endereco)
                       VALUES
                       (@Nome, @BI, @Telefone, @Email, @Endereco)";

                using (SqlCommand comando = new SqlCommand(sql, ligacao))
                {
                    comando.Parameters.AddWithValue("@Nome", hospede.Nome);
                    comando.Parameters.AddWithValue("@BI", hospede.BI);
                    comando.Parameters.AddWithValue("@Telefone",
                        (object)hospede.Telefone ?? DBNull.Value);
                    comando.Parameters.AddWithValue("@Email",
                        (object)hospede.Email ?? DBNull.Value);
                    comando.Parameters.AddWithValue("@Endereco",
                        (object)hospede.Endereco ?? DBNull.Value);

                    ligacao.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }

        public DataTable Listar()
        {
            using (SqlConnection ligacao = conexao.ObterConexao())
            {
                string sql = "SELECT * FROM Hospede";

                using (SqlDataAdapter adaptador =
                    new SqlDataAdapter(sql, ligacao))
                {
                    DataTable tabela = new DataTable();
                    adaptador.Fill(tabela);

                    return tabela;
                }
            }
        }

        public void Actualizar(Hospede hospede)
        {
            using (SqlConnection ligacao = conexao.ObterConexao())
            {
                string sql = @"UPDATE Hospede SET
                       Nome = @Nome,
                       BI = @BI,
                       Telefone = @Telefone,
                       Email = @Email,
                       Endereco = @Endereco
                       WHERE HospedeID = @HospedeID";

                using (SqlCommand comando = new SqlCommand(sql, ligacao))
                {
                    comando.Parameters.AddWithValue("@HospedeID", hospede.HospedeID);
                    comando.Parameters.AddWithValue("@Nome", hospede.Nome);
                    comando.Parameters.AddWithValue("@BI", hospede.BI);
                    comando.Parameters.AddWithValue("@Telefone", (object)hospede.Telefone ?? DBNull.Value);
                    comando.Parameters.AddWithValue("@Email", (object)hospede.Email ?? DBNull.Value);
                    comando.Parameters.AddWithValue("@Endereco", (object)hospede.Endereco ?? DBNull.Value);

                    ligacao.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int hospedeID)
        {
            using (SqlConnection ligacao = conexao.ObterConexao())
            {
                string sql = "DELETE FROM Hospede WHERE HospedeID = @HospedeID";

                using (SqlCommand comando = new SqlCommand(sql, ligacao))
                {
                    comando.Parameters.AddWithValue("@HospedeID", hospedeID);

                    ligacao.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }
    }
}
