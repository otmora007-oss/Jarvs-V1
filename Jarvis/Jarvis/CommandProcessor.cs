namespace Jarvis;

public class CommandProcessor
{
    public string Process(string input)
    {
        string command = input.Trim().ToLower();

        if (command == "hola")
        {
            return "Hola, ¿en qué te puedo ayudar?";
        }

        return "No entendí ese comando.";
    }
}