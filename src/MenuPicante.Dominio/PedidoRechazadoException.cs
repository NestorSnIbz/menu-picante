namespace MenuPicante.Dominio;

public sealed class PedidoRechazadoException : Exception
{
    public PedidoRechazadoException(string mensaje) : base(mensaje) { }
}
