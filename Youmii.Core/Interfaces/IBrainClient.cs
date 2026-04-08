using Youmii.Core.Models;

namespace Youmii.Core.Interfaces;



public interface IBrainClient
{

    
    string ClientName { get; }

    

    
    Task<BrainResponse> SendMessageAsync(BrainRequest request);
}
