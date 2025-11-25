
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using GeminiDotnet;
using Microsoft.Agents.AI;
using GeminiDotnet.Extensions.AI;
using Microsoft.Extensions.AI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// --- CLASE PARA EL DOCUMENTO DE EMBEDDING EN MONGODB ---
public class EmbeddingDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("Text")]
    public string Text { get; set; } = string.Empty;

    [BsonElement("Vector")]
    public float[]? Vector { get; set; }
}


// --- CLASE PRINCIPAL DEL PROGRAMA ---
public class ProgramRAGEmbeddings
{
    // --- PUNTO DE EJECUCIÓN ---
    public static async Task Main()
    {
        // 1. Configurar la conexión a MongoDB
        string? connectionString = Environment.GetEnvironmentVariable("MONGODB_CONN_STRING");
        if (string.IsNullOrEmpty(connectionString))
        {
            Console.WriteLine("Error: La variable de entorno 'MONGODB_CONN_STRING' no está configurada.");
            return;
        }

        const string databaseName = "CursoSK";
        const string collectionName = "Embeddings";

        var client = new MongoClient(connectionString);
        var collection = client.GetDatabase(databaseName).GetCollection<EmbeddingDocument>(collectionName);

        // 2. Generar un vector de consulta usando Gemini
        Console.WriteLine("--- Generando embedding para la consulta ---");

        var s_apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        var s_embeddingModelId = "gemini-embedding-001";
        var s_chatModelId = "gemini-2.5-flash"; // Modelo para la generación de respuesta

        if (string.IsNullOrEmpty(s_apiKey))
        {
            throw new Exception("Configura la variable de entorno GEMINI_API_KEY.");
        }

        // Usar el cliente base de GeminiDotnet directamente
        var geminiClient = new GeminiClient(new GeminiClientOptions
        {
            ApiKey = s_apiKey,
            ModelId = s_embeddingModelId
        });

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

        // Define la pregunta que quieres usar para la búsqueda
        string consulta = "¿Qué es la fusión nuclear?";
        Console.WriteLine($"Consulta: '{consulta}'");

        // Genera el embedding para la consulta.
        // GenerateAsync espera una lista de textos y devuelve una lista de embeddings.
        // Creamos una lista con nuestra única consulta y tomamos el primer resultado.
        var embeddingResponse = await embeddingGenerator.GenerateAsync(new List<string> { consulta });
        List<float[]> embeddings = embeddingResponse.Select(e => e.Vector.ToArray()).ToList();

        int dimensionesPorVector = embeddings[0].Length;
        int cantidadVectores = embeddings.Count;

        float[] vectorConcatenado = new float[dimensionesPorVector * cantidadVectores];

        for (int i = 0; i < cantidadVectores; i++)
        {
            Array.Copy(embeddings[i], 0, vectorConcatenado, i * dimensionesPorVector, dimensionesPorVector);
        }        
        // Tomamos el primer vector de la lista de embeddings.

        // --- COMPROBACIÓN DE DIMENSIONES ---
        Console.WriteLine($"COMPROBACIÓN: El vector generado tiene {vectorConcatenado.Length} dimensiones.\n");

        // 3. Realizar la búsqueda semántica en MongoDB para obtener el contexto
        List<string> l_contexto;
        try
        {
            Console.WriteLine("--- Iniciando Búsqueda Semántica en MongoDB ---");
            l_contexto = await BuscarVectorialAsync(collection, vectorConcatenado, k: 3); // Buscamos los 3 más relevantes
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ocurrió un error durante la búsqueda: {ex.Message}");
            return; // Salir si no podemos obtener el contexto
        }

        // 4. Configurar y usar el agente de IA para generar la respuesta
        Console.WriteLine("\n--- Configurando agente de IA para responder ---");

        // Configurar cliente de chat de Gemini
        IChatClient geminiChatClient = new GeminiChatClient(new GeminiClientOptions
        {
            ApiKey = s_apiKey,
            ModelId = s_chatModelId
        });

        // Crear el agente con instrucciones para usar el contexto
        AIAgent agent = new ChatClientAgent(
            geminiChatClient,
            name: "RAGAgent",
            instructions: "Eres un asistente experto. Responde la pregunta del usuario basándote únicamente en el contexto proporcionado. Si la respuesta no está en el contexto, indica que no tienes suficiente información. Responde en español."
        );

        // Construir el prompt final para el agente
        var sb_prompt = new StringBuilder();
        sb_prompt.AppendLine("Contexto:");
        int n_i = 1;
        foreach (var chunk in l_contexto)
        {
            sb_prompt.AppendLine($"- Fragmento {n_i++}: {chunk}");
        }
        sb_prompt.AppendLine($"\nPregunta: {consulta}");
        sb_prompt.AppendLine("\nRespuesta:");

        Console.WriteLine("\n--- Enviando pregunta y contexto al agente ---");
        Console.WriteLine(sb_prompt.ToString());

        // Ejecutar el agente y obtener la respuesta
        var response = await agent.RunAsync(sb_prompt.ToString());

        Console.WriteLine("\n--- Respuesta Final del Agente (RAG) ---");
        Console.WriteLine(response);
        Console.WriteLine("\n--- Proceso RAG Finalizado ---");
    }

