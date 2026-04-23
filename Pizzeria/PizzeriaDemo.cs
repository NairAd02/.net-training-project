using hello_world.Pizzeria.Domain;
using hello_world.Pizzeria.Exceptions;

namespace hello_world.Pizzeria;

/// <summary>
/// Escenario de demostración que ejercita todos los servicios y reglas de negocio.
/// </summary>
public static class PizzeriaDemo
{
    public static void Run()
    {
        var ctx = new PizzeriaContext();

        Seccion("1) SETUP: Ingredientes, Pizzas y Repartidores");
        SemillaIngredientes(ctx);
        SemillaPizzas(ctx);
        SemillaRepartidores(ctx);

        Seccion("2) Listado de ingredientes y costos de producción");
        foreach (var ing in ctx.IngredienteService.Listar())
            Console.WriteLine($"  {ing}");
        Console.WriteLine();
        foreach (var pizza in ctx.PizzaService.Listar())
        {
            var costo = ctx.PizzaService.CalcularCostoProduccion(pizza.Nombre);
            Console.WriteLine($"  {pizza} | Costo producción: {costo:C}");
        }

        Seccion("3) Crear pedido válido (se descuenta stock)");
        var margarita = ctx.PizzaService.Obtener("Margarita");
        var pepperoni = ctx.PizzaService.Obtener("Pepperoni");
        var pedido1 = ctx.PedidoService.Crear("600111222", "Ana López", new[] { margarita, pepperoni });
        Console.WriteLine($"  Creado: {pedido1}");

        Seccion("4) Intentar crear pedido con stock insuficiente");
        Intentar(() =>
        {
            // Pedimos 10 pizzas Cuatro Quesos: seguro no hay queso suficiente.
            var cuatroQuesos = ctx.PizzaService.Obtener("CuatroQuesos");
            ctx.PedidoService.Crear("600999888", "Carlos R.", Enumerable.Repeat(cuatroQuesos, 3));
        });

        Seccion("5) Regla: máximo 5 pizzas por pedido");
        Intentar(() =>
        {
            ctx.PedidoService.Crear("600333444", "Pedro M.", Enumerable.Repeat(margarita, 6));
        });

        Seccion("6) Regla: no eliminar ingrediente en uso");
        Intentar(() => ctx.IngredienteService.Eliminar("QUESO"));

        Seccion("7) Flujo de estados: Pendiente -> EnPreparacion -> EnCamino -> Entregado");
        ctx.PedidoService.MarcarEnPreparacion(pedido1.Id);
        Console.WriteLine($"  {ctx.PedidoService.Obtener(pedido1.Id)}");
        var rep = ctx.PedidoService.DespacharPedido(pedido1.Id);
        Console.WriteLine($"  Repartidor asignado: {rep}");
        Console.WriteLine($"  {ctx.PedidoService.Obtener(pedido1.Id)}");
        ctx.PedidoService.EntregarPedido(pedido1.Id);
        Console.WriteLine($"  {ctx.PedidoService.Obtener(pedido1.Id)}");
        Console.WriteLine($"  Repartidor tras entrega: {rep}");

        Seccion("8) Reposición de stock");
        ctx.IngredienteService.ReponerStock("QUESO", 2m);
        Console.WriteLine($"  Stock QUESO: {ctx.IngredienteService.ConsultarStock("QUESO")} kg");

        Seccion("9) Segundo pedido + reporte de pendientes");
        var pedido2 = ctx.PedidoService.Crear("600111222", "Ana López", new[] { margarita });
        Console.WriteLine($"  Creado: {pedido2}");

        Seccion("10) Reportes");
        Console.WriteLine("  Pedidos pendientes (no entregados):");
        foreach (var p in ctx.Reportes.PedidosPendientes())
            Console.WriteLine($"    - {p}");

        Console.WriteLine("\n  Ingredientes con stock bajo (< 5):");
        foreach (var i in ctx.Reportes.IngredientesConStockBajo())
            Console.WriteLine($"    - {i}");

        Console.WriteLine("\n  Historial del cliente 600111222:");
        foreach (var p in ctx.Reportes.HistorialCliente("600111222"))
            Console.WriteLine($"    - {p}");
    }

    private static void SemillaIngredientes(PizzeriaContext ctx)
    {
        var prov = new Proveedor { Id = "P1", Nombre = "Distribuidora Italia", Telefono = "900-000-001" };
        ctx.IngredienteService.Registrar("MASA",    "Masa de pizza",  20, UnidadMedida.Unidades,   1.20m, prov);
        ctx.IngredienteService.Registrar("SALSA",   "Salsa de tomate", 5, UnidadMedida.Kilogramos, 3.50m, prov);
        ctx.IngredienteService.Registrar("QUESO",   "Queso mozzarella", 1, UnidadMedida.Kilogramos, 8.00m, prov);
        ctx.IngredienteService.Registrar("ALBAHACA","Albahaca fresca", 0.2m, UnidadMedida.Kilogramos, 30.00m);
        ctx.IngredienteService.Registrar("PEPPERONI","Pepperoni",     2, UnidadMedida.Kilogramos, 12.00m);
        ctx.IngredienteService.Registrar("GORGONZOLA","Gorgonzola",   1, UnidadMedida.Kilogramos, 14.00m);
        ctx.IngredienteService.Registrar("PARMESANO","Parmesano",     1, UnidadMedida.Kilogramos, 16.00m);
        ctx.IngredienteService.Registrar("PROVOLONE","Provolone",     1, UnidadMedida.Kilogramos, 11.00m);
    }

    private static void SemillaPizzas(PizzeriaContext ctx)
    {
        ctx.PizzaService.Registrar("Margarita", 6.00m, new[]
        {
            ("MASA", 1m), ("SALSA", 0.20m), ("QUESO", 0.30m), ("ALBAHACA", 0.01m)
        });
        ctx.PizzaService.Registrar("Pepperoni", 7.50m, new[]
        {
            ("MASA", 1m), ("SALSA", 0.20m), ("QUESO", 0.30m), ("PEPPERONI", 0.15m)
        });
        ctx.PizzaService.Registrar("CuatroQuesos", 8.50m, new[]
        {
            ("MASA", 1m), ("SALSA", 0.15m),
            ("QUESO", 0.20m), ("GORGONZOLA", 0.15m),
            ("PARMESANO", 0.10m), ("PROVOLONE", 0.15m)
        });
    }

    private static void SemillaRepartidores(PizzeriaContext ctx)
    {
        ctx.RepartidorService.Registrar("R001", "Mario", "600-000-001");
        ctx.RepartidorService.Registrar("R002", "Luigi", "600-000-002");
    }

    private static void Seccion(string titulo)
    {
        Console.WriteLine();
        Console.WriteLine($"=== {titulo} ===");
    }

    private static void Intentar(Action accion)
    {
        try
        {
            accion();
            Console.WriteLine("  (Se esperaba una excepción, pero la operación tuvo éxito)");
        }
        catch (PizzeriaException ex)
        {
            Console.WriteLine($"  OK - Excepción esperada: {ex.GetType().Name}: {ex.Message}");
        }
    }
}
