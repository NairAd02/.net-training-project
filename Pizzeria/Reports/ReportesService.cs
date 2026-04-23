using hello_world.Pizzeria.Domain;
using hello_world.Pizzeria.Repositories;

namespace hello_world.Pizzeria.Reports;

public class ReportesService
{
    public const decimal UmbralStockBajoPorDefecto = 5m;

    private readonly IngredienteRepository _ingredientes;
    private readonly PedidoRepository _pedidos;

    public ReportesService(IngredienteRepository ingredientes, PedidoRepository pedidos)
    {
        _ingredientes = ingredientes;
        _pedidos = pedidos;
    }

    public IEnumerable<Pedido> PedidosPendientes() => _pedidos.Pendientes();

    public IReadOnlyCollection<Ingrediente> StockActual() => _ingredientes.GetAll();

    public IEnumerable<Ingrediente> IngredientesConStockBajo(decimal umbral = UmbralStockBajoPorDefecto) =>
        _ingredientes.GetAll().Where(i => i.Stock < umbral);

    public IEnumerable<Pedido> HistorialCliente(string telefono) => _pedidos.PorCliente(telefono);
}
