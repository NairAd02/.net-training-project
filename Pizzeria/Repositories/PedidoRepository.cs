using hello_world.Pizzeria.Domain;

namespace hello_world.Pizzeria.Repositories;

public class PedidoRepository : InMemoryRepository<Pedido, int>
{
    private int _siguienteId = 1;

    protected override int GetKey(Pedido entity) => entity.Id;
    protected override string TipoEntidad => "Pedido";

    public int GenerarNuevoId() => _siguienteId++;

    public IEnumerable<Pedido> Pendientes() =>
        _items.Values.Where(p => p.Estado != EstadoPedido.Entregado);

    public IEnumerable<Pedido> PorCliente(string telefono) =>
        _items.Values
            .Where(p => p.Cliente.Telefono == telefono)
            .OrderByDescending(p => p.FechaHora);
}
