using System;
using System.Collections.Generic;
using System.Text;

namespace Programa8_Ventas
{
    public class ListaVentas
    {
        private Nodo cabeza;

        private class Nodo
        {
            public Venta Dato;
            public Nodo Siguiente;

            public Nodo(Venta dato)
            {
                Dato = dato;
            }
        }

        public void Agregar(int folio, string descripcion, double monto)
        {
            Nodo nuevo = new Nodo(new Venta(folio, descripcion, monto));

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

        public Venta[] AArreglo()
        {
            Venta[] arreglo = new Venta[Contar()];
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

        public void DesdeArreglo(Venta[] arreglo)
        {
            cabeza = null;
            for (int i = 0; i < arreglo.Length; i++)
            {
                Agregar(arreglo[i].Folio, arreglo[i].Descripcion, arreglo[i].Monto);
            }
        }

        public void Mostrar(string titulo)
        {
            Console.WriteLine($"\n--- {titulo} ---");
            if (cabeza == null)
            {
                Console.WriteLine("No hay registros de ventas.");
                return;
            }

            int indice = 1;
            Nodo actual = cabeza;
            while (actual != null)
            {
                Console.WriteLine(
                    $"{indice}. Folio #{actual.Dato.Folio} | {actual.Dato.Descripcion} | Total: ${actual.Dato.Monto:F2}"
                );
                actual = actual.Siguiente;
                indice++;
            }
        }
    }
}
