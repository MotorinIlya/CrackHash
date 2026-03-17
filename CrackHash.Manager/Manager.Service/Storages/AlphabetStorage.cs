using Manager.Model.Entities;
using Manager.Model.Interfaces.Storages;

namespace Manager.Service.Storages;

public class AlphabetStorage : IAlphabetStorage
{
    private readonly Dictionary<AlphabetType, string> _alphabets = new()
    {
        { AlphabetType.LatinLowercase, "abcdefghijklmnopqrstuvwxyz" },
        { AlphabetType.LatinLowercaseAndCyphers, "abcdefghijklmnopqrstuvwxyz0123456789" }
    };
    
    public Task<string> GetAlphabetAsync(AlphabetType alphabetType)
    {
        return  Task.FromResult(_alphabets[alphabetType]);
    }
}