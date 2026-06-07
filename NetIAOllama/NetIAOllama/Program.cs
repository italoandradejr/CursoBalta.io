using Microsoft.Extensions.AI;
using OllamaSharp;

IChatClient clientChat = new OllamaApiClient(new Uri("http://localhost:3000/"), "llama3.2:latest");

List<ChatMessage> historicoChat = new();

Console.WriteLine("Chat llama3.2:latest - Digite 'sair' para encerrar");

while (true)
{
    Console.Write("Voce: ");
    var entradaUsuario = Console.ReadLine();

    if (entradaUsuario?.ToLower() == "sair")
        break;


    if (string.IsNullOrWhiteSpace(entradaUsuario))
        continue;


}