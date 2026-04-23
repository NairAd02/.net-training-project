namespace hello_world.Pizzeria.Domain;

public class Repartidor
{
    public required string Codigo { get; init; }
    public required string Nombre { get; set; }
    public string? Telefono { get; set; }
    public DisponibilidadRepartidor Disponibilidad { get; set; } = DisponibilidadRepartidor.Disponible;

    public bool EstaDisponible => Disponibilidad == DisponibilidadRepartidor.Disponible;

    public override string ToString() =>
        $"[{Codigo}] {Nombre} - {Disponibilidad}";
}
