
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
            ApiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY"),
            ModelId = "gemini-2.5-flash" // Actualizado para usar flash como en el ejemplo
        };

        // El constructor solo necesita las opciones
        IChatClient geminiClient = new GeminiChatClient(options);

        AIAgent agent = new ChatClientAgent(
            geminiClient,
            instructions: "Eres un agente de soporte amigable y respondes en español.",
            name: "GeminiSupportAgent"
        );

        // Variables para el prompt, similar a KernelArguments
        var s_customerName = "Juan";
        var s_purchaseHistory = "Compra reciente de smartphone";

        // Construir el prompt usando interpolación de cadenas
        var s_prompt = $"Hola {s_customerName}, veo que compraste un {s_purchaseHistory}. Completa este saludo con unas recomendaciones de artículos";

        // Ejecuta el agente y muestra la respuesta
        Console.WriteLine("Preguntando al agente de soporte...");
        Console.WriteLine($"\nPrompt: {s_prompt}\n");
        var response = await agent.RunAsync(s_prompt);
        Console.WriteLine($"Respuesta: {response}");
    }
}
