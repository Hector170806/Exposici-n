using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Expo
{
    using System;
    class ProgramaTienda
    {
        // Variables globales
        public static string nombreProducto;
        public static int cantidad;
        public static double precioUnitario;
        public static double tipoCambio = 3.50;

        public static double totalSinDescuento = 0;
        public static string productoMasVendido = "";
        public static int mayorCantidad = 0;
        public static string productoMasCaro = "";
        public static double mayorPrecio = 0;

        // -------------------- 1ra Parte --------------------
        public static void RegistrarProductos()
        {
            string continuar = "s";

            Console.WriteLine("--- REGISTRO DE VENTAS ---");

            while (continuar == "s" || continuar == "S")
            {
                Console.Write("Ingrese el nombre del producto: ");
                nombreProducto = Console.ReadLine();

                Console.Write("Ingrese la cantidad comprada: ");
                cantidad = int.Parse(Console.ReadLine());

                Console.Write("Ingrese el precio unitario (S/): ");
                precioUnitario = double.Parse(Console.ReadLine());

                // Acumular el total
                totalSinDescuento += cantidad * precioUnitario;

                // Determinar producto más vendido
                if (cantidad > mayorCantidad)
                {
                    mayorCantidad = cantidad;
                    productoMasVendido = nombreProducto;
                }

                // Determinar producto más caro
                if (precioUnitario > mayorPrecio)
                {
                    mayorPrecio = precioUnitario;
                    productoMasCaro = nombreProducto;
                }

                Console.Write("¿Desea ingresar otro producto? (s/n): ");
                continuar = Console.ReadLine();
            }
        }

        // -------------------- 2da Parte --------------------
        public static double CalcularDescuentoYTotales()
        {
            double descuento = 0;
            double totalConDescuento = 0;

            // Calcular descuento según el total acumulado
            if (totalSinDescuento >= 500)
            {
                descuento = totalSinDescuento * 0.10;
            }
            else if (totalSinDescuento >= 200)
            {
                descuento = totalSinDescuento * 0.05;
            }
            else
            {
                descuento = 0;
            }

            totalConDescuento = totalSinDescuento - descuento;

            // Mostrar resultados
            Console.WriteLine("\n--- RESULTADOS DE LA COMPRA ---");
            Console.WriteLine($"Total sin descuento: S/ {totalSinDescuento:F2}");
            Console.WriteLine($"Descuento aplicado: S/ {descuento:F2}");
            Console.WriteLine($"Total con descuento: S/ {totalConDescuento:F2}");

            return totalConDescuento; // Para usarlo en 3ra parte
        }

        // -------------------- 3ra Parte --------------------
        public static void MostrarTotalesEnDolares(double totalConDescuento)
        {
            double totalDolares = totalConDescuento / tipoCambio;

            Console.WriteLine($"\n--- CONVERSIÓN A DÓLARES ---");
            Console.WriteLine($"Tipo de cambio: S/ {tipoCambio:F2}");
            Console.WriteLine($"Total final en soles: S/ {totalConDescuento:F2}");
            Console.WriteLine($"Total final en dólares: $ {totalDolares:F2}");

            // Mostrar productos más vendido y más caro
            Console.WriteLine("\n--- ESTADÍSTICAS DE PRODUCTOS ---");
            Console.WriteLine($"Producto más vendido: {productoMasVendido} (Cantidad: {mayorCantidad})");
            Console.WriteLine($"Producto más caro: {productoMasCaro} (Precio unitario: S/ {mayorPrecio:F2})");

            Console.WriteLine("\n--- FIN DEL PROGRAMA ---");
        }

        // -------------------- Main --------------------
        static void Main()
        {
            RegistrarProductos();                 // Parte 1
            double totalConDescuento = CalcularDescuentoYTotales();  // Parte 2
            MostrarTotalesEnDolares(totalConDescuento);              // Parte 3
        }
    }

}

