using Manager.Model.Entities;

namespace Manager.Model.Interfaces.Storages;

public interface IAlphabetStorage
{
    Task<string> GetAlphabetAsync(AlphabetType alphabetType);
}