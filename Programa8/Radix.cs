using System;
using System.Collections.Generic;
using System.Text;

namespace Programa8_Ventas
{
    public class Radix
    {
        public void OrdenarPorFolio(Venta[] ventas)
        {
            if (ventas == null || ventas.Length <= 1)
            {
                return;
            }

            int folioMaximo = ObtenerFolioMaximo(ventas);

            for (int exp = 1; folioMaximo / exp > 0; exp *= 10)
            {
                OrdenarPorDigitoFolio(ventas, exp);
            }
        }

        private int ObtenerFolioMaximo(Venta[] ventas)
        {
            int max = ventas[0].Folio;
            for (int i = 1; i < ventas.Length; i++)
            {
                if (ventas[i].Folio > max)
                {
                    max = ventas[i].Folio;
                }
            }
            return max;
        }

        private void OrdenarPorDigitoFolio(Venta[] ventas, int exp)
        {
            int n = ventas.Length;
            Venta[,] cubetas = new Venta[10, n];
            int[] conteoPorCubeta = new int[10];

            for (int i = 0; i < n; i++)
            {
                int digito = (ventas[i].Folio / exp) % 10;
                int posicion = conteoPorCubeta[digito];
                cubetas[digito, posicion] = ventas[i];
                conteoPorCubeta[digito]++;
            }

            int indiceSalida = 0;
            for (int d = 0; d < 10; d++)
            {
                for (int k = 0; k < conteoPorCubeta[d]; k++)
                {
                    ventas[indiceSalida] = cubetas[d, k];
                    indiceSalida++;
                }
            }
        }
    }
}
