using hello_world.Pizzeria.Domain;

namespace hello_world.Pizzeria.Repositories;

public class ClienteRepository : InMemoryRepository<Cliente, string>
{
    protected override string GetKey(Cliente entity) => entity.Telefono;
    protected override string TipoEntidad => "Cliente";

    /// <summary>Obtiene el cliente, o lo crea si no existe (upsert simple).</summary>
    public Cliente ObtenerOCrear(string telefono, string nombre)
    {
        if (_items.TryGetValue(telefono, out var existente))
            return existente;
        var nuevo = new Cliente { Telefono = telefono, Nombre = nombre };
        Add(nuevo);
        return nuevo;
    }
}
