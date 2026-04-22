class Program
{
    // ============================================
    // ENUMERACIONES (Enum)
    // ============================================
    enum DiaSemana { Lunes, Martes, Miércoles, Jueves, Viernes, Sábado, Domingo }
    enum Nivel { Bajo, Medio, Alto, Experto }

    // ============================================
    // ESTRUCTURAS (Struct)
    // ============================================
    struct Punto
    {
        public int X;
        public int Y;

        public Punto(int x, int y)
        {
            X = x;
            Y = y;
        }

        public override string ToString() => $"({X}, {Y})";
    }

    // Método principal
    static void Main()
    {
        // ============================================
        // TIPOS DE DATOS BÁSICOS (Primitivos)
        // ============================================
        Console.WriteLine("=== TIPOS DE DATOS BÁSICOS ===\n");

        int edad = 25;                          // Entero (números sin decimales)
        double salario = 2500.50;              // Decimal (números con decimales)
        string nombre = "Juan";                // Texto
        bool esEstudiante = true;              // Booleano (verdadero/falso)
        char inicial = 'J';                    // Un único carácter

        Console.WriteLine($"Nombre: {nombre}");
        Console.WriteLine($"Edad: {edad}");
        Console.WriteLine($"Salario: {salario:C}");
        Console.WriteLine($"¿Es estudiante?: {esEstudiante}");
        Console.WriteLine($"Inicial: {inicial}");

        // ============================================
        // ARRAYS (Arreglos)
        // ============================================
        Console.WriteLine("\n=== ARRAYS ===\n");

        // Array de enteros
        int[] numeros = { 10, 20, 30, 40, 50 };
        Console.WriteLine("Array de números:");
        foreach (int num in numeros)
        {
            Console.Write($"{num} ");
        }
        Console.WriteLine();

        // Array de strings
        string[] frutas = { "Manzana", "Plátano", "Naranja", "Fresa" };
        Console.WriteLine("\nArray de frutas:");
        foreach (string fruta in frutas)
        {
            Console.WriteLine($"- {fruta}");
        }

        // Array multidimensional (matriz)
        int[,] matriz = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
        Console.WriteLine("\nMatriz (Array 2D):");
        for (int i = 0; i < matriz.GetLength(0); i++)
        {
            for (int j = 0; j < matriz.GetLength(1); j++)
            {
                Console.Write($"{matriz[i, j]} ");
            }
            Console.WriteLine();
        }

        // ============================================
        // LISTAS (List<T>)
        // ============================================
        Console.WriteLine("\n=== LISTAS ===\n");

        List<string> ciudades = new List<string>();
        ciudades.Add("Madrid");
        ciudades.Add("Barcelona");
        ciudades.Add("Valencia");
        ciudades.Add("Sevilla");
        ciudades.Add("Málaga");

        Console.WriteLine("Lista de ciudades:");
        foreach (string ciudad in ciudades)
        {
            Console.WriteLine($"- {ciudad}");
        }

        Console.WriteLine($"\nTotal de ciudades: {ciudades.Count}");
        Console.WriteLine($"Primera ciudad: {ciudades[0]}");
        Console.WriteLine($"Última ciudad: {ciudades[ciudades.Count - 1]}");

        // ============================================
        // DICCIONARIOS (Dictionary)
        // ============================================
        Console.WriteLine("\n=== DICCIONARIOS ===\n");

        // Diccionario: clave-valor
        Dictionary<string, int> edadPersonas = new Dictionary<string, int>()
        {
            { "Ana", 28 },
            { "Carlos", 35 },
            { "María", 22 },
            { "Pedro", 40 }
        };

        Console.WriteLine("Diccionario de personas y edades:");
        foreach (var item in edadPersonas)
        {
            Console.WriteLine($"- {item.Key}: {item.Value} años");
        }

        Console.WriteLine($"\nEdad de Ana: {edadPersonas["Ana"]} años");

        // Diccionario con tipos mixtos
        Dictionary<int, string> capitales = new Dictionary<int, string>()
        {
            { 1, "Madrid" },
            { 2, "Barcelona" },
            { 3, "Valencia" }
        };

        Console.WriteLine("\nCapitales por región:");
        foreach (var capital in capitales)
        {
            Console.WriteLine($"Región {capital.Key}: {capital.Value}");
        }

        // ============================================
        // TUPLAS (Tuples)
        // ============================================
        Console.WriteLine("\n=== TUPLAS ===\n");

        // Tupla simple
        (string, int) persona = ("Luis", 30);
        Console.WriteLine($"Persona: {persona.Item1}, Edad: {persona.Item2}");

        // Tupla nombrada (más legible)
        (string nombre, int edad, string ciudad) estudiante = ("Sofia", 21, "Málaga");
        Console.WriteLine($"Estudiante: {estudiante.nombre}, {estudiante.edad} años, de {estudiante.ciudad}");

        // ============================================
        // USANDO ENUMERACIONES
        // ============================================
        Console.WriteLine("\n=== ENUMERACIONES ===\n");

        DiaSemana hoy = DiaSemana.Viernes;
        Nivel miNivel = Nivel.Alto;

        Console.WriteLine($"Hoy es: {hoy}");
        Console.WriteLine($"Mi nivel: {miNivel}");

        // ============================================
        // USANDO ESTRUCTURAS
        // ============================================
        Console.WriteLine("\n=== ESTRUCTURAS ===\n");

        Punto p1 = new Punto(10, 20);
        Punto p2 = new Punto(30, 40);

        Console.WriteLine($"Punto 1: {p1}");
        Console.WriteLine($"Punto 2: {p2}");

        // ============================================
        // OPERACIONES ÚTILES
        // ============================================
        Console.WriteLine("\n=== OPERACIONES ÚTILES ===\n");

        List<int> numeros2 = [5, 12, 3, 8, 15, 3];

        // Encontrar el máximo y mínimo
        int maximo = numeros2.Max();
        int minimo = numeros2.Min();
        int suma = numeros2.Sum();
        double promedio = numeros2.Average();

        Console.WriteLine($"Array: {string.Join(", ", numeros2)}");
        Console.WriteLine($"Máximo: {maximo}");
        Console.WriteLine($"Mínimo: {minimo}");
        Console.WriteLine($"Suma: {suma}");
        Console.WriteLine($"Promedio: {promedio:F2}");

        // Ordenar y filtrar
        var numerosPares = numeros2.Where(n => n % 2 == 0).ToList();
        var numerosOrdenados = numeros2.OrderBy(n => n).ToList();

        Console.WriteLine($"Números pares: {string.Join(", ", numerosPares)}");
        Console.WriteLine($"Números ordenados: {string.Join(", ", numerosOrdenados)}");
    }
}