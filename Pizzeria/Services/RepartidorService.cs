using hello_world.Pizzeria.Domain;
using hello_world.Pizzeria.Exceptions;
using hello_world.Pizzeria.Repositories;

namespace hello_world.Pizzeria.Services;

public class RepartidorService
{
    private readonly RepartidorRepository _repartidores;

    public RepartidorService(RepartidorRepository repartidores)
    {
        _repartidores = repartidores;
    }

    public Repartidor Registrar(string codigo, string nombre, string? telefono = null)
    {
        var r = new Repartidor { Codigo = codigo, Nombre = nombre, Telefono = telefono };
        _repartidores.Add(r);
        return r;
    }

    /// <summary>Selecciona y marca como Ocupado el primer repartidor disponible.</summary>
    public Repartidor AsignarDisponible()
    {
        var disponible = _repartidores.Disponibles().FirstOrDefault()
            ?? throw new SinRepartidorDisponibleException();
        disponible.Disponibilidad = DisponibilidadRepartidor.Ocupado;
        return disponible;
    }

    public void Liberar(Repartidor repartidor)
    {
        repartidor.Disponibilidad = DisponibilidadRepartidor.Disponible;
    }

    public IReadOnlyCollection<Repartidor> Listar() => _repartidores.GetAll();
}
