namespace MenuPicante.Dominio;

public enum TipoPlato
{
    Entrada,
    Segundo,
    Bebida
}

public sealed record Plato(
    string Codigo,
    string Nombre,
    TipoPlato Tipo,
    decimal PrecioCarta,
    IReadOnlyDictionary<string, decimal> Receta,
    bool EntraEnMenu = true,
    int? PorcionesMaximasDia = null,
    IReadOnlySet<DayOfWeek>? DiasDeServicio = null)
{
    public bool SeSirveEl(DateOnly fecha) => DiasDeServicio is null || DiasDeServicio.Contains(fecha.DayOfWeek);
}
