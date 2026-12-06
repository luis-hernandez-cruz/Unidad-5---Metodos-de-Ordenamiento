using System.Globalization;

namespace Programa4_Ranking
{
    internal class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            ListaParticipantes listaParticipantes = new ListaParticipantes();

            Console.WriteLine("=== RANKING DEPORTIVO ===");
            int cantidad = LeerEnteroPositivo("¿Cuántos participantes hay en el torneo?: ");

            for (int i = 0; i < cantidad; i++)
            {
                Console.Write($"Nombre del participante #{i + 1}: ");
                string nombre = (Console.ReadLine() ?? "").Trim();
                if (string.IsNullOrEmpty(nombre))
                {
                    nombre = $"Participante {i + 1}";
                }

                double puntuacion = LeerPuntuacion($"Puntuación de {nombre}: ");
                listaParticipantes.Agregar(nombre, puntuacion);
            }

            Participante[] arreglo = listaParticipantes.AArreglo();
            OrdenadorRankingQuicksort ordenador = new OrdenadorRankingQuicksort();
            ordenador.OrdenarDescendente(arreglo);

            ListaParticipantes rankingOrdenado = new ListaParticipantes();
            rankingOrdenado.DesdeArreglo(arreglo);

            rankingOrdenado.MostrarRanking("Ranking");

            Console.WriteLine("\n--- Comparaciones e Intercambios ---");
            Console.WriteLine($"Comparaciones realizadas: {ordenador.Comparaciones}");
            Console.WriteLine($"Intercambios realizados: {ordenador.Intercambios}");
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

        private static double LeerPuntuacion(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string entrada = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
                if (double.TryParse(entrada, NumberStyles.Any, CultureInfo.InvariantCulture, out double pts)
                    && pts >= 0.0)
                {
                    return pts;
                }
                Console.WriteLine("Ingresa una puntuación válida igual o mayor que 0.");
            }
        }
    }
}