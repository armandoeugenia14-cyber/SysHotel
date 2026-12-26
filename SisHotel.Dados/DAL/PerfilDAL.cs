using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using SisHotel.Dados.Modelo;

namespace SisHotel.Dados.DAL
{
  public  class PerfilDAL
    {
        private Conexao conexao = new Conexao();
        public List<Perfil> Listar()
        {
            List<Perfil> perfis = new List<Perfil>();

            using (SqlConnection conn = conexao.ObterConexao())
            {
                conn.Open();

                string sql = "SELECT perfil_id, nome, descricao FROM Perfil";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Perfil perfil = new Perfil();

                            perfil.PerfilID = Convert.ToInt32(reader["perfil_id"]);
                            perfil.Nome = reader["nome"].ToString();
                            perfil.Descricao = reader["descricao"].ToString();

                            perfis.Add(perfil);
                        }
                    }
                }
            }

            return perfis;
        }
    }
}
