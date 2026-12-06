namespace Programa3_Numeros
{
    internal class Program
    {
        private const int CantidadElementos = 20;

        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            ListaEnteros listaOriginal = new ListaEnteros();

            Console.WriteLine("=== CLASIFICACIÓN DE NÚMEROS ===");
            Console.WriteLine($"1. Capturar {CantidadElementos} números enteros manualmente");
            Console.WriteLine($"2. Generar {CantidadElementos} números enteros aleatorios");
            Console.Write("Elige una opción (1 o 2): ");
            string opcion = (Console.ReadLine() ?? "").Trim();

            if (opcion == "2")
            {
                GenerarAleatorios(listaOriginal, CantidadElementos);
            }
            else
            {
                CapturarManual(listaOriginal, CantidadElementos);
            }

            listaOriginal.Mostrar("Datos Antes del Ordenamiento");

            int[] datos = listaOriginal.AArreglo();
            OrdenadorQuicksort quicksort = new OrdenadorQuicksort();
            quicksort.Ordenar(datos);

            ListaEnteros listaOrdenada = new ListaEnteros();
            listaOrdenada.DesdeArreglo(datos);
            listaOrdenada.Mostrar("Datos Después del Ordenamiento");

            Console.WriteLine("\n--- LLamadas y Comparaciones ---");
            Console.WriteLine($"Llamadas recursivas: {quicksort.LlamadasRecursivas}");
            Console.WriteLine($"Comparaciones realizadas: {quicksort.Comparaciones}");
        }

        private static void CapturarManual(ListaEnteros lista, int cantidad)
        {
            for (int i = 0; i < cantidad; i++)
            {
                int numero = LeerEntero($"Ingresa el entero #{i + 1} de {cantidad}: ");
                lista.Agregar(numero);
            }
        }

        private static void GenerarAleatorios(ListaEnteros lista, int cantidad)
        {
            Random rnd = new Random();
            for (int i = 0; i < cantidad; i++)
            {
                int numero = rnd.Next(-100, 101);
                lista.Agregar(numero);
            }
        }

        private static int LeerEntero(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out int valor))
                {
                    return valor;
                }
                Console.WriteLine("Entrada inválida. Ingresa un número entero.");
            }
        }
    }
}