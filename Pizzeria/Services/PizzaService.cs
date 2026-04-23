using hello_world.Pizzeria.Domain;
using hello_world.Pizzeria.Exceptions;
using hello_world.Pizzeria.Repositories;

namespace hello_world.Pizzeria.Services;

public class PizzaService
{
    private readonly PizzaRepository _pizzas;
    private readonly IngredienteRepository _ingredientes;

    public PizzaService(PizzaRepository pizzas, IngredienteRepository ingredientes)
    {
        _pizzas = pizzas;
        _ingredientes = ingredientes;
    }

    public Pizza Registrar(string nombre, decimal precioBase, IEnumerable<(string codigo, decimal cantidad)> ingredientes)
    {
        var pizza = new Pizza { Nombre = nombre, PrecioBase = precioBase };
        foreach (var (codigo, cantidad) in ingredientes)
        {
            if (!_ingredientes.Exists(codigo))
                throw new EntidadNoEncontradaException("Ingrediente", codigo);
            pizza.AgregarIngrediente(codigo, cantidad);
        }
        _pizzas.Add(pizza);
        return pizza;
    }

    public Pizza Obtener(string nombre) =>
        _pizzas.GetById(nombre)
        ?? throw new EntidadNoEncontradaException("Pizza", nombre);

    /// <summary>
    /// Costo total de producción = precio base + suma(precioUnidad * cantidad) de cada ingrediente.
    /// </summary>
    public decimal CalcularCostoProduccion(string nombrePizza)
    {
        var pizza = Obtener(nombrePizza);
        decimal costoIngredientes = 0m;
        foreach (var item in pizza.Ingredientes)
        {
            var ing = _ingredientes.GetById(item.IngredienteCodigo)
                ?? throw new EntidadNoEncontradaException("Ingrediente", item.IngredienteCodigo);
            costoIngredientes += ing.PrecioUnidad * item.Cantidad;
        }
        return pizza.PrecioBase + costoIngredientes;
    }

    public IReadOnlyCollection<Pizza> Listar() => _pizzas.GetAll();
}
