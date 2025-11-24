using GeminiDotnet;
using GeminiDotnet.Extensions.AI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using System.Text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GeminiDotnet.Models;

class Program
{
    static async Task Main(string[] args)
    {
        // --- PASO 1: Configurar los clientes de Gemini para Chat y Embeddings ---
        var s_apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        var s_embeddingModelId = "text-embedding-004";
        var s_chatModelId = "gemini-1.5-flash";

        if (string.IsNullOrEmpty(s_apiKey))
        {
            throw new Exception("Configura la variable de entorno GEMINI_API_KEY.");
        }

        // Configurar los servicios de Gemini usando DI
        var services = new ServiceCollection();
        services.AddGeminiChatClient(modelId: s_chatModelId, apiKey: s_apiKey);
        services.AddGeminiTextEmbeddingGeneration(modelId: s_embeddingModelId, apiKey: s_apiKey);
        
        var serviceProvider = services.BuildServiceProvider();
        var geminiChatClient = serviceProvider.GetRequiredService<IChatClient>();
        var geminiEmbeddingClient = serviceProvider.GetRequiredService<ITextEmbeddingGeneration>();

        // --- PASO 2: Preparar y guardar información en una memoria simple ---
        Console.WriteLine("Generando embeddings y guardando en memoria...");

        // Datos que queremos almacenar
        var l_documentos = new List<string>
        {
            "Microsoft Agents Framework (MAF) permite crear y orquestar agentes de IA.",
            "Los agentes en MAF pueden interactuar entre sí y con herramientas externas."
        };

        // Estructura para guardar el texto y su embedding
        var l_memoria = new List<(string Texto, float[] Embedding)>();

        foreach (var s_doc in l_documentos)
        {
            var embedding = await geminiEmbeddingClient.GenerateEmbeddingAsync(s_doc);
            l_memoria.Add((s_doc, embedding.ToArray()));
        }
        
        Console.WriteLine("Información guardada en memoria.\n");

        // --- PASO 3: Búsqueda semántica manual ---
        var s_query = "¿Qué es MAF y para qué sirve?";
        Console.WriteLine($"Buscando información relevante para: '{s_query}'\n");

        // Generar embedding para la consulta
        var queryEmbedding = await geminiEmbeddingClient.GenerateEmbeddingAsync(s_query);

        // Calcular similitud y encontrar los mejores resultados
        var searchResults = l_memoria
            .Select(item => new
            {
                Texto = item.Texto,
                Similitud = CalcularSimilitudCoseno(item.Embedding, queryEmbedding.ToArray())
            })
            .Where(item => item.Similitud > 0.7) // Filtrar por relevancia mínima
            .OrderByDescending(item => item.Similitud)
            .Take(2); // Limitar a 2 resultados

        // Construir el contexto con los resultados
        var sb_context = new StringBuilder();
        int n_i = 0;
        foreach (var result in searchResults)
        {
            sb_context.AppendLine($"Contexto {++n_i}: {result.Texto}");
        }

        Console.WriteLine("--- Contexto Encontrado ---");
        Console.WriteLine(sb_context.ToString());
        Console.WriteLine("---------------------------\n");

        // --- PASO 4: Usar el contexto con un agente de MAF ---
        AIAgent agent = new ChatClientAgent(
            geminiChatClient,
            instructions: "Eres un asistente de IA. Responde la pregunta del usuario basándote únicamente en el contexto proporcionado. Responde en español.",
            name: "ContextAwareAgent"
        );

        // Construir el prompt final para el agente
        var s_prompt = $"""
        Contexto:
        {sb_context}

        Pregunta: {s_query}

        Respuesta:
        """;

        Console.WriteLine("Preguntando al agente con el contexto...");
        var response = await agent.RunAsync(s_prompt);
        Console.WriteLine($"\nRespuesta del Agente: {response}");
    }

    // Función para calcular la similitud del coseno entre dos vectores
    public static double CalcularSimilitudCoseno(float[] vectorA, float[] vectorB)
    {
        double productoPunto = 0.0;
        double magnitudA = 0.0;
        double magnitudB = 0.0;

        for (int i = 0; i < vectorA.Length; i++)
        {
            productoPunto += vectorA[i] * vectorB[i];
            magnitudA += Math.Pow(vectorA[i], 2);
            magnitudB += Math.Pow(vectorB[i], 2);
        }

        magnitudA = Math.Sqrt(magnitudA);
        magnitudB = Math.Sqrt(magnitudB);

        if (magnitudA == 0 || magnitudB == 0)
            return 0;
        
        return productoPunto / (magnitudA * magnitudB);
    }
}