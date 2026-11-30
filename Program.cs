using LaboratorioProductoInventario.Models;
using LaboratorioProductoInventario.Services;

namespace LaboratorioProductoInventario;

internal class Program
{
    static void Main(string[] args)
    {
        Inventario inventario = new Inventario();
        bool ejecutando = true;

        do
        {
            Console.WriteLine("\n==================================================");
            Console.WriteLine("       SISTEMA DE GESTIÓN DE INVENTARIO (LAB 5.10)");
            Console.WriteLine("==================================================");
            Console.WriteLine("1. Registrar producto");
            Console.WriteLine("2. Listar productos");
            Console.WriteLine("3. Buscar producto por código");
            Console.WriteLine("4. Actualizar precio");
            Console.WriteLine("5. Agregar existencias");
            Console.WriteLine("6. Consultar valor total del inventario");
            Console.WriteLine("0. Salir");
            Console.WriteLine("--------------------------------------------------");
            Console.Write("Seleccione una opción (0-6): ");

            // Optimización del profesor: byte (1 byte)
            if (!byte.TryParse(Console.ReadLine() ?? "", out byte opcion))
            {
                Console.WriteLine(">> Error: Ingrese un número de opción válido.");
                Pausar();
                continue;
            }

            switch (opcion)
            {
                case 1:
                    ProcesarRegistro(inventario);
                    break;

                case 2:
                    inventario.ListarProductos();
                    Pausar();
                    break;

                case 3:
                    ProcesarBusqueda(inventario);
                    break;

                case 4:
                    ProcesarActualizacionPrecio(inventario);
                    break;

                case 5:
                    ProcesarAgregarExistencias(inventario);
                    break;

                case 6:
                    Console.WriteLine($"\n>> Valor Financiero Total en Almacén: RD$ {inventario.ObtenerGranTotalInventario():N2}");
                    Pausar();
                    break;

                case 0:
                    Console.WriteLine("\n>> Cerrando el sistema de inventario. ¡Hasta luego!");
                    ejecutando = false;
                    break;

                default:
                    Console.WriteLine("\n>> Error: Opción no reconocida. Seleccione entre 0 y 6.");
                    Pausar();
                    break;
            }

        } while (ejecutando);
    }

    private static void ProcesarRegistro(Inventario inv)
    {
        Console.WriteLine("\n--- Registro de Nuevo Producto ---");
        string codigo = CapturarTexto("Código del producto: ");
        string nombre = CapturarTexto("Nombre descriptivo: ");
        decimal precio = CapturarDecimal("Precio unitario: RD$ ");
        int cantidad = CapturarEntero("Cantidad inicial en stock: ");

        try
        {
            Producto nuevo = new Producto(codigo, nombre, precio, cantidad);
            inv.AgregarProducto(nuevo);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($">> Error de validación: {ex.Message}");
        }
        Pausar();
    }

    private static void ProcesarBusqueda(Inventario inv)
    {
        string codigo = CapturarTexto("\nIngrese el código del producto a buscar: ");
        Producto? prod = inv.BuscarPorCodigo(codigo);

        if (prod != null)
        {
            Console.WriteLine("\n>> Producto encontrado:");
            prod.MostrarInformacion();
        }
        else
        {
            Console.WriteLine($">> Resultado: El producto con código '{codigo}' no existe en el sistema.");
        }
        Pausar();
    }

    private static void ProcesarActualizacionPrecio(Inventario inv)
    {
        string codigo = CapturarTexto("\nIngrese el código del producto a actualizar precio: ");
        Producto? prod = inv.BuscarPorCodigo(codigo);

        if (prod == null)
        {
            Console.WriteLine(">> Error: Producto no encontrado.");
            Pausar();
            return;
        }

        Console.WriteLine($"Producto: {prod.Nombre} | Precio actual: RD$ {prod.Precio:N2}");
        decimal nuevoPrecio = CapturarDecimal("Ingrese el nuevo precio: RD$ ");
        prod.ActualizarPrecio(nuevoPrecio);
        Pausar();
    }

    private static void ProcesarAgregarExistencias(Inventario inv)
    {
        string codigo = CapturarTexto("\nIngrese el código del producto para surtir stock: ");
        Producto? prod = inv.BuscarPorCodigo(codigo);

        if (prod == null)
        {
            Console.WriteLine(">> Error: Producto no encontrado.");
            Pausar();
            return;
        }

        Console.WriteLine($"Producto: {prod.Nombre} | Existencias actuales: {prod.Cantidad}");
        int cantidad = CapturarEntero("Cantidad de unidades a ingresar: ");
        prod.AgregarExistencia(cantidad);
        Pausar();
    }

    private static string CapturarTexto(string prompt)
    {
        string texto;
        Console.Write(prompt);
        do
        {
            texto = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(texto))
                Console.Write(">> El texto es obligatorio. Reintente: ");
        } while (string.IsNullOrWhiteSpace(texto));
        return texto;
    }

    private static decimal CapturarDecimal(string prompt)
    {
        decimal valor;
        Console.Write(prompt);
        while (!decimal.TryParse(Console.ReadLine(), out valor))
        {
            Console.Write(">> Ingrese un número decimal válido: ");
        }
        return valor;
    }

    private static int CapturarEntero(string prompt)
    {
        int valor;
        Console.Write(prompt);
        while (!int.TryParse(Console.ReadLine(), out valor))
        {
            Console.Write(">> Ingrese un entero válido: ");
        }
        return valor;
    }

    private static void Pausar()
    {
        Console.WriteLine("\nPresione Enter para continuar...");
        Console.ReadLine();
    }
}