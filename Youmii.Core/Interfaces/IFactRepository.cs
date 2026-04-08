using Youmii.Core.Models;

namespace Youmii.Core.Interfaces;



public interface IFactRepository
{

    
    Task UpsertFactAsync(string key, string value);

    
    
    Task<Fact?> GetFactAsync(string key);

    
    
    Task<IReadOnlyList<Fact>> GetAllFactsAsync();
}
