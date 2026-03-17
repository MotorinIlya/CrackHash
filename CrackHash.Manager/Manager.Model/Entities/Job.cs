namespace Manager.Model.Entities;

public class Job(string id, List<(string, bool)> workers, string hash, int maxLength)
{
    public string Id { get; init; } = id;
    public List<(string, bool)> Workers { get; set; } = workers;
    public List<string> Words { get; set; } = [];
    public string Hash { get; init; } = hash;
    public int MaxLength { get; init; } =  maxLength;
    public Status JobStatus { get; set; } = Status.InQueue;
}