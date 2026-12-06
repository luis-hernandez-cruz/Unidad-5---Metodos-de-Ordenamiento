using System;
using System.Collections.Generic;
using System.Text;

namespace Programa6_Matriculas
{
    public class ListaMatriculas
    {
        private Nodo cabeza;

        private class Nodo
        {
            public int Matricula;
            public Nodo Siguiente;

            public Nodo(int matricula)
            {
                Matricula = matricula;
            }
        }

        public void Agregar(int matricula)
        {
            Nodo nuevo = new Nodo(matricula);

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

        public void Limpiar()
        {
            cabeza = null;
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
                arreglo[indice] = actual.Matricula;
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
                Console.WriteLine("No hay matrículas registradas.");
                return;
            }

            int indice = 1;
            Nodo actual = cabeza;
            while (actual != null)
            {
                Console.WriteLine($"{indice}. {actual.Matricula}");
                actual = actual.Siguiente;
                indice++;
            }
        }
    }
}
