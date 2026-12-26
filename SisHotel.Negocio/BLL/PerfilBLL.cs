using System;
using System.Collections.Generic;
using System.Data;
using SisHotel.Dados.DAL;
using SisHotel.Dados.Modelo;

namespace SisHotel.Negocio.BLL
{
    public class PerfilBLL
    {
        private PerfilDAL perfilDAL = new PerfilDAL();

        public DataTable Listar()
        {
            List<Perfil> perfis = perfilDAL.Listar();

            DataTable tabela = new DataTable();

            tabela.Columns.Add("perfil_id", typeof(int));
            tabela.Columns.Add("nome", typeof(string));

            foreach (Perfil perfil in perfis)
            {
                tabela.Rows.Add(perfil.PerfilID, perfil.Nome);
            }

            return tabela;
        }
    }
}
