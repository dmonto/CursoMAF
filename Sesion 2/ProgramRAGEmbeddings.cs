using GeminiDotnet;
using GeminiDotnet.Extensions.AI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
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
        var s_embeddingModelId = "text-embedding-004";

        if (string.IsNullOrEmpty(s_apiKey))
        {
            throw new Exception("Configura la variable de entorno GEMINI_API_KEY.");
        }

        var services = new ServiceCollection();
        services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(sp =>
        {
            var options = new GeminiDotnet.GeminiClientOptions
            {
                ApiKey = s_apiKey,
                ModelId = s_embeddingModelId
            };
            return new GeminiDotnet.Extensions.AI.GeminiEmbeddingGenerator(options);
        });

        var serviceProvider = services.BuildServiceProvider();

        var embeddingGenerator = serviceProvider.GetRequiredService<IEmbeddingGenerator<string, Embedding<float>>>();

        // Texto para generar embedding
        string texto = "Semantic Kernel es un SDK para construir agentes IA.";

        // Generar embedding usando Gemini embeddings (modelo por defecto)
        var embedding = await embeddingGenerator.GenerateAsync(texto);

        // Crear memoria volátil para guardar información, pasándole el generador de embeddings
        var memoryStore = new VolatileMemoryStore(embeddingGenerator);

        // Guardar texto en memoria con clave "doc1" y metadato
        var metadata = new Dictionary<string, string> { { "Descripción", "Descripción breve" } };
        await memoryStore.SaveInformationAsync("doc1", texto, metadata);

        // Buscar texto en memoria por consulta semántica (3 resultados)
        var resultados = await memoryStore.SearchAsync("¿Qué es Semantic Kernel?", 3);

        // Mostrar resultados encontrados
        foreach (var r in resultados)
        {
            Console.WriteLine($"{r.Key}: {r.Text}");
        }
    }
}