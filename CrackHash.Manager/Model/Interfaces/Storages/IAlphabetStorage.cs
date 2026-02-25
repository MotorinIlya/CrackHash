using Model.Entities;

namespace Model.Interfaces.Storages;

public interface IAlphabetStorage
{
    Task<string> GetAlphabetAsync(AlphabetType alphabetType);
}