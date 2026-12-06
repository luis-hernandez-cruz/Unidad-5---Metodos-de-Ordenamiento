using System;
using System.Collections.Generic;
using System.Text;

namespace Programa6_Matriculas
{
    public class ShellSort
    {
        public void OrdenarAscendente(int[] matriculas)
        {
            if (matriculas == null || matriculas.Length <= 1)
            {
                return;
            }

            int n = matriculas.Length;

            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    int temporal = matriculas[i];
                    int j = i;

                    while (j >= gap && matriculas[j - gap] > temporal)
                    {
                        matriculas[j] = matriculas[j - gap];
                        j -= gap;
                    }

                    matriculas[j] = temporal;
                }
            }
        }
    }
}
