using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using GeminiDotnet;
using GeminiDotnet.Extensions.AI;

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

        // --- Configuración del cliente Gemini y el Agente con MAF (estilo ProgramPipeline.cs) ---

        // 1. Configurar y crear el cliente de Gemini directamente.
        var options = new GeminiClientOptions
        {
            ApiKey = s_apiKey,
            ModelId = "gemini-2.5-flash"
        };
        IChatClient geminiClient = new GeminiChatClient(options);

        // 2. Definir las instrucciones del sistema para el agente.
        //    Esta es la parte estática de la plantilla original.
        var s_systemInstructions = @"
Eres un asistente experto en retail.
Tu objetivo es sugerir productos relevantes basados en el historial y los intereses del cliente.
Mantén el tono amigable y breve.";

        // 3. Crear el agente de chat, pasando el cliente y las instrucciones.
        var agent = new ChatClientAgent(
            geminiClient,
            instructions: s_systemInstructions,
            name: "RetailAssistantAgent"
        );

        // --- Invocación del Agente con datos dinámicos ---

        // 4. Preparar los datos dinámicos que se insertarán en la consulta.
        var d_datosCliente = new Dictionary<string, string>
        {
            { "HistorialCompras", "Zapatos deportivos y ropa casual" },
            { "InteresesCliente", "running y entrenamiento" }
        };

        // 5. Formatear la consulta del usuario para incluir los datos dinámicos.
        //    Esto reemplaza el sistema de plantillas de Semantic Kernel.
        var s_userQuery = @$"
El cliente tiene este historial: {d_datosCliente["HistorialCompras"]}.
Sugiere tres productos adecuados para sus intereses en '{d_datosCliente["InteresesCliente"]}'.";

        // 6. Invocar al agente con la consulta formateada.
        var s_recomendacion = await agent.RunAsync(s_userQuery);

        // Mostrar la respuesta
        Console.WriteLine(s_recomendacion);
    }
}