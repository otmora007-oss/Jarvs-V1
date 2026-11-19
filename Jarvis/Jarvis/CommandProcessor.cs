namespace Jarvis;

public class CommandProcessor
{
    private readonly TimeProvider _timeProvider;

    public CommandProcessor(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }

    public string Process(string input)
    {
        string command = input.Trim().ToLower();
        DateTimeOffset now = _timeProvider.GetLocalNow();

        switch (command)
        {
            case "hola":
                return "Hola, ¿en qué te puedo ayudar?";

            case "ayuda":
                return "Comandos disponibles: hola, ayuda, fecha, hora, salir.";

            case "fecha":
                return "Hoy es " + now.ToString("dddd d 'de' MMMM 'de' yyyy");

            case "hora":
                return "Son las " + now.ToString("HH:mm");

            default:
                return "No entendí ese comando. Escribí 'ayuda' para ver qué puedo hacer.";
        }
    }
}