namespace MenuPicante.Dominio;

public static class Caja
{
    public const decimal PrecioMenu = 15m;

    public static Cobro Cobrar(IReadOnlyList<(Plato Plato, int Cantidad)> lineas)
    {
        var unidades = lineas.SelectMany(l => Enumerable.Repeat(l.Plato, l.Cantidad)).ToList();

        var entradas = unidades.Where(p => p.Tipo == TipoPlato.Entrada && p.EntraEnMenu).ToList();
        var segundos = unidades.Where(p => p.Tipo == TipoPlato.Segundo && p.EntraEnMenu).ToList();
        var menus = Math.Min(entradas.Count, segundos.Count);

        var enMenu = new List<Plato>();
        enMenu.AddRange(entradas.OrderByDescending(p => p.PrecioCarta).Take(menus));
        enMenu.AddRange(segundos.OrderByDescending(p => p.PrecioCarta).Take(menus));
        enMenu.AddRange(unidades
            .Where(p => p.Tipo == TipoPlato.Bebida && p.EntraEnMenu)
            .OrderByDescending(p => p.PrecioCarta)
            .Take(menus));

        var restantes = new List<Plato>(unidades);
        foreach (var plato in enMenu) restantes.Remove(plato);

        var importeMenus = menus * PrecioMenu;
        var importeCarta = restantes.Sum(p => p.PrecioCarta);
        return new Cobro(menus, importeMenus, importeCarta, importeMenus + importeCarta);
    }
}
