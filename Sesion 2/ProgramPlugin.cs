using GeminiDotnet;
using GeminiDotnet.Extensions.AI;
using System;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using System.ComponentModel;
using System.Threading.Tasks;

/// <summary>
/// Un plugin que utiliza un agente de IA para interactuar con el modelo Gemini.
/// </summary>
public class GeminiAgentPlugin
{
    private readonly AIAgent _agent;

    /// <summary>
    /// Inicializa una nueva instancia de la clase <see cref="GeminiAgentPlugin"/>.
    /// </summary>
    /// <param name="s_apiKey">La clave de API para autenticarse con el servicio de Gemini.</param>
    public GeminiAgentPlugin(string s_apiKey)
    {
        // 1. Configurar las opciones del cliente Gemini
        var options = new GeminiClientOptions
        {
            ApiKey = s_apiKey,
            ModelId = "gemini-2.5-flash" // Puedes cambiar el modelo si lo necesitas
        };

        // 2. Crear una instancia del cliente de chat de Gemini
        IChatClient geminiClient = new GeminiChatClient(options);

        // 3. Crear un agente de IA que use el cliente de Gemini
        _agent = new ChatClientAgent(
            geminiClient,
            name: "GeminiPluginAgent",
            instructions: "Eres un asistente de IA útil. Responde a las preguntas del usuario de forma clara y concisa."
        );
    }

    /// <summary>
    /// Obtiene una respuesta generada por IA a partir de un texto de entrada (prompt).
    /// </summary>
    /// <param name="s_prompt">El texto de entrada para enviar al modelo de IA.</param>
    /// <returns>Una cadena con la respuesta generada o un mensaje de error si falla la operación.</returns>
        public async Task<string> ObtenerRespuestaGenerada(string s_prompt)
    {
        try
        {
            // Ejecuta el agente con el prompt proporcionado
            var response = await _agent.RunAsync(s_prompt);
            
            // Devuelve la respuesta del agente como una cadena
            return response.ToString();
        }
        catch (Exception ex)
        {
            // En caso de error, devuelve un mensaje descriptivo.
            return $"Ocurrió un error al generar la respuesta: {ex.Message}";
        }
    }
}
