using System;
using System.Collections.Generic;
using System.Text;

namespace Programa2_Inventario
{
    public class Producto
    {
        public string Nombre;
        public double Precio;

        public Producto(string nombre, double precio)
        {
            Nombre = nombre;
            Precio = precio;
        }
    }
}
