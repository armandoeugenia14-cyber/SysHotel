using System;
using SisHotel.Dados.DAL;
using SisHotel.Dados.Modelo;

namespace SisHotel.Negocio.BLL
{
   public class UtilizadorBLL
    {
        private UtilizadorDAL utilizadorDAL = new UtilizadorDAL();
        public Utilizador ObterPorNomeUtilizador(string nomeUtilizador)
        {
            return utilizadorDAL.ObterPorNomeUtilizador(nomeUtilizador);
        }

        public bool ValidarAcesso(string nomeUtilizador, string palavraPasse)
        {
            Utilizador utilizador = ObterPorNomeUtilizador(nomeUtilizador);

            if (utilizador == null || !utilizador.Estado)
            {
                return false;
            }

            return PalavraPasseSegura.Verificar(
                palavraPasse,
                utilizador.PalavraPasse
            );
        }
        public void Registar(string nomeCompleto, string nomeUtilizador, string palavraPasse, int perfilID)
        {
            Utilizador utilizador = new Utilizador();

            utilizador.NomeCompleto = nomeCompleto;
            utilizador.NomeUtilizador = nomeUtilizador;
            utilizador.PalavraPasse = PalavraPasseSegura.GerarHash(palavraPasse);
            utilizador.PerfilID = perfilID;
            utilizador.Estado = true;

            utilizadorDAL.Inserir(utilizador);
        }
    }
}
