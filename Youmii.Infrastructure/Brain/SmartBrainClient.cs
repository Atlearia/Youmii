using Youmii.Core.Interfaces;
using Youmii.Core.Models;

namespace Youmii.Infrastructure.Brain;



public sealed class SmartBrainClient : IBrainClient, IDisposable
{
    private readonly OllamaBrainClient _ollamaClient;
    private readonly StubBrainClient _stubClient;
    private readonly string _ollamaModel;
    private readonly SemaphoreSlim _initGate = new(1, 1);

    private bool _useOllama;
    private bool _initialized;

    public string ClientName => _initialized 
        ? (_useOllama ? $"Ollama ({_ollamaModel})" : "Stub (Offline)") 
        : "Detecting...";

    public SmartBrainClient(string ollamaUrl = "http://localhost:11434", string ollamaModel = "llama3.2")
    {
        _ollamaModel = ollamaModel;
        _ollamaClient = new OllamaBrainClient(ollamaUrl, ollamaModel);
        _stubClient = new StubBrainClient();
    }

    

    public async Task InitializeAsync()
    {
        if (_initialized) return;

        await _initGate.WaitAsync().ConfigureAwait(false);
        try
        {
            if (_initialized) return;

            _useOllama = await _ollamaClient.IsAvailableAsync().ConfigureAwait(false);
            _initialized = true;
        }
        finally
        {
            _initGate.Release();
        }
    }

    
    
    public bool IsUsingOllama => _initialized && _useOllama;

    
    
    public bool IsInitialized => _initialized;

    public async Task<BrainResponse> SendMessageAsync(BrainRequest request)
    {
        
        if (!_initialized)
        {
            await InitializeAsync();
        }

        if (_useOllama)
        {
            var response = await _ollamaClient.SendMessageAsync(request);

            if (response.Reply.Contains("Cannot connect to Ollama") || 
                response.Reply.Contains("Ollama error"))
            {
                
                var stubResponse = await _stubClient.SendMessageAsync(request);
                stubResponse.Reply += " (Ollama unavailable)";
                return stubResponse;
            }
            
            return response;
        }

        return await _stubClient.SendMessageAsync(request);
    }

    
    
    public async Task RefreshAvailabilityAsync()
    {
        await _initGate.WaitAsync().ConfigureAwait(false);
        try
        {
            _useOllama = await _ollamaClient.IsAvailableAsync().ConfigureAwait(false);
            _initialized = true;
        }
        finally
        {
            _initGate.Release();
        }
    }

    public void Dispose()
    {
        _initGate.Dispose();
        _ollamaClient.Dispose();
    }
}
