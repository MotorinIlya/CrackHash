using System.Security.Cryptography;
using System.Text;
using Worker.Model.Interfaces.Clients;
using Worker.Model.Interfaces.Managers;
using Worker.Model.Interfaces.Storages;
using Schema = Ru.Nsu.Ccfit.Schema.Crack.Hash.Response.CrackHashWorkerResponse;

namespace Worker.Service.Managers;

public class CrackHashManager(
    IJobStorage storage, 
    IManagerClient client, 
    IRequestManager manager) : ICrackHashManager
{
    private Queue<string> _queue = new(); 
    public async Task CrackHash()
    {
        var job = await storage.TakeJob();
        if (job is null)
        {
            return;
        }

        var answers = new List<string>();

        foreach (var alph in job.FirstAlphabet)
        {
            _queue.Enqueue(alph);
        }

        while (_queue.Count > 0)
        {
            var word = _queue.Dequeue();
            if (IsCrack(word, job.Hash))
            {
                answers.Add(word);
            }
            AddSuccessors(word, job.Alphabet, job.MaxLength);
        }

        await SendMessage(job.JobId, job.PartNumber, answers);
    }

    private bool IsCrack(string word, string hash)
    {
        using SHA256 sha256Hash = SHA256.Create();
        byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(word));
        
        StringBuilder builder = new StringBuilder();
        for (int i = 0; i < bytes.Length; i++)
        {
            builder.Append(bytes[i].ToString("x2")); // "x2" для hex формата
        }
        var stringHash = builder.ToString();
        return stringHash == hash;
    }

    private void AddSuccessors(string word, List<string> alphabet, int maxLength)
    {
        if (word.Length >= maxLength)
        {
            return;
        }
        foreach (var letter in alphabet)
        {
            _queue.Enqueue(word + letter);
        }
    }

    private async Task<bool> SendMessage(string jobId, int part, List<string> answers)
    {
        var schema = new Schema()
        {
            RequestId = jobId,
            PartNumber = part
        };
        foreach (var answer in answers)
        {
            schema.Answers.Add(answer);
        }
        var message = manager.BuildPatchRequest(schema);
        return await client.SendAsync(message);
    }
}