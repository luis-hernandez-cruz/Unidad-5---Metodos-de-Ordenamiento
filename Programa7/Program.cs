namespace Programa7_Identificacion
{
    internal class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            ListaIdentificaciones listaOriginal = new ListaIdentificaciones();

            Console.WriteLine("=== ORDENAMIENTO DE IDENTIFICACIONES ===");
            Console.WriteLine("1. Capturar números enteros no negativos");
            Console.WriteLine("2. Generar números enteros no negativos");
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

            listaOriginal.Mostrar("Números Originales");

            int[] arreglo = listaOriginal.AArreglo();
            Radix radixSort = new Radix();
            radixSort.OrdenarAscendente(arreglo);

            ListaIdentificaciones listaOrdenada = new ListaIdentificaciones();
            listaOrdenada.DesdeArreglo(arreglo);
            listaOrdenada.Mostrar("Números Ordenados");
        }

        private static void CapturarManual(ListaIdentificaciones lista)
        {
            int cantidad = LeerEnteroPositivo("¿Cuántos números deseas capturar?: ");

            for (int i = 0; i < cantidad; i++)
            {
                int numero = LeerEnteroNoNegativo($"Ingresa el número #{i + 1} ");
                lista.Agregar(numero);
            }
        }

        private static void GenerarAleatorios(ListaIdentificaciones lista)
        {
            int cantidad = LeerEnteroPositivo("¿Cuántos números generar?: ");
            Random rnd = new Random();

            for (int i = 0; i < cantidad; i++)
            {
                int numero = rnd.Next(0, 100000);
                lista.Agregar(numero);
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

        private static int LeerEnteroNoNegativo(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out int valor) && valor >= 0)
                {
                    return valor;
                }
                Console.WriteLine("Ingresa un número entero igual o mayor que 0.");
            }
        }
    }
}