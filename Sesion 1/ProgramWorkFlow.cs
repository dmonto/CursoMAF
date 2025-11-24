using GeminiDotnet;
using GeminiDotnet.Extensions.AI;
using System;
using Microsoft.Agents.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.AI;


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

        // --- Configuración del cliente Gemini y los Agentes con MAF ---

        // 1. Configurar el cliente de Gemini usando el proveedor de servicios de .NET.
        var options = new GeminiClientOptions
        {
            ApiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY")!,
            ModelId = "gemini-2.5-pro" 
        };

        // El constructor solo necesita las opciones
        IChatClient geminiClient = new GeminiChatClient(options);

        // --- PASO 1: Definir los agentes especializados del pipeline ---

        // Agente 1: Resumir la consulta inicial.
        var resumenAgent = new ChatClientAgent(
            geminiClient,
            name: "ResumenAgent",
            instructions: @"
                Eres un asistente de IA.
                Tu tarea es resumir la siguiente consulta de forma clara y concisa.
                Solo debes devolver el resumen, sin texto adicional."
        );

        // Agente 2: Evaluar el resumen y proponer acciones.
        var accionesAgent = new ChatClientAgent(
            geminiClient,
            name: "AccionesAgent",
            instructions: @"
                Basado en el siguiente resumen, evalúa la viabilidad y propón acciones concretas.
                Solo debes devolver la evaluación y las acciones, sin texto adicional.
                El texto que recibas será el resumen."
        );

        // Agente 3: Generar una pregunta basada en las acciones propuestas.
        var preguntaAgent = new ChatClientAgent(
            geminiClient,
            name: "PreguntaAgent",
            instructions: @"
                Basado en la siguiente evaluación y acciones, genera una pregunta de seguimiento relevante para el usuario.
                La pregunta debe ser abierta y fomentar la continuación de la conversación.
                Solo debes devolver la pregunta, sin texto adicional."
        );

        // --- PASO 2: Ejecutar el pipeline de agentes en secuencia ---

        var s_consulta = "Cómo fabrico un reactor de fusion.";

        // Ejecutar el primer agente del pipeline: Resumir.
        var s_resultadoPaso1 = await resumenAgent.RunAsync(s_consulta);

        // Ejecutar el segundo agente, pasando el resultado del primero como entrada.
        var s_resultadoPaso2 = await accionesAgent.RunAsync(s_resultadoPaso1.ToString());

        // Ejecutar el tercer agente, pasando el resultado del segundo como entrada.
        var s_resultadoPaso3 = await preguntaAgent.RunAsync(s_resultadoPaso2.ToString());

        // --- PASO 3: Mostrar los resultados ---
        Console.WriteLine("--- Resumen de la Consulta ---");
        Console.WriteLine(s_resultadoPaso1);
        Console.WriteLine("\n--- Evaluación y Acciones Propuestas ---");
        Console.WriteLine(s_resultadoPaso2);
        Console.WriteLine("\n--- Pregunta de Seguimiento ---");
        Console.WriteLine(s_resultadoPaso3);
    }
}