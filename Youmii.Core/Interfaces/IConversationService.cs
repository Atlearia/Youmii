namespace Youmii.Core.Interfaces;



public interface IConversationService
{

    
    Task<ConversationPrepareResult> PrepareRequestAsync(string userInput);

    
    
    Task SaveResponseAsync(string reply);

    
    
    Task<IReadOnlyList<Models.ChatMessage>> GetHistoryAsync(int? limit = null);

    
    
    Task ClearHistoryAsync();
}



public sealed class ConversationPrepareResult
{
    public required Models.ChatMessage SavedMessage { get; init; }
    public required Models.BrainRequest Request { get; init; }
}
