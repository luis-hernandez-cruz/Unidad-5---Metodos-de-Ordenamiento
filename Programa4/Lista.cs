using Programa4_Ranking;
using System;
using System.Collections.Generic;
using System.Text;

namespace Programa4_Ranking
{
    public class ListaParticipantes
    {
        private Nodo cabeza;

        private class Nodo
        {
            public Participante Dato;
            public Nodo Siguiente;

            public Nodo(Participante dato)
            {
                Dato = dato;
            }
        }

        public void Agregar(string nombre, double puntuacion)
        {
            Nodo nuevo = new Nodo(new Participante(nombre, puntuacion));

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

        public Participante[] AArreglo()
        {
            Participante[] arreglo = new Participante[Contar()];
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

        public void DesdeArreglo(Participante[] arreglo)
        {
            cabeza = null;
            for (int i = 0; i < arreglo.Length; i++)
            {
                Agregar(arreglo[i].Nombre, arreglo[i].Puntuacion);
            }
        }

        public void MostrarRanking(string titulo)
        {
            Console.WriteLine($"\n--- {titulo} ---");
            if (cabeza == null)
            {
                Console.WriteLine("No hay participantes registrados.");
                return;
            }

            int posicion = 1;
            Nodo actual = cabeza;
            while (actual != null)
            {
                Console.WriteLine($"#{posicion} | {actual.Dato.Nombre} - {actual.Dato.Puntuacion:F2} pts");
                actual = actual.Siguiente;
                posicion++;
            }
        }
    }
}
