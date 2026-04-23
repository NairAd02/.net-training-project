namespace hello_world.Pizzeria.Domain;

/// <summary>
/// Relación Pizza-Ingrediente con la cantidad necesaria.
/// Se almacena por código para evitar acoplar agregados.
/// </summary>
public class IngredienteEnPizza
{
    public required string IngredienteCodigo { get; init; }
    public required decimal Cantidad { get; init; }
}
