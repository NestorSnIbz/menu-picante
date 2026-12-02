using MenuPicante.Dominio;

namespace MenuPicante.Pruebas.Unitarias;

public class CajaPruebas
{
    private static readonly Cocina Carta = CartaTacnena.NuevaCocina();

    private static Cobro Cobrar(params (string Plato, int Cantidad)[] lineas) =>
        Caja.Cobrar(lineas.Select(l => (Carta.Plato(l.Plato), l.Cantidad)).ToList());

    [Fact]
    public void Entrada_segundo_y_bebida_forman_un_menu()
    {
        var cobro = Cobrar(("ocopa", 1), ("chicharron", 1), ("chicha", 1));
        Assert.Equal(1, cobro.Menus);
        Assert.Equal(15m, cobro.Total);
    }

    [Fact]
    public void Menu_sin_bebida_cuesta_lo_mismo()
    {
        Assert.Equal(15m, Cobrar(("ocopa", 1), ("adobo", 1)).Total);
    }

    [Fact]
    public void Bebida_extra_se_cobra_a_precio_de_carta()
    {
        var cobro = Cobrar(("chairo", 1), ("adobo", 1), ("chicha", 2));
        Assert.Equal(19m, cobro.Total);
        Assert.Equal(4m, cobro.ImporteCarta);
    }

    [Fact]
    public void Entrada_sin_pareja_va_a_la_carta()
    {
        Assert.Equal(23m, Cobrar(("ocopa", 2), ("chicharron", 1)).Total);
    }

    [Fact]
    public void Menu_absorbe_la_entrada_mas_cara()
    {
        var cobro = Cobrar(("chairo", 1), ("ocopa", 1), ("chicharron", 1));
        Assert.Equal(8m, cobro.ImporteCarta);
        Assert.Equal(23m, cobro.Total);
    }

    [Fact]
    public void Picante_nunca_entra_al_menu()
    {
        var cobro = Cobrar(("picante", 1), ("ocopa", 1));
        Assert.Equal(0, cobro.Menus);
        Assert.Equal(43m, cobro.Total);
    }

    [Fact]
    public void Solo_bebidas_no_forman_menu()
    {
        Assert.Equal(12m, Cobrar(("chicha", 3)).Total);
    }
}
