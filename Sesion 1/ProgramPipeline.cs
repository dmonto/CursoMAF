
using GeminiDotnet;
using GeminiDotnet.Extensions.AI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

class Program
{
    static async Task Main(string[] args)
    {
        // Obtener la clave de API desde las variables de entorno
        var s_apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        if (string.IsNullOrEmpty(s_apiKey))
        {
            throw new Exception("Por favor, configura la variable de entorno GEMINI_API_KEY.");
        }

        // --- PASO 1: Configurar el agente de MAF ---
        var options = new GeminiClientOptions
        {
            ApiKey = s_apiKey,
            ModelId = "gemini-2.5-flash" // Modelo a utilizar
        };
        IChatClient geminiClient = new GeminiChatClient(options);

        // Crear el agente con instrucciones sobre su comportamiento
        AIAgent agent = new ChatClientAgent(
            geminiClient,
            instructions: "Eres un asistente que responde preguntas de forma concisa y directa.",
            name: "StoreInfoAgent"
        );

        // --- PASO 2: Preparar la plantilla y los argumentos del prompt ---

        // Crear un diccionario para los argumentos, similar a KernelArguments
        var d_prompt_args = new Dictionary<string, string>
        {
            { "Info", "La tienda está en Murcia y abre de 9 a 15h" },
            { "NombreUsuario", "Ana" },
            { "MensajeUsuario", "¿A qué hora abre la tienda?" }
        };

        // Definir la plantilla del prompt
        var s_prompt_template = "Responde a la siguiente consulta del usuario '{{NombreUsuario}}' teniendo en cuenta la información siguiente: '{{Info}}'. La consulta es: '{{MensajeUsuario}}'. No incluyas texto adicional, solo el dato solicitado.";

        // Renderizar el prompt final sustituyendo los marcadores de posición
        var s_final_prompt = s_prompt_template
            .Replace("{{Info}}", d_prompt_args["Info"])
            .Replace("{{NombreUsuario}}", d_prompt_args["NombreUsuario"])
            .Replace("{{MensajeUsuario}}", d_prompt_args["MensajeUsuario"]);

        // --- PASO 3: Ejecutar el agente y mostrar la respuesta ---
        Console.WriteLine("--- Invocando al Agente con el Prompt ---");
        Console.WriteLine(s_final_prompt);

        // Invocar al agente con el prompt construido
        var response = await agent.RunAsync(s_final_prompt);

        // Guardar la respuesta en el diccionario de argumentos
        d_prompt_args["respuestaGenerada"] = response.ToString();

        // Imprimir la respuesta directa del agente
        Console.WriteLine("\n--- Respuesta del Agente ---");
        Console.WriteLine(response.ToString());

        // Imprimir el valor del nuevo argumento para verificar que se guardó
        Console.WriteLine("\n--- Argumento Guardado ---");
        Console.WriteLine($"Valor de 'respuestaGenerada': {d_prompt_args["respuestaGenerada"]}");
    }
}
