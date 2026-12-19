using System;
using System.Globalization;

namespace TecnoPuntoInventario
{
    public class Producto
    {
        // Campos privados encapsulados (no se usan variables públicas)
        private string _codigo = string.Empty;
        private string _nombre = string.Empty;
        private decimal _precio;
        private int _cantidad;

        public string Codigo
        {
            get => _codigo;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El código del producto no puede estar vacío.");

                _codigo = value.Trim();
            }
        }

        public string Nombre
        {
            get => _nombre;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El nombre del producto no puede estar vacío.");

                _nombre = value.Trim();
            }
        }

        public decimal Precio
        {
            get => _precio;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("El precio debe ser mayor que 0.");

                _precio = value;
            }
        }

        public int Cantidad
        {
            get => _cantidad;
            set
            {
                if (value < 0)
                    throw new ArgumentException("La cantidad no puede ser negativa.");

                _cantidad = value;
            }
        }

        // Propiedad de solo lectura
        public decimal ValorTotal => Precio * Cantidad;

        public Producto(string codigo, string nombre, decimal precio, int cantidad)
        {
            Codigo = codigo;
            Nombre = nombre;
            Precio = precio;
            Cantidad = cantidad;
        }

        public void MostrarInfo()
        {
            Console.WriteLine($"Código: {Codigo} | Nombre: {Nombre} | Precio: {Precio:C} | Cantidad: {Cantidad} | Valor Total: {ValorTotal:C}");
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Control de Inventario - TecnoPunto ===\n");

            // Variables separadas (sin arreglos ni colecciones)
            Producto? producto1 = RegistrarProducto(1);
            Producto? producto2 = RegistrarProducto(2);
            Producto? producto3 = RegistrarProducto(3);

            Console.WriteLine("\n=== Resumen de productos registrados ===");
            MostrarProductoSeguro(producto1, 1);
            MostrarProductoSeguro(producto2, 2);
            MostrarProductoSeguro(producto3, 3);
        }

        private static Producto? RegistrarProducto(int numero)
        {
            Console.WriteLine($"--- Producto #{numero} ---");

            Console.Write("Código: ");
            string codigo = Console.ReadLine() ?? string.Empty;

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine() ?? string.Empty;

            Console.Write("Precio: ");
            string precioTexto = Console.ReadLine() ?? string.Empty;

            Console.Write("Cantidad: ");
            string cantidadTexto = Console.ReadLine() ?? string.Empty;

            // Validar formato numérico antes de instanciar
            if (!decimal.TryParse(precioTexto, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal precio))
            {
                Console.WriteLine("Error: el precio debe ser un número válido.\n");
                return null;
            }

            if (!int.TryParse(cantidadTexto, NumberStyles.Integer, CultureInfo.CurrentCulture, out int cantidad))
            {
                Console.WriteLine("Error: la cantidad debe ser un número entero válido.\n");
                return null;
            }

            try
            {
                Producto producto = new Producto(codigo, nombre, precio, cantidad);
                Console.WriteLine("Producto registrado correctamente.\n");
                return producto;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error de validación: {ex.Message}\n");
                return null;
            }
        }

        private static void MostrarProductoSeguro(Producto? producto, int numero)
        {
            if (producto is null)
            {
                Console.WriteLine($"Producto #{numero}: No registrado por datos inválidos.");
                return;
            }

            producto.MostrarInfo();
        }
    }
}

