using LaboratorioProductoInventario.Models;

namespace LaboratorioProductoInventario.Services;

public class Inventario
{
    // RF-08 / RN-08: Colección privada de productos protegida de accesos externos
    private readonly List<Producto> _productos = new List<Producto>();

    // RF-09 / RF-10 / RN-01 / RN-07 / CP-01 / CP-02: Registro sin nulos ni duplicados
    public bool AgregarProducto(Producto? producto)
    {
        if (producto == null)
        {
            Console.WriteLine(">> Error: No se puede registrar un producto nulo.");
            return false;
        }

        if (BuscarPorCodigo(producto.Codigo) != null)
        {
            Console.WriteLine($">> Error: Ya existe un producto con el código '{producto.Codigo}'. Registro rechazado.");
            return false;
        }

        _productos.Add(producto);
        Console.WriteLine($">> Éxito: Producto '{producto.Nombre}' agregado al inventario.");
        return true;
    }

    // RF-11 / CP-05 / CP-06: Búsqueda exacta por código
    public Producto? BuscarPorCodigo(string codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo)) return null;

        return _productos.FirstOrDefault(p => p.Codigo.Equals(codigo.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    // RF-12 / CP-11: Listado completo de existencias
    public void ListarProductos()
    {
        Console.WriteLine("\n==================================================");
        Console.WriteLine("        CATÁLOGO DE PRODUCTOS EN INVENTARIO       ");
        Console.WriteLine($" Total registrados: {_productos.Count} artículos");
        Console.WriteLine("==================================================");

        if (_productos.Count == 0)
        {
            Console.WriteLine(">> El inventario se encuentra actualmente vacío.");
            return;
        }

        foreach (Producto p in _productos)
        {
            p.MostrarInformacion();
        }
    }

    // Consulta acumulada de valor total de todo el almacén
    public decimal ObtenerGranTotalInventario()
    {
        return _productos.Sum(p => p.CalcularValorTotal());
    }

    public int ContarProductos() => _productos.Count;
}