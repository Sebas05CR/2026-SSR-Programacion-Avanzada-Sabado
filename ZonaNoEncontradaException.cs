using System;

public class ZonaNoEncontradaException : Exception
{
    public ZonaNoEncontradaException()
    {
    }

    public ZonaNoEncontradaException(string message)
        : base(message)
    {
    }

    public ZonaNoEncontradaException(string message, Exception inner)
        : base(message, inner)
    {
    }
}
