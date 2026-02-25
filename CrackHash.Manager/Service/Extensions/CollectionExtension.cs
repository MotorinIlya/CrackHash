using System.Collections.ObjectModel;

namespace Service.Extensions;

public static class CollectionExtension
{
    public static void AddRange(this Collection<string> collection, Collection<string> newCollection)
    {
        foreach (string item in newCollection)
        {
            collection.Add(item);
        }
    }
}