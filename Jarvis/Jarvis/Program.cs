using Jarvis;

CommandProcessor processor = new CommandProcessor(TimeProvider.System);

Console.WriteLine("Jarvis listo. Escribí 'salir' para terminar.");

while (true)
{
    Console.Write("> ");
    string? input = Console.ReadLine();

    if (input == null || input.Trim().ToLower() == "salir")
    {
        break;
    }

    string response = processor.Process(input);
    Console.WriteLine(response);
}