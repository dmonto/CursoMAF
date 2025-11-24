
using GeminiDotnet;
using GeminiDotnet.Extensions.AI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

class Program
{
    static async Task Main(string[] args)
    {
        var options = new GeminiClientOptions
        {
            ApiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY")!,
            ModelId = "gemini-2.5-flash" 
        };

        // El constructor solo necesita las opciones
        IChatClient geminiClient = new GeminiChatClient(options);

        AIAgent agent = new ChatClientAgent(
            geminiClient,
            instructions: "Eres un agente usando Gemini 2.5 y respondes en español y en no más de 3 frases.",
            name: "GeminiAgent"
        );

        // Ejecuta el agente y muestra la respuesta
        Console.WriteLine("Preguntando al agente... por favor espera.");
        var response = await agent.RunAsync("¿Por qué el cielo es azul?");
        Console.WriteLine($"Gemini: {response}");
    }
}