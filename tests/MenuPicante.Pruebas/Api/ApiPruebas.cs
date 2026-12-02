using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace MenuPicante.Pruebas.Api;

public class ApiPruebas : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _fabrica;

    public ApiPruebas(WebApplicationFactory<Program> fabrica) => _fabrica = fabrica;

    private sealed record Plato(string Codigo, int PorcionesDisponibles, bool Agotado);
    private sealed record Menu(string Dia, decimal PrecioMenu, List<Plato> Platos);
    private sealed record Cobro(int Menus, decimal Total);
    private sealed record Pedido(Cobro Cobro);
    private sealed record Insumo(string Codigo, decimal Stock);

    [Fact]
    public async Task Salud_responde_ok()
    {
        var respuesta = await _fabrica.CreateClient().GetAsync("/salud");
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
    }

    [Fact]
    public async Task Menu_del_sabado_ofrece_picante_y_el_del_lunes_no()
    {
        var cliente = _fabrica.CreateClient();
        var sabado = await cliente.GetFromJsonAsync<Menu>("/menu?fecha=2026-12-05");
        var lunes = await cliente.GetFromJsonAsync<Menu>("/menu?fecha=2026-12-07");

        Assert.Equal("sábado", sabado!.Dia);
        Assert.False(sabado.Platos.Single(p => p.Codigo == "picante").Agotado);
        Assert.True(lunes!.Platos.Single(p => p.Codigo == "picante").Agotado);
        Assert.Equal(15m, lunes.PrecioMenu);
    }

    [Fact]
    public async Task Pedido_de_menu_se_cobra_a_quince_soles()
    {
        var respuesta = await _fabrica.CreateClient().PostAsJsonAsync("/pedidos", new
        {
            fecha = "2026-12-03",
            lineas = new[] { new { plato = "ocopa", cantidad = 1 }, new { plato = "adobo", cantidad = 1 }, new { plato = "chicha", cantidad = 1 } }
        });
        var pedido = await respuesta.Content.ReadFromJsonAsync<Pedido>();

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal(15m, pedido!.Cobro.Total);
    }

    [Fact]
    public async Task Picante_entre_semana_devuelve_422()
    {
        var respuesta = await _fabrica.CreateClient().PostAsJsonAsync("/pedidos", new
        {
            fecha = "2026-12-02",
            lineas = new[] { new { plato = "picante", cantidad = 1 } }
        });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, respuesta.StatusCode);
    }

    [Fact]
    public async Task Reposicion_aumenta_el_stock()
    {
        var cliente = _fabrica.CreateClient();
        var antes = (await cliente.GetFromJsonAsync<List<Insumo>>("/insumos"))!.Single(i => i.Codigo == "queso").Stock;
        var respuesta = await cliente.PostAsJsonAsync("/insumos/queso/reposicion", new { cantidad = 1.5m });
        var despues = await respuesta.Content.ReadFromJsonAsync<Insumo>();
        Assert.Equal(antes + 1.5m, despues!.Stock);
    }

    [Fact]
    public async Task Insumo_inexistente_devuelve_422()
    {
        var respuesta = await _fabrica.CreateClient().PostAsJsonAsync("/insumos/langosta/reposicion", new { cantidad = 1m });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, respuesta.StatusCode);
    }
}
