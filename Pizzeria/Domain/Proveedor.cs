namespace hello_world.Pizzeria.Domain;

public class Proveedor
{
    public required string Id { get; init; }
    public required string Nombre { get; set; }
    public string? Telefono { get; set; }

    public override string ToString() => $"{Nombre} ({Id})";
}
