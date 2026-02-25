using System.Collections.ObjectModel;
using Model.Entities;

namespace Model.Interfaces.Managers;

public interface IAlphabetManager
{
    Task<Collection<string>> GetAlphabetAsync(AlphabetType alphabetType);
}