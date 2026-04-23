using hello_world.Pizzeria.Domain;

namespace hello_world.Pizzeria.Repositories;

public class PizzaRepository : InMemoryRepository<Pizza, string>
{
    protected override string GetKey(Pizza entity) => entity.Nombre;
    protected override string TipoEntidad => "Pizza";

    /// <summary>Devuelve todas las pizzas que utilizan el ingrediente indicado.</summary>
    public IEnumerable<Pizza> PizzasConIngrediente(string codigoIngrediente) =>
        _items.Values.Where(p => p.Ingredientes.Any(i => i.IngredienteCodigo == codigoIngrediente));
}
