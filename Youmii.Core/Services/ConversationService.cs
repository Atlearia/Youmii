using Youmii.Core.Interfaces;
using Youmii.Core.Models;

namespace Youmii.Core.Services;



public sealed class ConversationService : IConversationService
{
    private readonly IMessageRepository _messageRepository;
    private readonly IFactRepository _factRepository;
    private readonly IFactExtractor _factExtractor;
    private readonly int _maxHistoryMessages;

    public ConversationService(
        IMessageRepository messageRepository,
        IFactRepository factRepository,
        IFactExtractor factExtractor,
        int maxHistoryMessages = 20)
    {
        _messageRepository = messageRepository ?? throw new ArgumentNullException(nameof(messageRepository));
        _factRepository = factRepository ?? throw new ArgumentNullException(nameof(factRepository));
        _factExtractor = factExtractor ?? throw new ArgumentNullException(nameof(factExtractor));
        _maxHistoryMessages = maxHistoryMessages;
    }

    public async Task<ConversationPrepareResult> PrepareRequestAsync(string userInput)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userInput);

        var userMessage = ChatMessage.User(userInput);
        var saved = await _messageRepository.AddMessageAsync(userMessage);

        var extractedFacts = _factExtractor.ExtractFacts(userInput);
        // dont really like writing to db in a loop but facts are usually small so fine for now
        foreach (var (key, value) in extractedFacts)
        {
            await _factRepository.UpsertFactAsync(key, value);
        }

        var history = await _messageRepository.GetRecentMessagesAsync(_maxHistoryMessages);

        var allFacts = await _factRepository.GetAllFactsAsync();

        var request = new BrainRequest
        {
            Message = userInput,
            // filtering out the current message here so we dont send it twice, kinda annoying but it works
            History = history
                .Where(m => m.Id != saved.Id)
                .Select(BrainHistoryItem.FromChatMessage)
                .ToList(),
            Facts = allFacts.ToDictionary(f => f.Key, f => f.Value)
        };

        return new ConversationPrepareResult
        {
            SavedMessage = saved,
            Request = request
        };
    }

    public async Task SaveResponseAsync(string reply)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reply);
        var assistantMessage = ChatMessage.Assistant(reply);
        await _messageRepository.AddMessageAsync(assistantMessage);
    }

    public Task<IReadOnlyList<ChatMessage>> GetHistoryAsync(int? limit = null)
    {
        return _messageRepository.GetRecentMessagesAsync(limit ?? _maxHistoryMessages);
    }

    public Task ClearHistoryAsync()
    {
        return _messageRepository.ClearAsync();
    }
}
