using MenuPicante.Dominio;

namespace MenuPicante.Pruebas.Unitarias;

public class CocinaPruebas
{
    private static readonly DateOnly Miercoles = new(2026, 12, 2);
    private static readonly DateOnly Sabado = new(2026, 12, 5);

    [Theory]
    [InlineData("ocopa", 40)]
    [InlineData("chairo", 40)]
    [InlineData("chicharron", 30)]
    [InlineData("adobo", 36)]
    [InlineData("chicha", 50)]
    public void Porciones_salen_del_insumo_mas_escaso(string plato, int esperadas)
    {
        Assert.Equal(esperadas, CartaTacnena.NuevaCocina().PorcionesDisponibles(plato, Miercoles));
    }

    [Fact]
    public void Picante_solo_se_sirve_fin_de_semana()
    {
        var cocina = CartaTacnena.NuevaCocina();
        Assert.True(cocina.EstaAgotado("picante", Miercoles));
        Assert.Equal(20, cocina.PorcionesDisponibles("picante", Sabado));
        var ex = Assert.Throws<PedidoRechazadoException>(() =>
            cocina.Registrar(new[] { new LineaPedido("picante", 1) }, Miercoles));
        Assert.Contains("miércoles", ex.Message);
    }

    [Fact]
    public void Tope_diario_del_picante_se_respeta()
    {
        var cocina = CartaTacnena.NuevaCocina();
        cocina.Registrar(new[] { new LineaPedido("picante", 18) }, Sabado);
        var ex = Assert.Throws<PedidoRechazadoException>(() =>
            cocina.Registrar(new[] { new LineaPedido("picante", 3) }, Sabado));
        Assert.Contains("quedan 2", ex.Message);
        cocina.Registrar(new[] { new LineaPedido("picante", 2) }, Sabado);
        Assert.True(cocina.EstaAgotado("picante", Sabado));
        Assert.Equal(4, cocina.PorcionesDisponibles("picante", Sabado.AddDays(7)));
    }

    [Fact]
    public void Pedido_que_comparte_insumo_se_rechaza_completo()
    {
        var cocina = CartaTacnena.NuevaCocina();
        var ex = Assert.Throws<PedidoRechazadoException>(() => cocina.Registrar(new[]
        {
            new LineaPedido("chicharron", 20),
            new LineaPedido("adobo", 13)
        }, Miercoles));
        Assert.Contains("Carne de cerdo", ex.Message);
        Assert.Equal(9m, cocina.Insumo("cerdo").Stock);
        Assert.Equal(0, cocina.Vendidas("chicharron", Miercoles));
    }

    [Fact]
    public void Plato_queda_agotado_cuando_se_acaba_el_insumo()
    {
        var cocina = CartaTacnena.NuevaCocina();
        cocina.Registrar(new[] { new LineaPedido("chicharron", 20), new LineaPedido("adobo", 12) }, Miercoles);
        Assert.Equal(0m, cocina.Insumo("cerdo").Stock);
        Assert.True(cocina.EstaAgotado("chicharron", Miercoles));
        Assert.True(cocina.EstaAgotado("adobo", Miercoles));
        Assert.False(cocina.EstaAgotado("ocopa", Miercoles));
    }

    [Fact]
    public void Reponer_insumo_libera_porciones()
    {
        var cocina = CartaTacnena.NuevaCocina();
        cocina.Registrar(new[] { new LineaPedido("chicharron", 30) }, Miercoles);
        cocina.Insumo("cerdo").Reponer(3m);
        Assert.Equal(10, cocina.PorcionesDisponibles("chicharron", Miercoles));
    }

    [Fact]
    public void Lineas_repetidas_se_suman()
    {
        var cocina = CartaTacnena.NuevaCocina();
        var pedido = cocina.Registrar(new[] { new LineaPedido("chicha", 1), new LineaPedido("CHICHA", 2) }, Miercoles);
        Assert.Single(pedido.Lineas);
        Assert.Equal(3, cocina.Vendidas("chicha", Miercoles));
    }

    [Theory]
    [InlineData("cebiche", 1, "No existe el plato")]
    [InlineData("ocopa", 0, "mayor a cero")]
    [InlineData("ocopa", -2, "mayor a cero")]
    public void Pedidos_invalidos_se_rechazan(string plato, int cantidad, string mensaje)
    {
        var ex = Assert.Throws<PedidoRechazadoException>(() =>
            CartaTacnena.NuevaCocina().Registrar(new[] { new LineaPedido(plato, cantidad) }, Miercoles));
        Assert.Contains(mensaje, ex.Message);
    }

    [Fact]
    public void Pedido_vacio_se_rechaza()
    {
        Assert.Throws<PedidoRechazadoException>(() =>
            CartaTacnena.NuevaCocina().Registrar(Array.Empty<LineaPedido>(), Miercoles));
    }

    [Fact]
    public void Reposicion_invalida_se_rechaza()
    {
        Assert.Throws<PedidoRechazadoException>(() => CartaTacnena.NuevaCocina().Insumo("papa").Reponer(0m));
    }

    [Fact]
    public void Receta_con_insumo_desconocido_no_arranca()
    {
        Assert.Throws<ArgumentException>(() => new Cocina(
            Array.Empty<Insumo>(),
            new[] { new Plato("x", "X", TipoPlato.Entrada, 1m, new Dictionary<string, decimal> { ["sal"] = 1m }) }));
    }
}
