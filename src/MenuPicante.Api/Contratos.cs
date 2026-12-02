using MenuPicante.Dominio;

namespace MenuPicante.Api;

public sealed record PedidoSolicitud(IReadOnlyList<LineaPedido> Lineas, DateOnly? Fecha);

public sealed record ReposicionSolicitud(decimal Cantidad);

public sealed record PlatoDelDia(
    string Codigo,
    string Nombre,
    TipoPlato Tipo,
    decimal PrecioCarta,
    bool EntraEnMenu,
    int PorcionesDisponibles,
    bool Agotado);

public sealed record MenuDelDia(DateOnly Fecha, string Dia, decimal PrecioMenu, IReadOnlyList<PlatoDelDia> Platos);

public sealed record InsumoRespuesta(string Codigo, string Nombre, string Unidad, decimal Stock);
