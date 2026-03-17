namespace Manager.Model.Entities;

public class Worker(string url, DateTime expired)
{
    public string Url { get; init; } = url;
    public DateTime Expired { get; set; } = expired;
}