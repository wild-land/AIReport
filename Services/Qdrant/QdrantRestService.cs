using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AIStatement.Api.Services.Qdrant
{
    public class QdrantRestService : IQdrantRestService
    {
        private readonly HttpClient _httpClient;

        public QdrantRestService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("QdrantClient");
        }

        public async Task<bool> CollectionExistsAsync(string collectionName)
        {
            var response = await _httpClient.GetAsync($"collections/{collectionName}");
            return response.IsSuccessStatusCode;
        }

        public async Task CreateCollectionAsync(string collectionName, int vectorSize)
        {
            var payload = new
            {
                vectors = new
                {
                    size = vectorSize,
                    distance = "Cosine"
                }
            };
            
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"collections/{collectionName}", content);
            response.EnsureSuccessStatusCode();
        }

        public async Task UpsertPointsAsync(string collectionName, List<QdrantPoint> points)
        {
            if (points == null || points.Count == 0) return;

            var upsertPayload = new
            {
                points = points.Select(p => new
                {
                    id = p.Id.ToString(),
                    vector = p.Vector,
                    payload = p.Payload
                }).ToArray()
            };

            var content = new StringContent(JsonSerializer.Serialize(upsertPayload), Encoding.UTF8, "application/json");
            // 使用 wait=true 确保写入后立即一致，适合数据量不大的场景
            var response = await _httpClient.PutAsync($"collections/{collectionName}/points?wait=true", content);
            response.EnsureSuccessStatusCode();
        }

        public async Task<List<QdrantSearchResult>> SearchAsync(string collectionName, float[] vector, int limit = 3, double scoreThreshold = 0.35)
        {
            var searchPayload = new
            {
                vector = vector,
                limit = limit,
                with_payload = true,
                score_threshold = scoreThreshold
            };

            var content = new StringContent(JsonSerializer.Serialize(searchPayload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"collections/{collectionName}/points/search", content);

            if (!response.IsSuccessStatusCode) return new List<QdrantSearchResult>();

            var jsonString = await response.Content.ReadAsStringAsync();
            var jsonNode = JsonNode.Parse(jsonString);
            var results = jsonNode?["result"]?.AsArray();

            var list = new List<QdrantSearchResult>();
            if (results != null)
            {
                foreach (var item in results)
                {
                    list.Add(new QdrantSearchResult
                    {
                        Id = item?["id"]?.ToString() ?? string.Empty,
                        Score = item?["score"]?.GetValue<double>() ?? 0,
                        Payload = item?["payload"]
                    });
                }
            }
            return list;
        }
    }
}
