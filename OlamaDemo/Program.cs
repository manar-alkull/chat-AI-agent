// See https://aka.ms/new-console-template for more information
using OllamaSharp;
using OllamaSharp.Models.Chat;
using System;
using System.IO;
using System.Threading.Tasks;


string ollamaURL = "http://localhost:11434";
string ollamaModel = "gemma3:4b";

Console.WriteLine($"Working with model: "+ollamaModel);
Console.WriteLine($"Ollama URL: "+ ollamaURL);
Console.WriteLine($"Start talking to the bot:");

await Program.Chat(ollamaURL, ollamaModel);

partial class Program
{
/*
    static async Task Main()
    {
        var ollama = new OllamaApiClient("http://localhost:11434");
        ollama.SelectedModel = "gemma3:4b"; // or mistral, phi, etc.

        await foreach (var stream in ollama.GenerateAsync("Explain quantum entanglement simply"))
            Console.Write(stream.Response);

    }
*/
    static async Task Chat(string ollamaClientURL, string modelName)
    {
        var ollama = new OllamaApiClient(ollamaClientURL);
        ollama.SelectedModel = "gemma3:4b"; // or mistral, phi, etc.

        // messages including their roles and tool calls will automatically be tracked within the chat object
        // and are accessible via the Messages property

        var chat = new Chat(ollama);

        var schema=File.ReadAllText("record.schema.jpy");

        var mesasgesUser = new List<Message> {
            new Message(ChatRole.System,"user name is Manar"),
            new Message(ChatRole.System,"user last name is Alkull"),
            new Message(ChatRole.System,"user lives in Turkey"),
        };

        var mesasgesParse = new List<Message> {
            new Message(ChatRole.System,"response is in JSON only with the schema: "+schema),
            new Message(ChatRole.System,"you are a productivity expert that convert natural language to structured data that will be inserted in DB"),
            new Message(ChatRole.System,"no response other than parsable JSON format"),
            new Message(ChatRole.System,"don't involve ```json in response"),
            new Message(ChatRole.System,$"today's date is "+DateTime.UtcNow),
        };

        chat.Messages = mesasgesParse;

        /*chat.SendAsAsync(ChatRole.System,"user name is Sarah");
        chat.SendAsAsync(ChatRole.User,"my name is Manar");
        chat.SendAsAsync(ChatRole.System,"user lives in Turkey");*/

        while (true)
        {
            var message = Console.ReadLine();
            await foreach (var answerToken in chat.SendAsync(message))
                Console.Write(answerToken);
            Console.WriteLine();
        }

    }
}