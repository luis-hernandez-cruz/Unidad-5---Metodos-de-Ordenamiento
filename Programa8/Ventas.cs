using System;
using System.Collections.Generic;
using System.Text;

namespace Programa8_Ventas
{
    public class Venta
    {
        public int Folio;
        public string Descripcion;
        public double Monto;

        public Venta(int folio, string descripcion, double monto)
        {
            Folio = folio;
            Descripcion = descripcion;
            Monto = monto;
        }
    }
}
