using System.Text.Json.Serialization;
using MenuPicante.Api;
using MenuPicante.Dominio;

var builder = WebApplication.CreateBuilder(args);
if (Environment.GetEnvironmentVariable("PORT") is { Length: > 0 } puerto)
    builder.WebHost.UseUrls($"http://+:{puerto}");
builder.Services.AddSingleton(_ => CartaTacnena.NuevaCocina());
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (PedidoRechazadoException ex)
    {
        context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        await context.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
});

var hoyEnTacna = () => DateOnly.FromDateTime(DateTime.UtcNow.AddHours(-5));

app.MapGet("/salud", () => Results.Ok(new
{
    estado = "ok",
    version = Environment.GetEnvironmentVariable("RENDER_GIT_COMMIT") is { Length: >= 8 } commit
        ? commit[..8]
        : Environment.GetEnvironmentVariable("APP_VERSION") ?? "local"
}));

app.MapGet("/menu", (DateOnly? fecha, Cocina cocina) =>
{
    var dia = fecha ?? hoyEnTacna();
    var platos = cocina.Platos
        .OrderBy(p => p.Tipo)
        .ThenBy(p => p.PrecioCarta)
        .Select(p =>
        {
            var porciones = cocina.PorcionesDisponibles(p.Codigo, dia);
            return new PlatoDelDia(p.Codigo, p.Nombre, p.Tipo, p.PrecioCarta, p.EntraEnMenu, porciones, porciones == 0);
        })
        .ToList();
    return Results.Ok(new MenuDelDia(dia, dia.DayOfWeek.EnEspanol(), Caja.PrecioMenu, platos));
});

app.MapPost("/pedidos", (PedidoSolicitud solicitud, Cocina cocina) =>
{
    var pedido = cocina.Registrar(solicitud.Lineas ?? Array.Empty<LineaPedido>(), solicitud.Fecha ?? hoyEnTacna());
    return Results.Ok(pedido);
});

app.MapGet("/insumos", (Cocina cocina) =>
    Results.Ok(cocina.Insumos.Select(i => new InsumoRespuesta(i.Codigo, i.Nombre, i.Unidad, i.Stock))));

app.MapPost("/insumos/{codigo}/reposicion", (string codigo, ReposicionSolicitud solicitud, Cocina cocina) =>
{
    var insumo = cocina.Insumo(codigo);
    insumo.Reponer(solicitud.Cantidad);
    return Results.Ok(new InsumoRespuesta(insumo.Codigo, insumo.Nombre, insumo.Unidad, insumo.Stock));
});

app.Run();

public partial class Program { }
