using Model.Entities;
using Model.Interfaces.Storages;

namespace Service.Storages;

public class AlphabetStorage : IAlphabetStorage
{
    private readonly Dictionary<AlphabetType, string> _alphabets = new()
    {
        { AlphabetType.LatinLowercase, "abcdefghijklmnopqrstuvwxyz"}
    };
    
    public Task<string> GetAlphabetAsync(AlphabetType alphabetType)
    {
        return  Task.FromResult(_alphabets[alphabetType]);
    }
}