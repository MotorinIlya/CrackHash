using System.Collections.ObjectModel;
using Model.Entities;
using Model.Interfaces.Managers;
using Model.Interfaces.Storages;

namespace Service.Managers;

public class AlphabetManager(IAlphabetStorage storage) : IAlphabetManager
{
    public async Task<Collection<string>> GetAlphabetAsync(AlphabetType alphabetType)
    {
        var collection = new Collection<string>(
            (await storage.GetAlphabetAsync(alphabetType)).Select(x => x.ToString()).ToList());
        return await Task.FromResult(collection);
    }
}