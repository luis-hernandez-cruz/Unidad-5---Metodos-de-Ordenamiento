using Programa1_Calificaciones;
using System;
using System.Collections.Generic;
using System.Text;

namespace Programa1_Calificaciones
{
    public class ListaCalificaciones
    {
        private Nodo cabeza;

        private class Nodo
        {
            public Estudiante Dato;
            public Nodo Siguiente;

            public Nodo(Estudiante dato)
            {
                Dato = dato;
            }
        }

        public void Agregar(string nombre, double calificacion)
        {
            Nodo nuevo = new Nodo(new Estudiante(nombre, calificacion));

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

        public ListaCalificaciones Clonar()
        {
            ListaCalificaciones copia = new ListaCalificaciones();
            Nodo actual = cabeza;
            while (actual != null)
            {
                copia.Agregar(actual.Dato.Nombre, actual.Dato.Calif);
                actual = actual.Siguiente;
            }
            return copia;
        }

        public void Mostrar(string titulo)
        {
            Console.WriteLine($"\n--- {titulo} ---");
            if (cabeza == null)
            {
                Console.WriteLine("No hay calificaciones registradas.");
                return;
            }

            int indice = 1;
            Nodo actual = cabeza;
            while (actual != null)
            {
                Console.WriteLine($"{indice}. {actual.Dato.Nombre}: {actual.Dato.Calif:F2}");
                actual = actual.Siguiente;
                indice++;
            }
        }

        public (int comparaciones, int intercambios) OrdenarBurbuja(bool ascendente)
        {
            int comparaciones = 0;
            int intercambios = 0;

            if (cabeza == null || cabeza.Siguiente == null)
            {
                return (comparaciones, intercambios);
            }

            bool huboIntercambio;
            Nodo limite = null;

            do
            {
                huboIntercambio = false;
                Nodo actual = cabeza;

                while (actual.Siguiente != limite)
                {
                    comparaciones++;
                    double calActual = actual.Dato.Calif;
                    double calSiguiente = actual.Siguiente.Dato.Calif;

                    bool debeIntercambiar = ascendente
                        ? (calActual > calSiguiente)
                        : (calActual < calSiguiente);

                    if (debeIntercambiar)
                    {
                        Estudiante temp = actual.Dato;
                        actual.Dato = actual.Siguiente.Dato;
                        actual.Siguiente.Dato = temp;

                        intercambios++;
                        huboIntercambio = true;
                    }

                    actual = actual.Siguiente;
                }

                limite = actual;
            } while (huboIntercambio);

            return (comparaciones, intercambios);
        }
    }

}
