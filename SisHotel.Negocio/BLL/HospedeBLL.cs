using System;
using System.Data;
using SisHotel.Dados.DAL;
using SisHotel.Dados.Modelo;

namespace SisHotel.Negocio.BLL
{
   public class HospedeBLL
    {
        private HospedeDAL
            hospedeDAL = new HospedeDAL();
        private void Validar(Hospede hospede)
        {
            if (hospede == null)
            {
                throw new Exception("Os dados do hóspede são inválidos.");
            }

            if (string.IsNullOrWhiteSpace(hospede.Nome))
            {
                throw new Exception("O nome do hóspede é obrigatório.");
            }

            if (string.IsNullOrWhiteSpace(hospede.BI))
            {
                throw new Exception("O número do BI é obrigatório.");
            }
        }
        public void Inserir(Hospede hospede)

        {
            Validar(hospede);
          hospedeDAL.Inserir(hospede);
        }  
        public DataTable Listar()

        {
            return hospedeDAL.Listar();
        }
public void Atualizar(Hospede hospede)
        {
            Validar(hospede);

            if(hospede.HospedeID <= 0)
            {
                throw new Exception(" O código do hóspede é invalido.");
            }

            hospedeDAL.Actualizar(hospede); 
        }
        public void Eliminar(int hospedeID)
            {
if (hospedeID <= 0)
            {
                throw new Exception("O código do hóspede é invalido.");
            }
            hospedeDAL.Eliminar(hospedeID);
        }
    }
}
