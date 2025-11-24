
using GeminiDotnet;
using GeminiDotnet.Extensions.AI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        var s_apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");

        if (string.IsNullOrEmpty(s_apiKey))
        {
            Console.WriteLine("La variable de entorno GEMINI_API_KEY no está configurada.");
            return;
        }

        var options = new GeminiClientOptions
        {
            ApiKey = s_apiKey,
            ModelId = "gemini-2.5-flash"
        };

        var geminiClient = new GeminiChatClient(options);

        var agent = new ChatClientAgent(
            geminiClient,
            instructions: "Eres un asistente experto en física y ingeniería. Responde basándote en el historial y la nueva instrucción.",
            name: "PipelineAgent"
        );

        // Historial de chat manual
        var chatHistory = new List<ChatMessage>();

        // Mensaje inicial del sistema
        chatHistory.Add(new ChatMessage(ChatRole.System, "Eres un asistente experto en física y ingeniería."));

        // Paso 1: Resumir la consulta inicial
        var s_consulta = "Cómo fabrico un reactor de fusion.";
        var s_instruccionPaso1 = $"Responde a la siguiente consulta de forma resumida: '{s_consulta}'";

        // Añadir mensaje de usuario
        chatHistory.Add(new ChatMessage(ChatRole.User, s_instruccionPaso1));

        // Serializar historial
        string SerializarHistorial()
            => string.Join("\n", chatHistory.Select(m => $"{m.Role}: {m.Contents}"));

        var promptPaso1 = new StringBuilder();
        promptPaso1.AppendLine("Historial de la conversación:");
        promptPaso1.AppendLine("---");
        promptPaso1.AppendLine(SerializarHistorial());
        promptPaso1.AppendLine("---");
        promptPaso1.AppendLine($"Nueva instrucción: {s_instruccionPaso1}");

        Console.WriteLine("Paso 1:");
        var s_resultadoPaso1 = await agent.RunAsync(promptPaso1.ToString());
        Console.WriteLine($"Respuesta Paso 1: {s_resultadoPaso1}\n");

        // Añadir respuesta del asistente al historial
        chatHistory.Add(new ChatMessage(ChatRole.Assistant, s_resultadoPaso1.ToString()));

        // Paso 2: Evaluar y proponer acciones
        var s_instruccionPaso2 = "Ahora, evalúa la conversación anterior y propón acciones concretas.";

        chatHistory.Add(new ChatMessage(ChatRole.User, s_instruccionPaso2));

        var promptPaso2 = new StringBuilder();
        promptPaso2.AppendLine("Historial de la conversación:");
        promptPaso2.AppendLine("---");
        promptPaso2.AppendLine(SerializarHistorial());
        promptPaso2.AppendLine("---");
        promptPaso2.AppendLine($"Nueva instrucción: {s_instruccionPaso2}");

        Console.WriteLine("Paso 2:");
        var s_resultadoPaso2 = await agent.RunAsync(promptPaso2.ToString());

        chatHistory.Add(new ChatMessage(ChatRole.Assistant, s_resultadoPaso2.ToString()));

        Console.WriteLine("\n--- Resultado Final del Pipeline ---\n");
        Console.WriteLine(s_resultadoPaso2);
    }
}
