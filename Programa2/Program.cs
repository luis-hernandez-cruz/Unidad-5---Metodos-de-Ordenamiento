using System.Globalization;

namespace Programa2_Inventario
{
    internal class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            InventarioLista inventario = new InventarioLista();

            Console.WriteLine("=== ORDENAMIENTO DE INVENTARIO POR PRECIO ===");
            Console.WriteLine("1. Usar inventario base (10 productos)");
            Console.WriteLine("2. Usar inventario base y agregar productos extra");
            Console.Write("Elige una opción (1 o 2): ");
            string opcion = (Console.ReadLine() ?? "").Trim();

            inventario.CargarInventarioInicial();

            if (opcion == "2")
            {
                AgregarProductosExtra(inventario);
            }

            while (inventario.Contar() < 10)
            {
                Console.WriteLine("Se requieren al menos 10 productos en el inventario.");
                AgregarProductosExtra(inventario);
            }

            inventario.MostrarProductos("Inventario Original");

            inventario.OrdenarPorPrecioBurbuja();
            inventario.MostrarProductos("Inventario Ordenado por Precio");

            MostrarExtremos(inventario);
        }

        private static void AgregarProductosExtra(InventarioLista inventario)
        {
            int cantidad = LeerEnteroNoNegativo("¿Cuántos productos adicionales deseas registrar?: ");
            for (int i = 0; i < cantidad; i++)
            {
                Console.Write($"Nombre del producto #{i + 1}: ");
                string nombre = (Console.ReadLine() ?? "").Trim();
                if (string.IsNullOrEmpty(nombre))
                {
                    nombre = $"Producto {inventario.Contar() + 1}";
                }

                double precio = LeerPrecio($"Precio de {nombre}: ");
                inventario.Agregar(nombre, precio);
            }
        }

        private static void MostrarExtremos(InventarioLista inventario)
        {
            while (true)
            {
                Console.WriteLine("\n--- Consulta de Extremos (Lista Ordenada) ---");
                Console.WriteLine("1. Ver producto más barato");
                Console.WriteLine("2. Ver producto más caro");
                Console.WriteLine("3. Ver ambos");
                Console.WriteLine("4. Salir");
                Console.Write("Elige una opción: ");
                string eleccion = (Console.ReadLine() ?? "").Trim();

                if (eleccion == "1")
                {
                    Producto barato = inventario.ObtenerMasBarato();
                    if (barato != null)
                    {
                        Console.WriteLine($"Más barato: {barato.Nombre} (${barato.Precio:F2})");
                    }
                }
                else if (eleccion == "2")
                {
                    Producto caro = inventario.ObtenerMasCaro();
                    if (caro != null)
                    {
                        Console.WriteLine($"Más caro: {caro.Nombre} (${caro.Precio:F2})");
                    }
                }
                else if (eleccion == "3")
                {
                    Producto barato = inventario.ObtenerMasBarato();
                    Producto caro = inventario.ObtenerMasCaro();
                    if (barato != null && caro != null)
                    {
                        Console.WriteLine($"Más barato: {barato.Nombre} (${barato.Precio:F2})");
                        Console.WriteLine($"Más caro: {caro.Nombre} (${caro.Precio:F2})");
                    }
                }
                else if (eleccion == "4")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Opción no válida.");
                }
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
                Console.WriteLine("Ingresa un número entero igual o mayor que cero.");
            }
        }

        private static double LeerPrecio(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string entrada = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
                if (double.TryParse(entrada, NumberStyles.Any, CultureInfo.InvariantCulture, out double precio)
                    && precio >= 0.0)
                {
                    return precio;
                }
                Console.WriteLine("Ingresa un precio válido igual o mayor que cero.");
            }
        }
    }
}