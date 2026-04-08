using Youmii.Core.Models;

namespace Youmii.Core.Interfaces;



public interface IFactExtractor
{

    

    IReadOnlyDictionary<string, string> ExtractFacts(string userMessage);
}
