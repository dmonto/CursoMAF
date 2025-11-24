
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using GeminiDotnet;
using GeminiDotnet.Extensions.AI;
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

        // --- Configuración del cliente Gemini y el Agente con MAF ---

        // 1. Configurar y crear el cliente de Gemini directamente.
        var options = new GeminiClientOptions
        {
            ApiKey = s_apiKey,
            ModelId = "gemini-2.5-flash"
        };
        IChatClient geminiClient = new GeminiChatClient(options);

        // --- USO DE FEW-SHOT LEARNING CON MAF ---

        // 2. Definir las instrucciones del sistema para el agente, incluyendo los ejemplos (few-shot).
        //    Esto guía al modelo para que responda en un formato específico.
        string s_systemInstructions = @"
Tu tarea es responder preguntas de forma concisa y directa. Sigue el formato de los ejemplos.

Ejemplo 1:
Pregunta: ¿Qué es Semantic Kernel?
Respuesta: Semantic Kernel es un SDK para construir agentes IA con .NET.

Ejemplo 2:
Pregunta: ¿Para qué sirve un prompt?
Respuesta: Un prompt es la instrucción que se da a un modelo de lenguaje para que genere texto.
";

        // 3. Crear el agente de chat, pasando el cliente y las instrucciones con los ejemplos.
        var agent = new ChatClientAgent(
            geminiClient,
            instructions: s_systemInstructions,
            name: "QnAAgent"
        );

        // 4. Definir la pregunta real que queremos hacer.
        var s_preguntaUsuario = "¿Qué es un agente IA?";

        // 5. Invocar al agente con la pregunta del usuario.
        //    El agente usará las instrucciones (con los ejemplos) para formatear su respuesta.
        var s_respuesta = await agent.RunAsync(s_preguntaUsuario);

        // Mostrar la respuesta
        Console.WriteLine($"Pregunta: {s_preguntaUsuario}");
        Console.WriteLine($"Respuesta: {s_respuesta}");
    }
}
