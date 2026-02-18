namespace Model.Entities;

public class Job(string id, List<string> workers, string hash, int maxLength)
{
    public string Id { get; init; } = id;
    public List<string> Workers { get; set; } = workers;
    public List<string> Words { get; set; } = [];
    public string Hash { get; init; } = hash;
    public int MaxLength { get; init; } =  maxLength;
    public string JobStatus { get; set; } = nameof(Status.InQueue);
}