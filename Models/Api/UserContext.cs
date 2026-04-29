namespace AIStatement.Api.Models.Api
{
    public class UserContext
    {
        public List<string> History { get; set; } = new();
        public string? PendingDSL { get; set; }
        public DateTime LastActiveTime { get; set; } = DateTime.Now;
    }
}
