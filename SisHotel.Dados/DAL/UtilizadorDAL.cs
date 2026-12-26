using System;
using System.Data;
using System.Data.SqlClient;
using SisHotel.Dados.Modelo;

namespace SisHotel.Dados.DAL
{
    public class UtilizadorDAL

    {
        private Conexao conexao = new Conexao();

       public Utilizador
       ObterPorNomeUtilizador(string nomeUtilizador)
           
        {
            using (SqlConnection conn = conexao.ObterConexao())
            {
                conn.Open();
                string sql = "SELECT * FROM Utilizador WHERE nome_Utilizador = @nome";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nome", nomeUtilizador);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Utilizador utilizador = new Utilizador();

                            utilizador.UtilizadorID = Convert.ToInt32(reader["utilizador_id"]);
                            utilizador.NomeCompleto = reader["nome_completo"].ToString();
                            utilizador.NomeUtilizador = reader["nome_utilizador"].ToString();
                            utilizador.PalavraPasse = reader["palavra_passe"].ToString();
                            utilizador.PerfilID = Convert.ToInt32(reader["perfil_id"]);
                            utilizador.Estado = Convert.ToBoolean(reader["estado"]);

                            return utilizador;
                        }
                    }
                }
            }
            return null;
        }
        public void Inserir(Utilizador utilizador)
        {
            using (SqlConnection conn = conexao.ObterConexao())
            {
                conn.Open();

                string sql = @"INSERT INTO Utilizador
        (nome_completo, nome_utilizador, palavra_passe, perfil_id, estado)
        VALUES
        (@nome, @utilizador, @senha, @perfil, @estado)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nome", utilizador.NomeCompleto);
                    cmd.Parameters.AddWithValue("@utilizador", utilizador.NomeUtilizador);
                    cmd.Parameters.AddWithValue("@senha", utilizador.PalavraPasse);
                    cmd.Parameters.AddWithValue("@perfil", utilizador.PerfilID);
                    cmd.Parameters.AddWithValue("@estado", utilizador.Estado);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }

}
