namespace MenuPicante.Dominio;

public sealed class Insumo
{
    public Insumo(string codigo, string nombre, string unidad, decimal stock)
    {
        if (stock < 0m) throw new PedidoRechazadoException("El stock inicial no puede ser negativo.");
        Codigo = codigo;
        Nombre = nombre;
        Unidad = unidad;
        Stock = stock;
    }

    public string Codigo { get; }
    public string Nombre { get; }
    public string Unidad { get; }
    public decimal Stock { get; private set; }

    internal void Consumir(decimal cantidad) => Stock -= cantidad;

    public void Reponer(decimal cantidad)
    {
        if (cantidad <= 0m) throw new PedidoRechazadoException("La reposición debe ser mayor a cero.");
        Stock += cantidad;
    }
}
