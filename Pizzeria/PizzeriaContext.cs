using hello_world.Pizzeria.Reports;
using hello_world.Pizzeria.Repositories;
using hello_world.Pizzeria.Services;

namespace hello_world.Pizzeria;

/// <summary>
/// Raíz de composición: construye repositorios y servicios y los conecta entre sí.
/// Centraliza el "wiring" sin usar un contenedor DI externo.
/// </summary>
public class PizzeriaContext
{
    // Repositorios
    public IngredienteRepository Ingredientes { get; }
    public PizzaRepository Pizzas { get; }
    public ClienteRepository Clientes { get; }
    public RepartidorRepository Repartidores { get; }
    public PedidoRepository Pedidos { get; }

    // Servicios
    public IngredienteService IngredienteService { get; }
    public PizzaService PizzaService { get; }
    public RepartidorService RepartidorService { get; }
    public PedidoService PedidoService { get; }
    public ReportesService Reportes { get; }

    public PizzeriaContext()
    {
        Ingredientes = new IngredienteRepository();
        Pizzas = new PizzaRepository();
        Clientes = new ClienteRepository();
        Repartidores = new RepartidorRepository();
        Pedidos = new PedidoRepository();

        IngredienteService = new IngredienteService(Ingredientes, Pizzas);
        PizzaService = new PizzaService(Pizzas, Ingredientes);
        RepartidorService = new RepartidorService(Repartidores);
        PedidoService = new PedidoService(Pedidos, Clientes, Ingredientes, RepartidorService);
        Reportes = new ReportesService(Ingredientes, Pedidos);
    }
}
