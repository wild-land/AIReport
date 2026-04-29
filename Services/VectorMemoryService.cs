using System.Text;
using AIStatement.Api.Models.Api;
using AIStatement.Api.Services.Qdrant;
using Microsoft.SemanticKernel.Embeddings;

namespace AIStatement.Api.Services
{
    public interface IVectorMemoryService
    {
        Task<string> SearchSchemasAsync(string userQuery, int limit = 3);
        Task<string> SearchAliasAsync(string userQuery, int limit = 3);
        Task UpdateSchemaAsync(SchemaUpdateRequest request);
        Task UpdateAliasAsync(AliasDtos request);
    }

    public class VectorMemoryService : IVectorMemoryService
    {
        private readonly ITextEmbeddingGenerationService _embeddingGenerator;
        private readonly IQdrantRestService _qdrantService;
        private const string SchemaCollectionName = "schema_collection";
        private const string AliasCollectionName = "alias_collection";
        
        // 用于实现线程安全的惰性初始化
        private readonly SemaphoreSlim _initLock = new(1, 1);
        private readonly HashSet<string> _initializedCollections = new();
        
        public VectorMemoryService(ITextEmbeddingGenerationService embeddingGenerator, IQdrantRestService qdrantService)
        {
            _embeddingGenerator = embeddingGenerator;
            _qdrantService = qdrantService;
        }

        private async Task EnsureInitializedAsync(string collectionName)
        {
            if (_initializedCollections.Contains(collectionName)) return;

            await _initLock.WaitAsync();
            try
            {
                if (_initializedCollections.Contains(collectionName)) return;

                bool exists = await _qdrantService.CollectionExistsAsync(collectionName);
                if (!exists)
                {
                    // Generate a dummy embedding to determine dimension
                    var dummyEmbedding = await _embeddingGenerator.GenerateEmbeddingsAsync(new[] { "dummy" });
                    var vectorSize = dummyEmbedding[0].Length;

                    await _qdrantService.CreateCollectionAsync(collectionName, vectorSize);
                }
                
                _initializedCollections.Add(collectionName);
            }
            finally
            {
                _initLock.Release();
            }
        }

        public async Task<string> SearchSchemasAsync(string userQuery, int limit = 3)
        {
            await EnsureInitializedAsync(SchemaCollectionName);

            // 1. Generate embedding for user query
            var queryEmbeddings = await _embeddingGenerator.GenerateEmbeddingsAsync(new[] { userQuery });
            var queryVector = queryEmbeddings[0].ToArray();

            // 2. Search in Qdrant
            var results = await _qdrantService.SearchAsync(SchemaCollectionName, queryVector, limit);

            if (results == null || results.Count == 0) return string.Empty;

            // 3. Construct result
            var hitSchemas = new StringBuilder();
            foreach (var result in results)
            {
                if (result.Payload != null && result.Payload["DDL"] != null)
                {
                    hitSchemas.AppendLine(result.Payload["DDL"]?.ToString());
                    hitSchemas.AppendLine();
                }
            }

            return hitSchemas.ToString();
        }

        public async Task UpdateSchemaAsync(SchemaUpdateRequest request)
        {
            await EnsureInitializedAsync(SchemaCollectionName);

            var ddlBuilder = new StringBuilder();
            ddlBuilder.AppendLine($"CREATE TABLE {request.TableName} (");
            
            var lines = new List<string>();
            foreach (var col in request.Columns)
            {
                lines.Add($"    {col.Field} {col.Type} COMMENT '{col.Description}'");
            }
            ddlBuilder.AppendLine(string.Join(",\n", lines));
            ddlBuilder.AppendLine($") COMMENT '{request.TableComment ?? request.TableName}';");

            string content = ddlBuilder.ToString();

            // Qdrant Update
            await UpsertSchemaMemoryAsync(request.TableName, content);
        }

        public async Task<string> SearchAliasAsync(string userQuery, int limit = 3)
        {
            await EnsureInitializedAsync(AliasCollectionName);

            // 1. Generate embedding for user query
            var queryEmbeddings = await _embeddingGenerator.GenerateEmbeddingsAsync(new[] { userQuery });
            var queryVector = queryEmbeddings[0].ToArray();

            // 2. Search in Qdrant
            var results = await _qdrantService.SearchAsync(AliasCollectionName, queryVector, limit);

            if (results == null || results.Count == 0) return string.Empty;

            // 3. Construct result
            var hitSchemas = new StringBuilder();
            foreach (var result in results)
            {
                if (result.Payload != null && result.Payload["Alias"] != null)
                {
                    hitSchemas.AppendLine(result.Payload["Alias"]?.ToString());
                    hitSchemas.AppendLine();
                }
            }

            return hitSchemas.ToString();
        }

        public async Task UpdateAliasAsync(AliasDtos request)
        {
            await EnsureInitializedAsync(AliasCollectionName);
           
            string content = $"{request.Name}->{request.Alias}";

            // Qdrant Update
            await UpsertAliasMemoryAsync(request.Name, content);
        }

        private async Task UpsertSchemaMemoryAsync(string tableName, string content)
        {
            var cleanDescription = ExtractBusinessDescription(tableName, content);
            string searchKey = $"Table: {tableName}\nDescription: {cleanDescription}";
            
            var embeddings = await _embeddingGenerator.GenerateEmbeddingsAsync(new[] { searchKey });
            if (embeddings != null && embeddings.Count > 0)
            {
                var vector = embeddings[0].ToArray();
                var id = GenerateId(tableName);
                
                var point = new QdrantPoint
                {
                    Id = id,
                    Vector = vector,
                    Payload = new Dictionary<string, object>
                    {
                        { "TableName", tableName },
                        { "DDL", content }
                    }
                };

                await _qdrantService.UpsertPointsAsync(SchemaCollectionName, new List<QdrantPoint> { point });
            }
        }

        private async Task UpsertAliasMemoryAsync(string name, string content)
        {
            var embeddings = await _embeddingGenerator.GenerateEmbeddingsAsync(new[] { content });
            if (embeddings != null && embeddings.Count > 0)
            {
                var vector = embeddings[0].ToArray();
                var id = GenerateId(name);
                
                var point = new QdrantPoint
                {
                    Id = id,
                    Vector = vector,
                    Payload = new Dictionary<string, object>
                    {
                        { "Name", name },
                        { "Alias", content }
                    }
                };
                
                await _qdrantService.UpsertPointsAsync(AliasCollectionName, new List<QdrantPoint> { point });
            }
        }

        private string ExtractBusinessDescription(string tableName, string ddl)
        {
            var matches = System.Text.RegularExpressions.Regex.Matches(ddl, @"COMMENT\s+'([^']*)'", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            var sb = new StringBuilder();
            sb.Append(tableName).Append(" "); 
            
            foreach (System.Text.RegularExpressions.Match match in matches)
            {
                if (match.Groups.Count > 1)
                {
                    sb.Append(match.Groups[1].Value).Append(" ");
                }
            }
            
            if (sb.Length <= tableName.Length + 1)
            {
                return ddl.Substring(0, Math.Min(ddl.Length, 500));
            }

            return sb.ToString();
        }

        private Guid GenerateId(string input)
        {
            using (var md5 = System.Security.Cryptography.MD5.Create())
            {
                var hash = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
                return new Guid(hash);
            }
        }
    }
}
