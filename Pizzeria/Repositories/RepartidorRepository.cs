using hello_world.Pizzeria.Domain;

namespace hello_world.Pizzeria.Repositories;

public class RepartidorRepository : InMemoryRepository<Repartidor, string>
{
    protected override string GetKey(Repartidor entity) => entity.Codigo;
    protected override string TipoEntidad => "Repartidor";

    public IEnumerable<Repartidor> Disponibles() =>
        _items.Values.Where(r => r.EstaDisponible);
}
