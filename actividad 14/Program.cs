using System;
using System.Collections.Generic;
List<Estudiante> estudiantes = new List<Estudiante>();
Console.WriteLine("Ingrese el número de estudiantes:");
int cantidad = int.Parse(Console.ReadLine());
for (int i = 0; i < cantidad; i++)
{
    Estudiante estudiante = new Estudiante();
    Console.WriteLine($"Ingrese el nombre del estudiante {i + 1}:");
    estudiante.Nombre = Console.ReadLine();
    Console.WriteLine($"Ingrese la nota 1 del estudiante {i + 1}:");
    estudiante.Nota1 = double.Parse(Console.ReadLine());
    Console.WriteLine($"Ingrese la nota 2 del estudiante {i + 1}:");
    estudiante.Nota2 = double.Parse(Console.ReadLine());
    Console.WriteLine($"Ingrese la nota 3 del estudiante {i + 1}:");
    estudiante.Nota3 = double.Parse(Console.ReadLine());
    estudiantes.Add(estudiante);
}

double sumaPromedios = 0;
Estudiante mejor = estudiantes[0];
Console.WriteLine("\n--- LISTADO DE ESTUDIANTES ---");
foreach (Estudiante e in estudiantes)
{
    e.MostrarDatos();
    sumaPromedios += e.CalcularPromedio();
    if (e.CalcularPromedio() > mejor.CalcularPromedio()) { mejor = e; }
}
Console.WriteLine($"\nPromedio general del grupo: {sumaPromedios / estudiantes.Count:F2}");
Console.WriteLine("Mejor estudiante:");
mejor.MostrarDatos();

class Estudiante
{
    public string Nombre;
    public double Nota1;
    public double Nota2;
    public double Nota3;
    public double CalcularPromedio()
    {
        return (Nota1 + Nota2 + Nota3) / 3;
    }
    public string ObtenerEstado()
    {
        if (CalcularPromedio() >= 61) return "Aprobado";
        else return "Reprobado";
    }
    public void MostrarDatos()
    {
        Console.WriteLine($"Nombre: {Nombre} | Promedio: {CalcularPromedio():F2} | Estado: {ObtenerEstado()}");
    }
}