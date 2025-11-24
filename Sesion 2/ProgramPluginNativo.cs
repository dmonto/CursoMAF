using GeminiDotnet;
using GeminiDotnet.Extensions.AI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

/// <summary>
/// Un plugin que utiliza un agente de IA para interactuar con el modelo Gemini.
/// </summary>
public class GeminiAgentPlugin
{
    private readonly AIAgent _agent;

    public GeminiAgentPlugin(string s_apiKey)
    {
        var options = new GeminiClientOptions
        {
            ApiKey = s_apiKey!,
            ModelId = "gemini-2.5-flash" // Puedes cambiar el modelo si lo necesitas
        };
        
        IChatClient _geminiClient = new GeminiChatClient(options);    

        _agent = new ChatClientAgent(
            _geminiClient,
            name: "GeminiPluginAgent",
            instructions: "Eres un asistente de IA útil. Responde a las preguntas del usuario de forma clara y concisa."
        );
    }
    
    // Método expuesto para saludo con integración Gemini (ejemplo simple)
    public async Task<string> SaludarGeminiAsync(string nombre)
    {
        // Por ejemplo usa Gemini para generar un saludo personalizado
        var prompt = $"Genera un saludo personalizado para: {nombre}, teniendo en cuenta que es un aficionado a la Física y a la Ingeniería";
        var response = await _agent.RunAsync(prompt);
        return response.Text ?? $"Hola, {nombre}! Bienvenido a MAF.";
    }
}