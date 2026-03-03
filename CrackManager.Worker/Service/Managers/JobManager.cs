using Model.Entities;
using Model.Interfaces.Managers;
using Model.Interfaces.Storages;
using Ru.Nsu.Ccfit.Schema.Crack.Hash.Request;

namespace Service.Managers;

public class JobManager(IJobStorage storage) : IJobManager
{
    public async Task<bool> WriteJob(CrackHashManagerRequest schema)
    {
        var job = new Job(schema.RequestId, 
            schema.PartNumber, 
            schema.Hash, 
            schema.MaxLength, 
            schema.Alphabet.ToList(), 
            GetFirstAlphabet(schema.PartNumber, schema.PartCount, schema.Alphabet.ToList()));
        return await storage.WriteJob(job);
    }

    private List<string> GetFirstAlphabet(int part, int countParts, List<string> alphabet)
    {   
        var result = new List<string>();
        var baseSize = alphabet.Count / countParts;
        var remainder = alphabet.Count % countParts;

        var indexFirstAlphabet = baseSize * part + (part >= remainder ? remainder : part);
        var sizeFirstAlphabet = baseSize + (part >= remainder ? 0 : 1);
        for (var i = indexFirstAlphabet; i < sizeFirstAlphabet; i++)
        {
            result.Add(alphabet[i]);
        }

        return result;
    }
}