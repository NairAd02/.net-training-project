namespace hello_world.Pizzeria.Exceptions;

public class PizzeriaException : Exception
{
    public PizzeriaException(string mensaje) : base(mensaje) { }
}

public class EntidadNoEncontradaException : PizzeriaException
{
    public EntidadNoEncontradaException(string tipo, string clave)
        : base($"No se encontró {tipo} con clave '{clave}'.") { }
}

public class EntidadDuplicadaException : PizzeriaException
{
    public EntidadDuplicadaException(string tipo, string clave)
        : base($"Ya existe {tipo} con clave '{clave}'.") { }
}

public class StockInsuficienteException : PizzeriaException
{
    public StockInsuficienteException(string ingrediente, decimal requerido, decimal disponible)
        : base($"Stock insuficiente de '{ingrediente}'. Requerido: {requerido}, disponible: {disponible}.") { }
}

public class IngredienteEnUsoException : PizzeriaException
{
    public IngredienteEnUsoException(string codigo, string pizza)
        : base($"No se puede eliminar el ingrediente '{codigo}' porque está en uso en la pizza '{pizza}'.") { }
}

public class ReglaNegocioException : PizzeriaException
{
    public ReglaNegocioException(string mensaje) : base(mensaje) { }
}

public class SinRepartidorDisponibleException : PizzeriaException
{
    public SinRepartidorDisponibleException()
        : base("No hay repartidores disponibles en este momento.") { }
}
