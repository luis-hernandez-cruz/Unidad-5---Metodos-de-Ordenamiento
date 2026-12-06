using System;
using System.Collections.Generic;
using System.Text;

namespace Programa7_Identificacion
{
    public class ListaIdentificaciones
    {
        private Nodo cabeza;

        private class Nodo
        {
            public int Identificacion;
            public Nodo Siguiente;

            public Nodo(int identificacion)
            {
                Identificacion = identificacion;
            }
        }

        public void Agregar(int identificacion)
        {
            Nodo nuevo = new Nodo(identificacion);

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

        public int[] AArreglo()
        {
            int[] arreglo = new int[Contar()];
            int indice = 0;
            Nodo actual = cabeza;
            while (actual != null)
            {
                arreglo[indice] = actual.Identificacion;
                actual = actual.Siguiente;
                indice++;
            }
            return arreglo;
        }

        public void DesdeArreglo(int[] arreglo)
        {
            cabeza = null;
            for (int i = 0; i < arreglo.Length; i++)
            {
                Agregar(arreglo[i]);
            }
        }

        public void Mostrar(string titulo)
        {
            Console.WriteLine($"\n--- {titulo} ---");
            if (cabeza == null)
            {
                Console.WriteLine("No hay números de identificación registrados.");
                return;
            }

            int indice = 1;
            Nodo actual = cabeza;
            while (actual != null)
            {
                Console.WriteLine($"{indice}. {actual.Identificacion}");
                actual = actual.Siguiente;
                indice++;
            }
        }
    }
}
