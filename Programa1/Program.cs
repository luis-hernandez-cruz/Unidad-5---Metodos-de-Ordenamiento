using System;
using System.Globalization;

namespace Programa1_Calificaciones
{
    
    
    internal class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            ListaCalificaciones listaOriginal = new ListaCalificaciones();

            Console.WriteLine("=== ORDENAMIENTO Y ESTADÍSTICAS ===");
            Console.WriteLine("1. Capturar nombres y calificaciones");
            Console.WriteLine("2. Generar calificaciones aleatorias");
            Console.Write("Elige una opción (1 o 2): ");
            string opcionCaptura = (Console.ReadLine() ?? "").Trim();

            if (opcionCaptura == "2")
            {
                GenerarAleatorios(listaOriginal);
            }
            else
            {
                CapturarManual(listaOriginal);
            }

            Console.WriteLine("\n¿Cómo deseas ordenar?");
            Console.WriteLine("1. Ascendente (menor a mayor)");
            Console.WriteLine("2. Descendente (mayor a menor)");
            Console.Write("Elige una opción (1 o 2): ");
            string opcionOrden = (Console.ReadLine() ?? "").Trim();
            bool ascendente = opcionOrden != "2";

            listaOriginal.Mostrar("Lista Original");

            ListaCalificaciones listaOrdenada = listaOriginal.Clonar();
            var metricas = listaOrdenada.OrdenarBurbuja(ascendente);

            string etiquetaOrden = ascendente
                ? "Lista Ordenada (Menor a Mayor)"
                : "Lista Ordenada (Mayor a Menor)";
            listaOrdenada.Mostrar(etiquetaOrden);

            Console.WriteLine("\n--- Comparaciones e Intercambios ---");
            Console.WriteLine($"Comparaciones: {metricas.comparaciones}");
            Console.WriteLine($"Intercambios: {metricas.intercambios}");
        }

        private static void CapturarManual(ListaCalificaciones lista)
        {
            int cantidad = LeerEnteroPositivo("¿Cuántos estudiantes desea capturar?: ");

            for (int i = 0; i < cantidad; i++)
            {
                Console.Write($"Nombre del estudiante #{i + 1}: ");
                string nombre = (Console.ReadLine() ?? "").Trim();
                if (string.IsNullOrEmpty(nombre))
                {
                    nombre = $"Estudiante {i + 1}";
                }

                double calificacion = LeerCalificacion($"Calificación de {nombre} (0 - 100): ");
                lista.Agregar(nombre, calificacion);
            }
        }

        private static void GenerarAleatorios(ListaCalificaciones lista)
        {
            string[] nombres =
            {
                "Ana", "Luis", "Sofía", "Carlos", "Valeria",
                "Diego", "Fernanda", "Mateo", "Camila", "Jorge"
            };

            int cantidad = LeerEnteroPositivo("¿Cuántas calificaciones desea generar?: ");
            Random rnd = new Random();

            for (int i = 0; i < cantidad; i++)
            {
                string nombre = $"{nombres[i % nombres.Length]} #{i + 1}";
                double calificacion = Math.Round(rnd.NextDouble() * 50.0 + 50.0, 2);
                lista.Agregar(nombre, calificacion);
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

        private static double LeerCalificacion(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string entrada = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
                if (double.TryParse(entrada, NumberStyles.Any, CultureInfo.InvariantCulture, out double cal)
                    && cal >= 0.0 && cal <= 100.0)
                {
                    return cal;
                }
                Console.WriteLine("Ingresa una calificación válida entre 0 y 100.");
            }
        }
    }
}