using hello_world.Pizzeria.Domain;
using hello_world.Pizzeria.Exceptions;
using hello_world.Pizzeria.Repositories;

namespace hello_world.Pizzeria.Services;

public class PedidoService
{
    private const int MaxPizzasPorPedido = 5;

    private readonly PedidoRepository _pedidos;
    private readonly ClienteRepository _clientes;
    private readonly IngredienteRepository _ingredientes;
    private readonly RepartidorService _repartidores;

    public PedidoService(
        PedidoRepository pedidos,
        ClienteRepository clientes,
        IngredienteRepository ingredientes,
        RepartidorService repartidores)
    {
        _pedidos = pedidos;
        _clientes = clientes;
        _ingredientes = ingredientes;
        _repartidores = repartidores;
    }

    /// <summary>
    /// Crea un pedido verificando stock para TODAS las pizzas y descontando al confirmarlo.
    /// </summary>
    public Pedido Crear(string telefonoCliente, string nombreCliente, IEnumerable<Pizza> pizzas)
    {
        var lista = pizzas.ToList();

        if (lista.Count == 0)
            throw new ReglaNegocioException("Un pedido debe tener al menos una pizza.");
        if (lista.Count > MaxPizzasPorPedido)
            throw new ReglaNegocioException($"Un pedido no puede tener más de {MaxPizzasPorPedido} pizzas.");

        // 1. Calcular requerimiento total por ingrediente (agregando todas las pizzas)
        var requerimientos = new Dictionary<string, decimal>();
        foreach (var pizza in lista)
        {
            foreach (var item in pizza.Ingredientes)
            {
                requerimientos.TryGetValue(item.IngredienteCodigo, out var actual);
                requerimientos[item.IngredienteCodigo] = actual + item.Cantidad;
            }
        }

        // 2. Verificar stock ANTES de modificar nada (transacción lógica)
        foreach (var (codigo, requerido) in requerimientos)
        {
            var ing = _ingredientes.GetById(codigo)
                ?? throw new EntidadNoEncontradaException("Ingrediente", codigo);
            if (ing.Stock < requerido)
                throw new StockInsuficienteException(ing.Nombre, requerido, ing.Stock);
        }

        // 3. Descontar stock
        foreach (var (codigo, requerido) in requerimientos)
        {
            _ingredientes.GetById(codigo)!.Stock -= requerido;
        }

        // 4. Crear pedido
        var cliente = _clientes.ObtenerOCrear(telefonoCliente, nombreCliente);
        var pedido = new Pedido
        {
            Id = _pedidos.GenerarNuevoId(),
            Cliente = cliente
        };
        pedido.Pizzas.AddRange(lista);
        _pedidos.Add(pedido);
        return pedido;
    }

    public Pedido Obtener(int id) =>
        _pedidos.GetById(id) ?? throw new EntidadNoEncontradaException("Pedido", id.ToString());

    public void MarcarEnPreparacion(int id)
    {
        var p = Obtener(id);
        if (p.Estado != EstadoPedido.Pendiente)
            throw new ReglaNegocioException($"Solo se puede preparar un pedido Pendiente (actual: {p.Estado}).");
        p.Estado = EstadoPedido.EnPreparacion;
    }

    /// <summary>Cambia a EnCamino y asigna un repartidor disponible.</summary>
    public Repartidor DespacharPedido(int id)
    {
        var p = Obtener(id);
        if (p.Estado != EstadoPedido.EnPreparacion && p.Estado != EstadoPedido.Pendiente)
            throw new ReglaNegocioException($"No se puede despachar un pedido en estado {p.Estado}.");

        var repartidor = _repartidores.AsignarDisponible();
        p.Repartidor = repartidor;
        p.Estado = EstadoPedido.EnCamino;
        return repartidor;
    }

    public void EntregarPedido(int id)
    {
        var p = Obtener(id);
        if (p.Estado != EstadoPedido.EnCamino)
            throw new ReglaNegocioException($"Solo se puede entregar un pedido EnCamino (actual: {p.Estado}).");
        if (p.Repartidor is null)
            throw new ReglaNegocioException("El pedido no tiene repartidor asignado.");

        _repartidores.Liberar(p.Repartidor);
        p.Estado = EstadoPedido.Entregado;
    }

    public IReadOnlyCollection<Pedido> Listar() => _pedidos.GetAll();
}
