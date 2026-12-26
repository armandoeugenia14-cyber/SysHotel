using System;
using System.Security.Cryptography;

namespace SisHotel.Negocio.BLL
{
    public class PalavraPasseSegura
    {
        public static string GerarHash(string palavraPasse)
        {
            byte[] sal = new byte[16];

            using (var gerador = RandomNumberGenerator.Create())
            {
                gerador.GetBytes(sal);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(palavraPasse, sal, 100000))
            {
                byte[] hash = pbkdf2.GetBytes(32);

                return "PBKDF2$100000$" +
                    Convert.ToBase64String(sal) + "$" +
                    Convert.ToBase64String(hash);
            }
        }

        public static bool Verificar(string palavraPasse, string hashGuardado)
        {
            try
            {
                string[] partes = hashGuardado.Split('$');

                if (partes.Length != 4 || partes[0] != "PBKDF2")
                {
                    return false;
                }

                int iteracoes = Convert.ToInt32(partes[1]);
                byte[] sal = Convert.FromBase64String(partes[2]);
                byte[] hashOriginal = Convert.FromBase64String(partes[3]);

                if (iteracoes <= 0 || hashOriginal.Length != 32)
                {
                    return false;
                }

                using (var pbkdf2 = new Rfc2898DeriveBytes(palavraPasse, sal, iteracoes))
                {
                    byte[] hashNovo = pbkdf2.GetBytes(hashOriginal.Length);

                    return Comparar(hashOriginal, hashNovo);
                }
            }
            catch (FormatException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        private static bool Comparar(byte[] a, byte[] b)
        {
            if (a.Length != b.Length)
            {
                return false;
            }

            int resultado = 0;

            for (int i = 0; i < a.Length; i++)
            {
                resultado |= a[i] ^ b[i];
            }

            return resultado == 0;
        }
    }
}
