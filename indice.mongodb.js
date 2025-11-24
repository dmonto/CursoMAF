use("CursoSK");

db.runCommand({
  createIndexes: "Embeddings",
  indexes: [
    {
      name: "vector_search_idx",
      key: { "$**": "hashed" }, // clave dummy porque es obligatoria pero no se usa para vector
      "vectorIndex": {
        "fields": [
          {
            path: "Vector",
            type: "vector",
            similarity: "cosine",
            numDimensions: 3072
          },
          {
            path: "Text",
            type: "string" // filtro opcional para búsqueda
          }
        ]
      }
    }
  ]
});
