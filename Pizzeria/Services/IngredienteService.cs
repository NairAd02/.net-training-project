using hello_world.Pizzeria.Domain;
using hello_world.Pizzeria.Exceptions;
using hello_world.Pizzeria.Repositories;

namespace hello_world.Pizzeria.Services;

public class IngredienteService
{
    private readonly IngredienteRepository _ingredientes;
    private readonly PizzaRepository _pizzas;

    public IngredienteService(IngredienteRepository ingredientes, PizzaRepository pizzas)
    {
        _ingredientes = ingredientes;
        _pizzas = pizzas;
    }

    public Ingrediente Registrar(
        string codigo,
        string nombre,
        decimal stockInicial,
        UnidadMedida unidad,
        decimal precioUnidad,
        Proveedor? proveedor = null)
    {
        var ing = new Ingrediente
        {
            Codigo = codigo,
            Nombre = nombre,
            Stock = stockInicial,
            Unidad = unidad,
            PrecioUnidad = precioUnidad,
            ProveedorHabitual = proveedor
        };
        _ingredientes.Add(ing);
        return ing;
    }

    /// <summary>Incrementa stock al recibir una compra.</summary>
    public void ReponerStock(string codigo, decimal cantidad)
    {
        if (cantidad <= 0)
            throw new ReglaNegocioException("La cantidad a reponer debe ser positiva.");

        var ing = Obtener(codigo);
        ing.Stock += cantidad;
    }

    public decimal ConsultarStock(string codigo) => Obtener(codigo).Stock;

    public Ingrediente Obtener(string codigo) =>
        _ingredientes.GetById(codigo)
        ?? throw new EntidadNoEncontradaException("Ingrediente", codigo);

    /// <summary>Regla: no eliminar si está usado en alguna pizza.</summary>
    public void Eliminar(string codigo)
    {
        var pizzaQueLoUsa = _pizzas.PizzasConIngrediente(codigo).FirstOrDefault();
        if (pizzaQueLoUsa != null)
            throw new IngredienteEnUsoException(codigo, pizzaQueLoUsa.Nombre);

        _ingredientes.Remove(codigo);
    }

    public IReadOnlyCollection<Ingrediente> Listar() => _ingredientes.GetAll();
}
