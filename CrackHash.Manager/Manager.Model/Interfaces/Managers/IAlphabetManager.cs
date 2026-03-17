using System.Collections.ObjectModel;
using Manager.Model.Entities;

namespace Manager.Model.Interfaces.Managers;

public interface IAlphabetManager
{
    Task<Collection<string>> GetAlphabetAsync(AlphabetType alphabetType);
}