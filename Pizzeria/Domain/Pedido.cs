namespace hello_world.Pizzeria.Domain;

public class Pedido
{
    public required int Id { get; init; }
    public required Cliente Cliente { get; init; }
    public List<Pizza> Pizzas { get; } = new();
    public DateTime FechaHora { get; init; } = DateTime.Now;
    public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;
    public Repartidor? Repartidor { get; set; }

    public decimal PrecioTotal => Pizzas.Sum(p => p.PrecioBase);

    public override string ToString() =>
        $"Pedido #{Id} - {Cliente.Nombre} - {Pizzas.Count} pizza(s) - {Estado} - {PrecioTotal:C}";
}
