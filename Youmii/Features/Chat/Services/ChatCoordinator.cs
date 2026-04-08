using Youmii.Core.Interfaces;

namespace Youmii.Features.Chat.Services;



public sealed class ChatCoordinator
{
    private readonly IConversationService _conversationService;
    private readonly IBrainClient _brainClient;

    

    
    public ChatCoordinator(IConversationService conversationService, IBrainClient brainClient)
    {
        _conversationService = conversationService ?? throw new ArgumentNullException(nameof(conversationService));
        _brainClient = brainClient ?? throw new ArgumentNullException(nameof(brainClient));
    }

    
    
    public event EventHandler? MessageSending;

    
    
    public event EventHandler<ChatResponseEventArgs>? MessageReceived;

    
    
    public event EventHandler<ChatErrorEventArgs>? MessageFailed;

    

    public async Task SendMessageAsync(string userMessage)
    {
        if (string.IsNullOrWhiteSpace(userMessage))
            return;

        MessageSending?.Invoke(this, EventArgs.Empty);

        try
        {
            
            var result = await _conversationService.PrepareRequestAsync(userMessage);

            var response = await _brainClient.SendMessageAsync(result.Request);

            await _conversationService.SaveResponseAsync(response.Reply);

            MessageReceived?.Invoke(this, new ChatResponseEventArgs(response.Reply));
        }
        catch (Exception ex)
        {
            MessageFailed?.Invoke(this, new ChatErrorEventArgs(ex.Message));
        }
    }

    
    
    public async Task ClearHistoryAsync()
    {
        await _conversationService.ClearHistoryAsync();
    }
}



public sealed class ChatResponseEventArgs : EventArgs
{
    public ChatResponseEventArgs(string response)
    {
        Response = response;
    }

    
    
    public string Response { get; }
}



public sealed class ChatErrorEventArgs : EventArgs
{
    public ChatErrorEventArgs(string errorMessage)
    {
        ErrorMessage = errorMessage;
    }

    
    
    public string ErrorMessage { get; }
}
