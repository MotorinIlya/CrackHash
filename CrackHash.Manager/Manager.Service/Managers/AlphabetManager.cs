using System.Collections.ObjectModel;
using Microsoft.Extensions.Logging;
using Manager.Model.Entities;
using Manager.Model.Interfaces.Managers;
using Manager.Model.Interfaces.Storages;

namespace Manager.Service.Managers;

public class AlphabetManager(IAlphabetStorage storage, ILogger<AlphabetManager> logger) : IAlphabetManager
{
    public async Task<Collection<string>> GetAlphabetAsync(AlphabetType alphabetType)
    {
        logger.LogDebug("Getting alphabet for type: {AlphabetType}", alphabetType);
        
        var alphabet = await storage.GetAlphabetAsync(alphabetType);
        var collection = new Collection<string>(alphabet.Select(x => x.ToString()).ToList());
        
        logger.LogDebug("Retrieved alphabet with {Count} characters", collection.Count);
        
        return collection;
    }
}
