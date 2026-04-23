using hello_world.Pizzeria.Domain;

namespace hello_world.Pizzeria.Repositories;

public class IngredienteRepository : InMemoryRepository<Ingrediente, string>
{
    protected override string GetKey(Ingrediente entity) => entity.Codigo;
    protected override string TipoEntidad => "Ingrediente";
}
