using System;
using System.Collections.Generic;
using System.Text;

namespace Programa2_Inventario
{
    public class InventarioLista
    {
        private Nodo cabeza;

        private class Nodo
        {
            public Producto Dato;
            public Nodo Siguiente;

            public Nodo(Producto dato)
            {
                Dato = dato;
            }
        }

        public void Agregar(string nombre, double precio)
        {
            Nodo nuevo = new Nodo(new Producto(nombre, precio));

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

        public void CargarInventarioInicial()
        {
            Agregar("Teclado mecánico", 1250.00);
            Agregar("Mouse inalámbrico", 480.50);
            Agregar("Monitor 24 pulgadas", 3490.00);
            Agregar("Audífonos USB", 690.00);
            Agregar("Memoria USB 64 GB", 185.00);
            Agregar("Cable HDMI 2m", 140.00);
            Agregar("Webcam HD", 820.00);
            Agregar("Base para laptop", 550.00);
            Agregar("Disco SSD 1 TB", 1690.00);
            Agregar("Adaptador USB-C", 260.00);
        }

        public void OrdenarPorPrecioBurbuja()
        {
            if (cabeza == null || cabeza.Siguiente == null)
            {
                return;
            }

            bool huboIntercambio;
            Nodo limite = null;

            do
            {
                huboIntercambio = false;
                Nodo actual = cabeza;

                while (actual.Siguiente != limite)
                {
                    if (actual.Dato.Precio > actual.Siguiente.Dato.Precio)
                    {
                        Producto temp = actual.Dato;
                        actual.Dato = actual.Siguiente.Dato;
                        actual.Siguiente.Dato = temp;
                        huboIntercambio = true;
                    }

                    actual = actual.Siguiente;
                }

                limite = actual;
            } while (huboIntercambio);
        }

        public void MostrarProductos(string titulo)
        {
            Console.WriteLine($"\n--- {titulo} ---");
            if (cabeza == null)
            {
                Console.WriteLine("El inventario está vacío.");
                return;
            }

            int indice = 1;
            Nodo actual = cabeza;
            while (actual != null)
            {
                Console.WriteLine($"{indice}. {actual.Dato.Nombre} - ${actual.Dato.Precio:F2}");
                actual = actual.Siguiente;
                indice++;
            }
        }

        public Producto ObtenerMasBarato()
        {
            return cabeza?.Dato;
        }

        public Producto ObtenerMasCaro()
        {
            if (cabeza == null)
            {
                return null;
            }

            Nodo actual = cabeza;
            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }
            return actual.Dato;
        }
    }
}
