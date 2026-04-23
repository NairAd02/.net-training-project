using hello_world;
using hello_world.Pizzeria;

// Punto de entrada: permite elegir demo por argumento o por menú interactivo.
// Ejemplos:
//   dotnet run -- sintaxis
//   dotnet run -- pizzeria
internal class Program
{
    static void Main(string[] args)
    {
        string? opcion = args.Length > 0 ? args[0].ToLowerInvariant() : null;

        if (opcion is null)
        {
            Console.WriteLine("¿Qué demo quieres ejecutar?");
            Console.WriteLine("  1) Sintaxis de C# (tipos, colecciones, enums, structs, LINQ)");
            Console.WriteLine("  2) Sistema de Gestión de Pizzería");
            Console.Write("Elige [1/2]: ");
            opcion = Console.ReadLine()?.Trim();
        }

        switch (opcion)
        {
            case "2":
            case "pizzeria":
            case "pizzería":
                PizzeriaDemo.Run();
                break;
            case "1":
            case "sintaxis":
            default:
                SyntaxDemo.Run();
                break;
        }
    }
}
