namespace AIStatement.Api.Models.Api
{
    public class SchemaUpdateRequest
    {
        public string TableName { get; set; } = string.Empty;
        public string? TableComment { get; set; }
        public string? Alias { get; set; }
        public List<SchemaColumn> Columns { get; set; } = new();
    }

    public class SchemaColumn
    {
        public string Field { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Alias { get; set; }
    }
}