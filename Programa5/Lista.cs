using Programa5_Tiempos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Programa5_Tiempos
{
    public class ListaTiempos
    {
        private Nodo cabeza;

        private class Nodo
        {
            public MedicionTiempo Dato;
            public Nodo Siguiente;

            public Nodo(MedicionTiempo dato)
            {
                Dato = dato;
            }
        }

        public void Agregar(string nombrePrograma, double tiempoMs)
        {
            Nodo nuevo = new Nodo(new MedicionTiempo(nombrePrograma, tiempoMs));

            if (cabeza == null)
            {
                cabeza = nuevo;
                return;
            }

            Nodo actual = cabeza;
            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }
            actual.Siguiente = nuevo;
        }

        public int Contar()
        {
            int total = 0;
            Nodo actual = cabeza;
            while (actual != null)
            {
                total++;
                actual = actual.Siguiente;
            }
            return total;
        }

        public MedicionTiempo[] AArreglo()
        {
            MedicionTiempo[] arreglo = new MedicionTiempo[Contar()];
            int indice = 0;
            Nodo actual = cabeza;
            while (actual != null)
            {
                arreglo[indice] = actual.Dato;
                actual = actual.Siguiente;
                indice++;
            }
            return arreglo;
        }

        public void DesdeArreglo(MedicionTiempo[] arreglo)
        {
            cabeza = null;
            for (int i = 0; i < arreglo.Length; i++)
            {
                Agregar(arreglo[i].NombrePrograma, arreglo[i].TiempoMs);
            }
        }

        public void Mostrar(string titulo)
        {
            Console.WriteLine($"\n--- {titulo} ---");
            if (cabeza == null)
            {
                Console.WriteLine("No hay mediciones registradas.");
                return;
            }

            int indice = 1;
            Nodo actual = cabeza;
            while (actual != null)
            {
                Console.WriteLine($"{indice}. {actual.Dato.NombrePrograma}: {actual.Dato.TiempoMs:F3} ms");
                actual = actual.Siguiente;
                indice++;
            }
        }
    }

    public class OrdenadorShellSort
    {
        public int Comparaciones { get; private set; }
        public int Movimientos { get; private set; }

        public void ReiniciarMetricas()
        {
            Comparaciones = 0;
            Movimientos = 0;
        }

        public void OrdenarAscendente(MedicionTiempo[] mediciones)
        {
            ReiniciarMetricas();
            if (mediciones == null || mediciones.Length <= 1)
            {
                return;
            }

            int n = mediciones.Length;

            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    MedicionTiempo temporal = mediciones[i];
                    int j = i;

                    while (j >= gap)
                    {
                        Comparaciones++;
                        if (mediciones[j - gap].TiempoMs > temporal.TiempoMs)
                        {
                            mediciones[j] = mediciones[j - gap];
                            Movimientos++;
                            j -= gap;
                        }
                        else
                        {
                            break;
                        }
                    }

                    mediciones[j] = temporal;
                    Movimientos++;
                }
            }
        }
    }
}
