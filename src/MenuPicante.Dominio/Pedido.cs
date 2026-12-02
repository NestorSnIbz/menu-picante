namespace MenuPicante.Dominio;

public sealed record LineaPedido(string Plato, int Cantidad);

public sealed record Cobro(int Menus, decimal ImporteMenus, decimal ImporteCarta, decimal Total);

public sealed record PedidoRegistrado(DateOnly Fecha, IReadOnlyList<LineaPedido> Lineas, Cobro Cobro);
