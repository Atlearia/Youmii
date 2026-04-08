using Youmii.Core.Models;

namespace Youmii.Core.Interfaces;



public interface IMessageRepository
{

    
    Task<ChatMessage> AddMessageAsync(ChatMessage message);

    
    
    Task<IReadOnlyList<ChatMessage>> GetRecentMessagesAsync(int limit);

    
    
    Task ClearAsync();
}
