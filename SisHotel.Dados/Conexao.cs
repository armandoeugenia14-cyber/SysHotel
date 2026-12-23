using System;
using System.Data.SqlClient;

namespace SisHotel.Dados
    {
    public class Conexao
    {
        private String connectionString =
  "Server=KAMATI\\SQLEXPRESS01;Database=SysHotel;Trusted_Connection=True;";

        public SqlConnection
            ObterConexao()
        {
            return new
                SqlConnection(connectionString);

        
        }
    }
}
