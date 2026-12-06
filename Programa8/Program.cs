namespace Programa8_Ventas
{
    internal class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            ListaVentas listaOriginal = new ListaVentas();

            Console.WriteLine("=== ORDENAMIENTO DE VENTAS POR FOLIO ===");
            int cantidad = LeerEnteroPositivo("¿Cuántos registros deseas generar?: ");

            GenerarVentasAleatorias(listaOriginal, cantidad);
            listaOriginal.Mostrar("Registros de Ventas Originales");

            Venta[] arreglo = listaOriginal.AArreglo();
            Radix radixSort = new Radix();
            radixSort.OrdenarPorFolio(arreglo);

            ListaVentas listaOrdenada = new ListaVentas();
            listaOrdenada.DesdeArreglo(arreglo);
            listaOrdenada.Mostrar("Registros de Ventas Ordenados");
        }

        private static void GenerarVentasAleatorias(ListaVentas lista, int cantidad)
        {
            string[] descripciones =
            {
                "2x Teclado mecánico",
                "1x Monitor 24 pulgadas",
                "3x Cable HDMI 2m",
                "1x Disco SSD 1 TB",
                "2x Mouse inalámbrico",
                "1x Webcam HD",
                "4x Memoria USB 64 GB",
                "1x Base para laptop"
            };

            Random rnd = new Random();

            for (int i = 0; i < cantidad; i++)
            {
                int folio = rnd.Next(1000, 99999);
                string descripcion = descripciones[i % descripciones.Length];
                double monto = Math.Round(rnd.NextDouble() * 4800.0 + 150.0, 2);
                lista.Agregar(folio, descripcion, monto);
            }
        }

        private static int LeerEnteroPositivo(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out int valor) && valor > 0)
                {
                    return valor;
                }
                Console.WriteLine("Ingresa un número entero mayor que 0.");
            }
        }
    }
}