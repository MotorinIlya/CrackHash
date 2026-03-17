namespace Worker.Model.Entities;

public class Job
{
    public Job(string jobId, 
            int partNumber, 
            string hash, 
            int maxLength, 
            List<string> alphabet, 
            List<string> firstAlphabet)
    {
        JobId = jobId;
        PartNumber = partNumber;
        Hash = hash;
        MaxLength = maxLength;
        Alphabet = alphabet;
        FirstAlphabet = firstAlphabet;
    }

    public string JobId { get; init; }
    public int PartNumber { get; init; }
    public string Hash { get; init; }
    public int MaxLength { get; init; }
    public List<string> Alphabet { get; init; }
    public List<string> FirstAlphabet { get; init; }
}