namespace MenuPicante.Dominio;

public static class CartaTacnena
{
    public static Cocina NuevaCocina() => new(
        new[]
        {
            new Insumo("papa", "Papa amarilla", "kg", 20m),
            new Insumo("mondongo", "Mondongo", "kg", 6m),
            new Insumo("charqui", "Charqui", "kg", 2m),
            new Insumo("aji-panca", "Ají panca", "kg", 2m),
            new Insumo("cerdo", "Carne de cerdo", "kg", 9m),
            new Insumo("queso", "Queso fresco", "kg", 2m),
            new Insumo("huacatay", "Huacatay", "atado", 10m),
            new Insumo("maiz-morado", "Maíz morado", "kg", 2m)
        },
        new[]
        {
            new Plato("ocopa", "Ocopa", TipoPlato.Entrada, 8m,
                new Dictionary<string, decimal> { ["papa"] = 0.25m, ["queso"] = 0.05m, ["huacatay"] = 0.2m }),
            new Plato("chairo", "Sopa de chairo", TipoPlato.Entrada, 9m,
                new Dictionary<string, decimal> { ["charqui"] = 0.05m, ["papa"] = 0.15m }),
            new Plato("chicharron", "Chicharrón de cerdo", TipoPlato.Segundo, 18m,
                new Dictionary<string, decimal> { ["cerdo"] = 0.3m, ["papa"] = 0.2m }),
            new Plato("adobo", "Adobo tacneño", TipoPlato.Segundo, 17m,
                new Dictionary<string, decimal> { ["cerdo"] = 0.25m, ["aji-panca"] = 0.03m }),
            new Plato("picante", "Picante a la tacneña", TipoPlato.Segundo, 35m,
                new Dictionary<string, decimal> { ["mondongo"] = 0.25m, ["charqui"] = 0.05m, ["papa"] = 0.2m, ["aji-panca"] = 0.04m },
                EntraEnMenu: false,
                PorcionesMaximasDia: 20,
                DiasDeServicio: new HashSet<DayOfWeek> { DayOfWeek.Saturday, DayOfWeek.Sunday }),
            new Plato("chicha", "Chicha morada", TipoPlato.Bebida, 4m,
                new Dictionary<string, decimal> { ["maiz-morado"] = 0.04m })
        });
}
