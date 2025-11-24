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

namespace MAFSample
{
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

            var documentos = new List<string>
            {
                "Microsoft Agents Framework (MAF) permite crear y orquestar agentes de IA.",
                "Los agentes en MAF pueden interactuar entre sí y con herramientas externas."
            };

            var memoria = new List<(string Texto, Embedding<float> Embedding)>();

            foreach (var doc in documentos)
            {
                var embedding = await embeddingGenerator.GenerateAsync(doc);
                memoria.Add((doc, embedding));
                Console.WriteLine($"Información guardada en memoria: {doc}");
            }

            var consulta = "¿Qué es MAF y para qué sirve?";
            var queryEmbedding = await embeddingGenerator.GenerateAsync(consulta);

            var resultados = memoria
                .Select(item => new
                {
                    Texto = item.Texto,
                    Similitud = CalcularSimilitudCoseno(item.Embedding.Vector, queryEmbedding.Vector)
                })
                .Where(x => x.Similitud > 0.6)
                .OrderByDescending(x => x.Similitud)
                .Take(2);

            var sb_contexto = new StringBuilder();
            int i = 0;
            foreach (var r in resultados)
            {
                Console.WriteLine($"Contexto {++i}: {r.Texto}");
            }
        }

        public static double CalcularSimilitudCoseno(ReadOnlyMemory<float> v1, ReadOnlyMemory<float> v2)
        {
            var s1 = v1.Span;
            var s2 = v2.Span;

            if (s1.Length != s2.Length)
                throw new ArgumentException("Los vectores deben tener la misma longitud.");

            double dot = 0, norm1 = 0, norm2 = 0;
            for (int i = 0; i < s1.Length; i++)
            {
                dot += s1[i] * s2[i];
                norm1 += s1[i] * s1[i];
                norm2 += s2[i] * s2[i];
            }
            double denom = Math.Sqrt(norm1) * Math.Sqrt(norm2);
            Console.WriteLine($"Similitud: {(denom == 0 ? 0 : dot / denom)}");
            return denom == 0 ? 0 : dot / denom;
        }
    }
}
