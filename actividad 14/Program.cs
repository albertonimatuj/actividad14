using System;
using System.Collections.Generic;
List<Producto> productos = new List<Producto>();
Console.Write("¿Cuántos productos desea registrar?: ");
int n = int.Parse(Console.ReadLine());
for (int i = 0; i < n; i++)
{
    Producto pro = new Producto();
    Console.WriteLine($"\nProducto {i + 1}");
    Console.Write("Nombre: "); pro.Nombre = Console.ReadLine();
    Console.Write("Precio: "); pro.Precio = double.Parse(Console.ReadLine());
    Console.Write("Cantidad: "); pro.Cantidad = int.Parse(Console.ReadLine());
    productos.Add(pro);
}
double totalInventario = 0;
Producto masCostoso = productos[0];
Console.WriteLine("\n--- INVENTARIO ---");
foreach (Producto pro in productos)
{
    pro.MostrarDatos();
    totalInventario += pro.CalcularInventario();
    if (pro.Precio > masCostoso.Precio) { masCostoso = pro; }
}
Console.WriteLine($"\nValor total del inventario: Q{totalInventario:F2}");
Console.WriteLine("Producto con mayor precio:");
masCostoso.MostrarDatos();
class Producto
{
    public string Nombre;
    public double Precio;
    public int Cantidad;
    public double CalcularInventario() { return Precio * Cantidad; }
    public string EvaluarStock()
    {
        if (Cantidad == 0) return "Sin existencia";
        else if (Cantidad <= 20) return "Stock bajo";
        else return "Stock suficiente";
    }
    public void MostrarDatos()
    {
        Console.WriteLine($"Producto: {Nombre} | Precio: Q{Precio:F2} | Cantidad: {Cantidad} |" +
            $" Total: Q{CalcularInventario():F2} | Estado:{EvaluarStock()}");
    }
}
