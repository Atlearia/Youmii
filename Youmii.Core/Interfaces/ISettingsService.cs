namespace Youmii.Core.Interfaces;



public interface ISettingsService
{

    
    IUserSettings CurrentSettings { get; }

    
    
    Task SaveAsync();

    
    
    Task LoadAsync();

    
    
    void ResetToDefaults();

    
    
    event EventHandler? SettingsChanged;
}



public interface IUserSettings
{
    
    string CharacterName { get; set; }
    int IdleMinIntervalSeconds { get; set; }
    int IdleMaxIntervalSeconds { get; set; }
    bool IdleMessagesEnabled { get; set; }
    int BubbleDisplaySeconds { get; set; }
    bool AlwaysOnTop { get; set; }
    double CharacterOpacity { get; set; }
    bool SoundEffectsEnabled { get; set; }
    bool StartWithWindows { get; set; }
    double CharacterScale { get; set; }

    string PersonalityType { get; set; }
    string SpeechStyle { get; set; }
    int ChattinessLevel { get; set; }

    string AccentColor { get; set; }
    string BubbleStyle { get; set; }
    bool DarkModeEnabled { get; set; }

    bool BounceAnimationEnabled { get; set; }
    bool SparkleEffectsEnabled { get; set; }
    bool TypingAnimationEnabled { get; set; }
    double AnimationSpeed { get; set; }

    string BrainClientType { get; set; }
    string OllamaUrl { get; set; }
    string OllamaModel { get; set; }

    bool CustomScreenBoundsEnabled { get; set; }
    double ScreenBoundsLeft { get; set; }
    double ScreenBoundsTop { get; set; }
    double ScreenBoundsRight { get; set; }
    double ScreenBoundsBottom { get; set; }
}
