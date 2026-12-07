using System.Globalization;

namespace Programa5_Tiempos
{
    internal class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            ListaTiempos listaOriginal = new ListaTiempos();

            Console.WriteLine("=== ORDENAMIENTO DE TIEMPOS DE EJECUCIÓN ===");
            Console.WriteLine("1. Capturar mediciones manualmente");
            Console.WriteLine("2. Generar mediciones aleatorias");
            Console.Write("Elige una opción (1 o 2): ");
            string opcion = (Console.ReadLine() ?? "").Trim();

            if (opcion == "2")
            {
                GenerarAleatorios(listaOriginal);
            }
            else
            {
                CapturarManual(listaOriginal);
            }

            listaOriginal.Mostrar("Lista Original de Tiempos");

            MedicionTiempo[] arreglo = listaOriginal.AArreglo();
            OrdenadorShellSort shellSort = new OrdenadorShellSort();
            shellSort.OrdenarAscendente(arreglo);

            ListaTiempos listaOrdenada = new ListaTiempos();
            listaOrdenada.DesdeArreglo(arreglo);
            listaOrdenada.Mostrar("Lista Ordenada por Tiempo");

            Console.WriteLine("\n--- Comparaciones y Movimientos ---");
            Console.WriteLine($"Comparaciones realizadas: {shellSort.Comparaciones}");
            Console.WriteLine($"Movimientos realizados: {shellSort.Movimientos}");
        }

        private static void CapturarManual(ListaTiempos lista)
        {
            int cantidad = LeerEnteroPositivo("¿Cuántas mediciones desea capturar?: ");

            for (int i = 0; i < cantidad; i++)
            {
                Console.Write($"Nombre del programa #{i + 1}: ");
                string nombre = (Console.ReadLine() ?? "").Trim();
                if (string.IsNullOrEmpty(nombre))
                {
                    nombre = $"Programa_{i + 1}";
                }

                double tiempo = LeerTiempo($"Tiempo de ejecución en ms de {nombre}: ");
                lista.Agregar(nombre, tiempo);
            }
        }

        private static void GenerarAleatorios(ListaTiempos lista)
        {
            string[] programas =
            {
                "OrdenarBurbuja", "BusquedaBinaria", "CargaInventario",
                "ExportarReporte", "ValidarDatos", "GenerarIndice",
                "SincronizarCache", "FiltrarRegistros", "CalcularEstadisticas", "CompactarMemoria"
            };

            int cantidad = LeerEnteroPositivo("¿Cuántas mediciones desea generar?: ");
            Random rnd = new Random();

            for (int i = 0; i < cantidad; i++)
            {
                string nombre = $"{programas[i % programas.Length]}_#{i + 1}";
                double tiempo = Math.Round(rnd.NextDouble() * 490.0 + 10.0, 3);
                lista.Agregar(nombre, tiempo);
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

        private static double LeerTiempo(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string entrada = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
                if (double.TryParse(entrada, NumberStyles.Any, CultureInfo.InvariantCulture, out double tiempo)
                    && tiempo >= 0.0)
                {
                    return tiempo;
                }
                Console.WriteLine("Ingresa un tiempo válido igual o mayor que 0.");
            }
        }
    }
}