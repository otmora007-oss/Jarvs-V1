namespace Jarvis;

public class CommandProcessor
{
    public string Process(string input)
    {
        string command = input.Trim().ToLower();

        switch (command)
        {
            case "hola":
                return "Hola, ¿en qué te puedo ayudar?";

            case "ayuda":
                return "Comandos disponibles: hola, ayuda, fecha, hora, salir.";

            case "fecha":
                return "Hoy es " + DateTime.Now.ToString("dddd d 'de' MMMM 'de' yyyy");

            case "hora":
                return "Son las " + DateTime.Now.ToString("HH:mm");

            default:
                return "No entendí ese comando. Escribí 'ayuda' para ver qué puedo hacer.";
        }
    }
}