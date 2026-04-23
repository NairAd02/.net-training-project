namespace hello_world.Pizzeria.Domain;

public class Cliente
{
    public required string Telefono { get; init; } // se usa como identificador natural
    public required string Nombre { get; set; }

    public override string ToString() => $"{Nombre} ({Telefono})";
}