    // --- FUNCIÓN DE BÚSQUEDA SEMÁNTICA ---
    public static async Task<List<string>> BuscarVectorialAsync(
        IMongoCollection<EmbeddingDocument> collection,
        float[] queryVector,
        int k = 5)
    {
        const string indexName = "vector_index";

        var pipeline = new BsonDocument[]
        {
            new BsonDocument("$vectorSearch", new BsonDocument
            {
                { "index", indexName },
                { "path", "Vector" },
                { "queryVector", new BsonArray(queryVector) },
                { "numCandidates", k * 10 }, // Número de candidatos a considerar, un múltiplo de k
                { "limit", k }
            }),
            new BsonDocument("$project", new BsonDocument
            {
                { "_id", 0 },
                { "Text", 1 },
                { "score", new BsonDocument { { "$meta", "vectorSearchScore" } } }
            })
        };

        var results = await collection.AggregateAsync<BsonDocument>(pipeline);
        var resultsList = await results.ToListAsync();
        var contextChunks = new List<string>();

        Console.WriteLine($"Top {k} resultados más similares (usando $vectorSearch):");

        if (!resultsList.Any())
        {
            Console.WriteLine("No se encontraron resultados con $vectorSearch. Posibles causas:");
            Console.WriteLine("1. El índice vectorial en MongoDB (llamado 'vector_index') no está configurado correctamente.");
            Console.WriteLine("2. La colección está vacía o los documentos no tienen el campo 'Vector'.");
            Console.WriteLine("3. La consulta de búsqueda no arrojó ninguna coincidencia.");
        }
        else
        {
            foreach (var doc in resultsList)
            {
                var text = doc["Text"].AsString;
                contextChunks.Add(text);
                Console.WriteLine($"Texto: {text}");
                Console.WriteLine($"Puntuación de Similitud: {doc["score"]}");
                Console.WriteLine();
            }
        }
        return contextChunks;
    }

    // ---  MUESTRA TODOS LOS DOCS Y CALCULA SIMILITUD ---
    public static async Task MostrarTodosLosDocumentosAsync(
        IMongoCollection<EmbeddingDocument> collection,
        float[] queryVector)
    {
        Console.WriteLine("\n--- Mostrando TODOS los documentos y su similitud calculada ---");

        // Recupera todos los documentos de la colección
        var todosLosDocumentos = await collection.Find(new BsonDocument()).ToListAsync();

        if (!todosLosDocumentos.Any())
        {
            Console.WriteLine("La colección 'Embeddings' está completamente vacía.");
            return;
        }

        Console.WriteLine($"Se encontraron {todosLosDocumentos.Count} documentos en total.");

        // Itera sobre cada documento para calcular y mostrar su similitud
        foreach (var doc in todosLosDocumentos)
        {
            if (doc.Vector == null || !doc.Vector.Any())
            {
                Console.WriteLine($"Texto: {doc.Text}");
                Console.WriteLine("Este documento no tiene un vector para comparar.");
                Console.WriteLine();
                continue;
            }

            // Calcula la similitud del coseno
            var similitud = CalcularSimilitudCoseno(queryVector, doc.Vector);

            Console.WriteLine($"Texto: {doc.Text}");
            Console.WriteLine($"Similitud de Coseno (calculada): {similitud:F8}"); // Formateado para claridad
            Console.WriteLine();
        }
    }

    // --- CÁLCULO DE SIMILITUD DEL COSENO ---
    public static double CalcularSimilitudCoseno(float[] vecA, float[] vecB)
    {
        if (vecA.Length != vecB.Length)
        {
            throw new ArgumentException("Los vectores deben tener la misma dimensión.");
        }

        double productoPunto = 0.0;
        double magnitudA = 0.0;
        double magnitudB = 0.0;

        for (int i = 0; i < vecA.Length; i++)
        {
            productoPunto += vecA[i] * vecB[i];
            magnitudA += vecA[i] * vecA[i];
            magnitudB += vecB[i] * vecB[i];
        }

        magnitudA = Math.Sqrt(magnitudA);
        magnitudB = Math.Sqrt(magnitudB);

        if (magnitudA == 0 || magnitudB == 0)
        {
            return 0; // Evitar división por cero
        }

        return productoPunto / (magnitudA * magnitudB);
    }
}
