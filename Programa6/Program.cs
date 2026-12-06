namespace Programa6_Matriculas
{
    internal class Program
    {
        private const int MinimoMatriculas = 15;

        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            ListaMatriculas listaMatriculas = new ListaMatriculas();
            ShellSort ordenador = new ShellSort();

            bool repetir;
            do
            {
                listaMatriculas.Limpiar();
                Console.WriteLine("\n=== ORGANIZACIÓN DE NÚMEROS DE MATRÍCULA ===");

                CapturarMatriculasManual(listaMatriculas);
                listaMatriculas.Mostrar("Matrículas Originales");

                int[] arreglo = listaMatriculas.AArreglo();
                ordenador.OrdenarAscendente(arreglo);

                ListaMatriculas listaOrdenada = new ListaMatriculas();
                listaOrdenada.DesdeArreglo(arreglo);
                listaOrdenada.Mostrar("Matrículas Ordenadas");

                repetir = PreguntarRepetir();
            } while (repetir);
        }

        private static void CapturarMatriculasManual(ListaMatriculas lista)
        {
            int cantidad = LeerEnteroMinimo(
                $"¿Cuántas matrículas deseas capturar? (mínimo {MinimoMatriculas}): ",
                MinimoMatriculas
            );

            for (int i = 0; i < cantidad; i++)
            {
                int matricula = LeerMatricula($"Ingresa la matrícula #{i + 1} de {cantidad}: ");
                lista.Agregar(matricula);
            }
        }

        private static int LeerEnteroMinimo(string mensaje, int minimo)
        {
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out int valor) && valor >= minimo)
                {
                    return valor;
                }
                Console.WriteLine($"Ingresa un número entero mayor o igual a {minimo}.");
            }
        }

        private static int LeerMatricula(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out int matricula) && matricula > 0)
                {
                    return matricula;
                }
                Console.WriteLine("Ingresa un número de matrícula entero positivo.");
            }
        }

        private static bool PreguntarRepetir()
        {
            while (true)
            {
                Console.Write("\n¿Deseas capturar otra secuencia de matrículas? (s/n): ");
                string respuesta = (Console.ReadLine() ?? "").Trim().ToLower();
                if (respuesta == "s" || respuesta == "si" || respuesta == "sí")
                {
                    return true;
                }
                if (respuesta == "n" || respuesta == "no")
                {
                    return false;
                }
                Console.WriteLine("Responde con 's' para sí o 'n' para no.");
            }
        }
    }
}