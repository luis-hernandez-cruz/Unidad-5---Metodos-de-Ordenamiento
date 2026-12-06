using Programa4_Ranking;
using System;
using System.Collections.Generic;
using System.Text;

namespace Programa4_Ranking
{
    public class OrdenadorRankingQuicksort
    {
        public int Comparaciones { get; private set; }
        public int Intercambios { get; private set; }

        public void ReiniciarMetricas()
        {
            Comparaciones = 0;
            Intercambios = 0;
        }

        public void OrdenarDescendente(Participante[] participantes)
        {
            ReiniciarMetricas();
            if (participantes == null || participantes.Length <= 1)
            {
                return;
            }

            QuicksortRecursivo(participantes, 0, participantes.Length - 1);
        }

        private void QuicksortRecursivo(Participante[] participantes, int bajo, int alto)
        {
            if (bajo < alto)
            {
                int indicePivote = ParticionarDescendente(participantes, bajo, alto);
                QuicksortRecursivo(participantes, bajo, indicePivote - 1);
                QuicksortRecursivo(participantes, indicePivote + 1, alto);
            }
        }

        private int ParticionarDescendente(Participante[] participantes, int bajo, int alto)
        {
            double pivote = participantes[alto].Puntuacion;
            int i = bajo - 1;

            for (int j = bajo; j < alto; j++)
            {
                Comparaciones++;
                if (participantes[j].Puntuacion >= pivote)
                {
                    i++;
                    Intercambiar(participantes, i, j);
                }
            }

            Intercambiar(participantes, i + 1, alto);
            return i + 1;
        }

        private void Intercambiar(Participante[] participantes, int a, int b)
        {
            if (a == b)
            {
                return;
            }

            Participante temp = participantes[a];
            participantes[a] = participantes[b];
            participantes[b] = temp;
            Intercambios++;
        }
    }
}
