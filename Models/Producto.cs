namespace LaboratorioProductoInventario.Models;

public class Producto
{
    // RF-02: Código de solo lectura tras la creación
    public string Codigo { get; }
    public string Nombre { get; private set; }
    public decimal Precio { get; private set; }
    public int Cantidad { get; private set; }

    // RF-01 / RF-03: Constructor parametrizado con validaciones estrictas
    public Producto(string codigo, string nombre, decimal precio, int cantidad)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ArgumentException("El código del producto es obligatorio.");

        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del producto es obligatorio.");

        if (precio < 0)
            throw new ArgumentException("El precio no puede ser negativo.");

        if (cantidad < 0)
            throw new ArgumentException("La cantidad inicial no puede ser negativa.");

        Codigo = codigo.Trim().ToUpper();
        Nombre = nombre.Trim();
        Precio = precio;
        Cantidad = cantidad;
    }

    // RF-04 / RN-03 / CP-07 / CP-08: Actualizar precio rechazando negativos
    public bool ActualizarPrecio(decimal nuevoPrecio)
    {
        if (nuevoPrecio < 0)
        {
            Console.WriteLine(">> Error: El nuevo precio no puede ser negativo.");
            return false;
        }

        Precio = nuevoPrecio;
        Console.WriteLine($">> Éxito: Precio de '{Nombre}' actualizado a RD$ {Precio:N2}.");
        return true;
    }

    // RF-05 / RN-05 / CP-09 / CP-10: Agregar stock solo con valores estrictamente positivos
    public bool AgregarExistencia(int cantidadASumar)
    {
        if (cantidadASumar <= 0)
        {
            Console.WriteLine(">> Error: La cantidad a agregar debe ser estrictamente mayor que cero.");
            return false;
        }

        Cantidad += cantidadASumar;
        Console.WriteLine($">> Éxito: Se agregaron {cantidadASumar} unidades. Stock total: {Cantidad}.");
        return true;
    }

    // RF-06 / RN-06 / CP-12: Cálculo dinámico de valor monetario
    public decimal CalcularValorTotal() => Precio * Cantidad;

    // RF-07: Formato de presentación del producto
    public void MostrarInformacion()
    {
        Console.WriteLine($"[Código: {Codigo}] {Nombre}");
        Console.WriteLine($"   Precio Unitario: RD$ {Precio:N2} | Existencias: {Cantidad} unds.");
        Console.WriteLine($"   Valor Total en Inventario: RD$ {CalcularValorTotal():N2}");
        Console.WriteLine("--------------------------------------------------");
    }
}