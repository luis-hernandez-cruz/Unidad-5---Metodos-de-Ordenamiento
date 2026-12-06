using System;
using System.Collections.Generic;
using System.Text;

namespace Programa3_Numeros
{
    public class ListaEnteros
    {
        private Nodo cabeza;

        private class Nodo
        {
            public int Valor;
            public Nodo Siguiente;

            public Nodo(int valor)
            {
                Valor = valor;
            }
        }

        public void Agregar(int valor)
        {
            Nodo nuevo = new Nodo(valor);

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
                arreglo[indice] = actual.Valor;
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
                Console.WriteLine("Lista vacía.");
                return;
            }

            Nodo actual = cabeza;
            int posicion = 1;
            while (actual != null)
            {
                Console.Write($"[{posicion}: {actual.Valor}] ");
                actual = actual.Siguiente;
                posicion++;
            }
            Console.WriteLine();
        }
    }

    public class OrdenadorQuicksort
    {
        public int Comparaciones { get; private set; }
        public int LlamadasRecursivas { get; private set; }

        public void ReiniciarMetricas()
        {
            Comparaciones = 0;
            LlamadasRecursivas = 0;
        }

        public void Ordenar(int[] datos)
        {
            ReiniciarMetricas();
            if (datos == null || datos.Length <= 1)
            {
                return;
            }

            QuicksortRecursivo(datos, 0, datos.Length - 1);
        }

        private void QuicksortRecursivo(int[] datos, int bajo, int alto)
        {
            LlamadasRecursivas++;

            if (bajo < alto)
            {
                int indicePivote = Particionar(datos, bajo, alto);
                QuicksortRecursivo(datos, bajo, indicePivote - 1);
                QuicksortRecursivo(datos, indicePivote + 1, alto);
            }
        }

        private int Particionar(int[] datos, int bajo, int alto)
        {
            int pivote = datos[alto];
            int i = bajo - 1;

            for (int j = bajo; j < alto; j++)
            {
                Comparaciones++;
                if (datos[j] <= pivote)
                {
                    i++;
                    Intercambiar(datos, i, j);
                }
            }

            Intercambiar(datos, i + 1, alto);
            return i + 1;
        }

        private void Intercambiar(int[] datos, int a, int b)
        {
            if (a == b)
            {
                return;
            }

            int temp = datos[a];
            datos[a] = datos[b];
            datos[b] = temp;
        }
    }
}