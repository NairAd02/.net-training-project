namespace hello_world.Pizzeria.Domain;

public class Ingrediente
{
    public required string Codigo { get; init; }
    public required string Nombre { get; set; }
    public decimal Stock { get; set; }
    public UnidadMedida Unidad { get; set; }
    public decimal PrecioUnidad { get; set; }
    public Proveedor? ProveedorHabitual { get; set; }

    public override string ToString() =>
        $"[{Codigo}] {Nombre} - Stock: {Stock} {Unidad} - {PrecioUnidad:C}/u";
}
