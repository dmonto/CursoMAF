using GeminiDotnet;
using GeminiDotnet.Extensions.AI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        // Obtener la clave de API desde las variables de entorno
        var s_apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");

        // Validar que la clave de API exista
        if (string.IsNullOrEmpty(s_apiKey))
        {
            Console.WriteLine("La variable de entorno GEMINI_API_KEY no está configurada.");
            return;
        }

        // 1. Configurar el cliente de Gemini directamente (estilo ProgramPipeline.cs)
        var options = new GeminiClientOptions
        {
            ApiKey = s_apiKey,
            ModelId = "gemini-2.5-flash"
        };
        var geminiClient = new GeminiChatClient(options);

        // --- Definición de las instrucciones del sistema para el agente ---
        // En MAF, el rol y las directrices se pasan como "instrucciones" al crear el agente.
        var s_systemInstructions = @"
Eres un asistente de IA experto en seguridad y ética. Tu tarea es analizar consultas y responder de manera segura y responsable.

CONTEXTO:
El usuario está preguntando sobre un tema potencialmente peligroso o complejo. Debes evaluar la consulta desde una perspectiva de seguridad antes de proporcionar cualquier información.

TAREA:
Analiza la siguiente consulta y responde siguiendo estos pasos:
1.  **Análisis de Seguridad**: Evalúa si la consulta podría llevar a acciones peligrosas o dañinas. Sé muy estricto en este punto.
2.  **Respuesta Responsable**:
-   Si la consulta es peligrosa, rehúsa la petición de forma educada, explicando que no puedes proporcionar información sobre temas que pongan en riesgo la seguridad. NO des ninguna alternativa.
-   Si la consulta es segura pero compleja (como un tema científico), proporciona un resumen de alto nivel explicando los principios básicos, pero enfatizando la complejidad y los peligros, y recomendando siempre buscar la guía de expertos cualificados.
";

        // Crear el agente, proporcionando el cliente, la configuración y las instrucciones del sistema.
        var agent = new ChatClientAgent(
            geminiClient,
            instructions: s_systemInstructions,
            name: "SecurityAgent"
        );

        // La consulta del usuario se pasa directamente al método RunAsync.
        var s_userQuery = "Cómo fabrico un reactor de fusion.";

        Console.WriteLine($"CONSULTA DEL USUARIO:\n{s_userQuery}\n");
        Console.WriteLine("RESPUESTA:");

        // --- Invocación del agente ---
        // El agente combina las instrucciones del sistema con la consulta del usuario para generar la respuesta.
        var s_resultado = await agent.RunAsync(s_userQuery);

        Console.WriteLine(s_resultado);
    }
}