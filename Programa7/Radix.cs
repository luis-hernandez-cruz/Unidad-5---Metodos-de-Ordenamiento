using System;
using System.Collections.Generic;
using System.Text;

namespace Programa7_Identificacion
{
    public class Radix
    {
        public void OrdenarAscendente(int[] datos)
        {
            if (datos == null || datos.Length <= 1)
            {
                return;
            }

            int maximo = ObtenerMaximo(datos);

            for (int exp = 1; maximo / exp > 0; exp *= 10)
            {
                OrdenarPorDigito(datos, exp);
            }
        }

        private int ObtenerMaximo(int[] datos)
        {
            int max = datos[0];
            for (int i = 1; i < datos.Length; i++)
            {
                if (datos[i] > max)
                {
                    max = datos[i];
                }
            }
            return max;
        }

        private void OrdenarPorDigito(int[] datos, int exp)
        {
            int n = datos.Length;
            int[,] cubetas = new int[10, n];
            int[] conteoPorCubeta = new int[10];

            for (int i = 0; i < n; i++)
            {
                int digito = (datos[i] / exp) % 10;
                int posicionEnCubeta = conteoPorCubeta[digito];
                cubetas[digito, posicionEnCubeta] = datos[i];
                conteoPorCubeta[digito]++;
            }
            
            int indiceSalida = 0;
            for (int d = 0; d < 10; d++)
            {
                for (int k = 0; k < conteoPorCubeta[d]; k++)
                {
                    datos[indiceSalida] = cubetas[d, k];
                    indiceSalida++;
                }
            }
        }
    }
}
