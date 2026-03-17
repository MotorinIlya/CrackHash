using Microsoft.Extensions.Logging;
using Worker.Model.Entities;
using Worker.Model.Interfaces.Managers;
using Worker.Model.Interfaces.Storages;
using Ru.Nsu.Ccfit.Schema.Crack.Hash.Request;

namespace Worker.Service.Managers;

public class JobManager(IJobStorage storage, ILogger<JobManager> logger) : IJobManager
{
    public async Task<bool> WriteJob(CrackHashManagerRequest schema)
    {
        logger.LogDebug("Creating job from request: JobId={JobId}, Part={Part}/{TotalParts}, AlphabetSize={AlphabetSize}",
            schema.RequestId, schema.PartNumber + 1, schema.PartCount, schema.Alphabet.Count);
        
        var firstAlphabet = GetFirstAlphabet(schema.PartNumber, schema.PartCount, schema.Alphabet.ToList());
        logger.LogDebug("Job {JobId}, first alphabet size: {Size}", schema.RequestId, firstAlphabet.Count);
        
        var job = new Job(schema.RequestId, 
            schema.PartNumber, 
            schema.Hash, 
            schema.MaxLength, 
            schema.Alphabet.ToList(), 
            firstAlphabet);
        
        var result = await storage.WriteJob(job);
        
        logger.LogDebug("Job {JobId} write result: {Result}", schema.RequestId, result);
        
        return result;
    }

    private List<string> GetFirstAlphabet(int part, int countParts, List<string> alphabet)
    {   
        var result = new List<string>();
        var baseSize = alphabet.Count / countParts;
        var remainder = alphabet.Count % countParts;

        var indexFirstAlphabet = baseSize * part + (part >= remainder ? remainder : part);
        var sizeFirstAlphabet = baseSize + (part >= remainder ? 0 : 1);
        
        logger.LogDebug("GetFirstAlphabet: part={Part}, countParts={CountParts}, baseSize={BaseSize}, remainder={Remainder}, index={Index}, size={Size}",
            part, countParts, baseSize, remainder, indexFirstAlphabet, sizeFirstAlphabet);
        
        for (var i = indexFirstAlphabet; i < sizeFirstAlphabet; i++)
        {
            result.Add(alphabet[i]);
        }

        return result;
    }
}
