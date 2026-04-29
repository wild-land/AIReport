using System.Text.Json.Nodes;

namespace AIStatement.Api.Services.Qdrant
{
    public interface IQdrantRestService
    {
        Task<bool> CollectionExistsAsync(string collectionName);
        Task CreateCollectionAsync(string collectionName, int vectorSize);
        Task UpsertPointsAsync(string collectionName, List<QdrantPoint> points);
        Task<List<QdrantSearchResult>> SearchAsync(string collectionName, float[] vector, int limit = 3, double scoreThreshold = 0.35);
    }

    public class QdrantPoint
    {
        public Guid Id { get; set; }
        public float[] Vector { get; set; } = Array.Empty<float>();
        public Dictionary<string, object> Payload { get; set; } = new();
    }

    public class QdrantSearchResult
    {
        public string Id { get; set; } = string.Empty;
        public double Score { get; set; }
        public JsonNode? Payload { get; set; }
    }
}
