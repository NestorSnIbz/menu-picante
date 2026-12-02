using System.Globalization;

namespace MenuPicante.Dominio;

public sealed class Cocina
{
    private readonly Dictionary<string, Insumo> _insumos;
    private readonly Dictionary<string, Plato> _platos;
    private readonly Dictionary<(string Plato, DateOnly Fecha), int> _vendidas = new();
    private readonly object _candado = new();

    public Cocina(IEnumerable<Insumo> insumos, IEnumerable<Plato> platos)
    {
        _insumos = insumos.ToDictionary(i => i.Codigo, StringComparer.OrdinalIgnoreCase);
        _platos = platos.ToDictionary(p => p.Codigo, StringComparer.OrdinalIgnoreCase);

        foreach (var plato in _platos.Values)
            foreach (var insumo in plato.Receta.Keys)
                if (!_insumos.ContainsKey(insumo))
                    throw new ArgumentException($"El plato {plato.Codigo} usa el insumo desconocido {insumo}.");
    }

    public IEnumerable<Insumo> Insumos => _insumos.Values;
    public IEnumerable<Plato> Platos => _platos.Values;

    public Plato Plato(string codigo) =>
        _platos.TryGetValue(codigo, out var plato) ? plato : throw new PedidoRechazadoException($"No existe el plato {codigo}.");

    public Insumo Insumo(string codigo) =>
        _insumos.TryGetValue(codigo, out var insumo) ? insumo : throw new PedidoRechazadoException($"No existe el insumo {codigo}.");

    public int Vendidas(string plato, DateOnly fecha) =>
        _vendidas.TryGetValue((Plato(plato).Codigo, fecha), out var n) ? n : 0;

    public int PorcionesDisponibles(string codigo, DateOnly fecha)
    {
        var plato = Plato(codigo);
        if (!plato.SeSirveEl(fecha)) return 0;

        var porciones = plato.Receta
            .Select(r => (int)Math.Floor(_insumos[r.Key].Stock / r.Value))
            .DefaultIfEmpty(int.MaxValue)
            .Min();

        if (plato.PorcionesMaximasDia is { } maximo)
            porciones = Math.Min(porciones, maximo - Vendidas(plato.Codigo, fecha));

        return Math.Max(porciones, 0);
    }

    public bool EstaAgotado(string codigo, DateOnly fecha) => PorcionesDisponibles(codigo, fecha) == 0;

    public PedidoRegistrado Registrar(IReadOnlyList<LineaPedido> lineas, DateOnly fecha)
    {
        if (lineas.Count == 0) throw new PedidoRechazadoException("El pedido está vacío.");

        lock (_candado)
        {
            var resueltas = lineas
                .GroupBy(l => Plato(l.Plato).Codigo)
                .Select(g => (Plato: _platos[g.Key], Cantidad: g.Sum(l => l.Cantidad)))
                .ToList();

            foreach (var (plato, cantidad) in resueltas)
            {
                if (cantidad <= 0)
                    throw new PedidoRechazadoException($"La cantidad de {plato.Nombre} debe ser mayor a cero.");
                if (!plato.SeSirveEl(fecha))
                    throw new PedidoRechazadoException($"{plato.Nombre} no se sirve el {fecha.DayOfWeek.EnEspanol()}.");
                if (plato.PorcionesMaximasDia is { } maximo && Vendidas(plato.Codigo, fecha) + cantidad > maximo)
                    throw new PedidoRechazadoException($"{plato.Nombre} está agotado: quedan {maximo - Vendidas(plato.Codigo, fecha)} porciones hoy.");
            }

            var necesidad = resueltas
                .SelectMany(l => l.Plato.Receta.Select(r => (Insumo: r.Key, Cantidad: r.Value * l.Cantidad)))
                .GroupBy(x => x.Insumo)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Cantidad));

            foreach (var (codigo, cantidad) in necesidad)
            {
                var insumo = _insumos[codigo];
                if (cantidad > insumo.Stock)
                    throw new PedidoRechazadoException(string.Create(CultureInfo.InvariantCulture,
                        $"No alcanza {insumo.Nombre}: se necesitan {cantidad:0.###} {insumo.Unidad} y quedan {insumo.Stock:0.###}."));
            }

            foreach (var (codigo, cantidad) in necesidad) _insumos[codigo].Consumir(cantidad);
            foreach (var (plato, cantidad) in resueltas)
                _vendidas[(plato.Codigo, fecha)] = Vendidas(plato.Codigo, fecha) + cantidad;

            var cobro = Caja.Cobrar(resueltas);
            return new PedidoRegistrado(fecha, resueltas.Select(l => new LineaPedido(l.Plato.Codigo, l.Cantidad)).ToList(), cobro);
        }
    }
}
