# Laboratorio 5.10 — Sistema de Producto e Inventario (Constructores y Encapsulamiento)

Aplicación de consola en C# (.NET 8) orientada a objetos para la administración segura de catálogo de productos.

---

## 📌 ENTREGABLE 1: Enlace al Repositorio Oficial
- **GitHub:** [https://github.com/RaulNunez92/LaboratorioProductoInventario](https://github.com/RaulNunez92/LaboratorioProductoInventario)

---

## 📐 ENTREGABLE 2: Arquitectura y Conceptos Aplicados

### 1. Constructores y Encapsulamiento
- **`Models/Producto.cs`:** Inicializa de forma parametrizada sus 4 campos con validación defensiva. La propiedad `Codigo` es de solo lectura tras su creación. Los métodos `ActualizarPrecio()` y `AgregarExistencia()` protegen el estado contra valores negativos o cero.
- **`Services/Inventario.cs`:** Encapsula la lista `List<Producto>` impidiendo acceso directo externo. Valida la unicidad del código impidiendo duplicados.

### 2. Diagrama de Clases UML
*(Diagrama vectorial disponible en `/docs/Diagrama_Inventario_5_10.pdf`)*

```
+--------------------+        +--------------------+
|     Inventario     | *----> |      Producto      |
+--------------------+  0..*  +--------------------+
(Servicio gestor)             (Entidad encapsulada)
```

---

## 📸 ENTREGABLE 3: Evidencias de Ejecución (Casos de Prueba BRD)

### 1. CP-01 y CP-02: Registro Válido y Rechazo de Código Duplicado
![Registro y Duplicado](./docs/evidencia_registro_duplicado.png)

### 2. CP-03 y CP-04: Validación Defensiva de Precio y Cantidad Negativa
![Validación Negativos](./docs/evidencia_negativos_rechazados.png)

### 3. CP-05 y CP-06: Búsqueda Existente e Inexistente por Código
![Búsqueda](./docs/evidencia_busqueda.png)

### 4. CP-07 a CP-10: Actualización de Precio y Modificación de Stock
![Stock y Precios](./docs/evidencia_stock_precios.png)

### 5. CP-11 y CP-12: Listado de Productos y Cálculo de Valor Total
![Listado y Total](./docs/evidencia_listado_total.png)

---

## 📦 ENTREGABLE 4: Instrucciones de Compilación y Ejecución

```bash
# Ejecutar en modo desarrollo
dotnet run

# Publicar ejecutable independiente de consola:
dotnet publish -c Release -r win-x64 --self-contained false
```
*Binario generado en:* `bin/Release/net8.0/win-x64/publish/LaboratorioProductoInventario.exe`