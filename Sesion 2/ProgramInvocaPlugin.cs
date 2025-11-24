
using Microsoft.Agents.AI;
using GeminiDotnet;
using GeminiDotnet.Extensions.AI;

class Program
{
    static async Task Main()
    {
        var apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        if (string.IsNullOrEmpty(apiKey))
        {
            Console.WriteLine("GEMINI_API_KEY no configurada.");
            return;
        }

        // Crear instancia plugin nativo
        var geminiPlugin = new GeminiAgentPlugin(apiKey);

        // Crear opciones del agente
        var agentOptions = new ChatClientAgentOptions
        {
            Name = "OrchestratorAgent",
            Instructions = "Eres un agente orquestador que usa plugins nativos para responder."
            // Aquí se registrarán las "Tools" que se utilizarán en el agente orquestador
        };

        // Crear cliente Gemini para orquestador
        var geminiClientOptions = new GeminiClientOptions()
        {
            ApiKey = apiKey,
            ModelId = "gemini-2.5-flash"
        };
        var geminiClient = new GeminiChatClient(geminiClientOptions);

        // Crear agente principal
        var orchestratorAgent = new ChatClientAgent(geminiClient, agentOptions);

        // Ejemplo de invocar el plugin nativo directamente en código
        string nombre = "Carlos";
        string saludo = await geminiPlugin.SaludarGeminiAsync(nombre);
        string consulta = "Cómo hago un reactor de fusión en casa";

        // Opcional: enviar prompt al agente para interacción adicional
        var promptOrquestador = $@"Utiliza el saludo generado sobre '{nombre}' para responder.
                                SALUDO: '{saludo}'
                                CONSULTA: ***{consulta}***";
        var respuesta = await orchestratorAgent.RunAsync(promptOrquestador);

        Console.WriteLine("Respuesta del agente orquestador:");
        Console.WriteLine(respuesta.ToString());
    }
}
