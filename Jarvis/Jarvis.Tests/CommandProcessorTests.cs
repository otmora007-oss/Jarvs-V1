using Jarvis;
using Microsoft.Extensions.Time.Testing;

namespace Jarvis.Tests;

public class CommandProcessorTests
{
    private static CommandProcessor CrearProcesador()
    {
        var relojFalso = new FakeTimeProvider(
            new DateTimeOffset(2026, 11, 17, 14, 30, 0, TimeSpan.Zero));

        return new CommandProcessor(relojFalso);
    }

    [Fact]
    public void Hola_DevuelveSaludo()
    {
        var processor = CrearProcesador();

        string respuesta = processor.Process("hola");

        Assert.Equal("Hola, ¿en qué te puedo ayudar?", respuesta);
    }

    [Theory]
    [InlineData("HOLA")]
    [InlineData("  Hola  ")]
    [InlineData("hOlA")]
    public void Hola_IgnoraMayusculasYEspacios(string entrada)
    {
        var processor = CrearProcesador();

        string respuesta = processor.Process(entrada);

        Assert.Equal("Hola, ¿en qué te puedo ayudar?", respuesta);
    }

    [Fact]
    public void Hora_UsaElRelojInyectado()
    {
        var processor = CrearProcesador();

        string respuesta = processor.Process("hora");

        Assert.Equal("Son las 14:30", respuesta);
    }

    [Fact]
    public void ComandoDesconocido_PideAyuda()
    {
        var processor = CrearProcesador();

        string respuesta = processor.Process("bailar");

        Assert.Contains("No entendí", respuesta);
    }
}