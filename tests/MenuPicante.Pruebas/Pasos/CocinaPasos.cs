using MenuPicante.Dominio;
using Reqnroll;

namespace MenuPicante.Pruebas.Pasos;

[Binding]
public sealed class CocinaPasos
{
    private static readonly Dictionary<string, DateOnly> Dias = new()
    {
        ["miércoles"] = new DateOnly(2026, 12, 2),
        ["sábado"] = new DateOnly(2026, 12, 5),
        ["domingo"] = new DateOnly(2026, 12, 6)
    };

    private Cocina _cocina = CartaTacnena.NuevaCocina();
    private PedidoRegistrado? _pedido;
    private PedidoRechazadoException? _rechazo;

    private static List<LineaPedido> Lineas(DataTable tabla) =>
        tabla.Rows.Select(f => new LineaPedido(f["plato"], int.Parse(f["cantidad"]))).ToList();

    [Given("la cocina abre con la carta tacneña")]
    public void LaCocinaAbre() => _cocina = CartaTacnena.NuevaCocina();

    [Given(@"que el (\S+) ya se vendieron (\d+) porciones de (\S+)")]
    public void YaSeVendieron(string dia, int porciones, string plato) =>
        _cocina.Registrar(new[] { new LineaPedido(plato, porciones) }, Dias[dia]);

    [When(@"se registra un pedido el (\S+) de:")]
    public void SeRegistra(string dia, DataTable tabla) => _pedido = _cocina.Registrar(Lineas(tabla), Dias[dia]);

    [When(@"se intenta registrar un pedido el (\S+) de:")]
    public void SeIntentaRegistrar(string dia, DataTable tabla)
    {
        try
        {
            _pedido = _cocina.Registrar(Lineas(tabla), Dias[dia]);
        }
        catch (PedidoRechazadoException ex)
        {
            _rechazo = ex;
        }
    }

    [Then(@"el (\S+) aparece agotado el (\S+)")]
    public void ApareceAgotado(string plato, string dia) => Assert.True(_cocina.EstaAgotado(plato, Dias[dia]));

    [Then(@"la (\S+) sigue disponible el (\S+)")]
    public void SigueDisponible(string plato, string dia) => Assert.False(_cocina.EstaAgotado(plato, Dias[dia]));

    [Then(@"el pedido se rechaza con el mensaje ""(.*)""")]
    public void SeRechaza(string mensaje)
    {
        Assert.NotNull(_rechazo);
        Assert.Contains(mensaje, _rechazo!.Message);
    }

    [Then(@"quedan (\d+) kg de (\S+)")]
    public void Quedan(decimal cantidad, string insumo) => Assert.Equal(cantidad, _cocina.Insumo(insumo).Stock);

    [Then(@"el (\S+) tiene (\d+) porciones disponibles el (\S+)")]
    public void TienePorciones(string plato, int porciones, string dia) =>
        Assert.Equal(porciones, _cocina.PorcionesDisponibles(plato, Dias[dia]));

    [Then(@"se cobran (\d+) menús y un total de S/ (\d+)")]
    public void SeCobran(int menus, decimal total)
    {
        Assert.Equal(menus, _pedido!.Cobro.Menus);
        Assert.Equal(total, _pedido.Cobro.Total);
    }
}
