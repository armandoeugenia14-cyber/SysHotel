using System;

namespace SisHotel.Dados.Modelo
{
    public class Utilizador
    {
        public int UtilizadorID { get; set; }
        public string NomeCompleto { get; set; }
        public string NomeUtilizador { get; set; }
        public string PalavraPasse { get; set; }
        public int PerfilID { get; set; }
        public bool Estado { get; set; }
    }
}
