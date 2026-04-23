namespace hello_world.Pizzeria.Domain;

public class Pizza
{
    public required string Nombre { get; init; }
    public decimal PrecioBase { get; set; }
    public List<IngredienteEnPizza> Ingredientes { get; } = new();

    public void AgregarIngrediente(string codigo, decimal cantidad)
    {
        Ingredientes.Add(new IngredienteEnPizza
        {
            IngredienteCodigo = codigo,
            Cantidad = cantidad
        });
    }

    public override string ToString() =>
        $"Pizza {Nombre} (base {PrecioBase:C}, {Ingredientes.Count} ingredientes)";
}
