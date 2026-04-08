using Youmii.Core.Interfaces;

namespace Youmii.Core.Models;



public sealed class UserSettings : IUserSettings
{
    
    public string CharacterName { get; set; } = "Youmii";

    public int IdleMinIntervalSeconds { get; set; } = 30;

    public int IdleMaxIntervalSeconds { get; set; } = 60;

    public bool IdleMessagesEnabled { get; set; } = true;

    public int BubbleDisplaySeconds { get; set; } = 8;

    public bool AlwaysOnTop { get; set; } = true;

    public double CharacterOpacity { get; set; } = 1.0;

    public bool SoundEffectsEnabled { get; set; } = true;

    public bool StartWithWindows { get; set; } = false;

    public double CharacterScale { get; set; } = 1.0;


    
    public string PersonalityType { get; set; } = "cheerful";

    public string SpeechStyle { get; set; } = "cute";

    public int ChattinessLevel { get; set; } = 50;


    
    public string AccentColor { get; set; } = "#FFE91E63";

    public string BubbleStyle { get; set; } = "round";

    public bool DarkModeEnabled { get; set; } = false;


    
    public bool BounceAnimationEnabled { get; set; } = true;

    public bool SparkleEffectsEnabled { get; set; } = true;

    public bool TypingAnimationEnabled { get; set; } = true;

    public double AnimationSpeed { get; set; } = 1.0;


    
    public string BrainClientType { get; set; } = "Auto";

    public string OllamaUrl { get; set; } = "http://localhost:11434";

    public string OllamaModel { get; set; } = "llama3.2";


    
    public bool CustomScreenBoundsEnabled { get; set; } = false;

    public double ScreenBoundsLeft { get; set; } = 0;

    public double ScreenBoundsTop { get; set; } = 0;

    public double ScreenBoundsRight { get; set; } = 1920;

    public double ScreenBoundsBottom { get; set; } = 1080;

    
    
    public UserSettings Clone()
    {
        return new UserSettings
        {
            CharacterName = CharacterName,
            IdleMinIntervalSeconds = IdleMinIntervalSeconds,
            IdleMaxIntervalSeconds = IdleMaxIntervalSeconds,
            IdleMessagesEnabled = IdleMessagesEnabled,
            BubbleDisplaySeconds = BubbleDisplaySeconds,
            AlwaysOnTop = AlwaysOnTop,
            CharacterOpacity = CharacterOpacity,
            SoundEffectsEnabled = SoundEffectsEnabled,
            StartWithWindows = StartWithWindows,
            CharacterScale = CharacterScale,
            
            PersonalityType = PersonalityType,
            SpeechStyle = SpeechStyle,
            ChattinessLevel = ChattinessLevel,
            AccentColor = AccentColor,
            BubbleStyle = BubbleStyle,
            DarkModeEnabled = DarkModeEnabled,
            BounceAnimationEnabled = BounceAnimationEnabled,
            SparkleEffectsEnabled = SparkleEffectsEnabled,
            TypingAnimationEnabled = TypingAnimationEnabled,
            AnimationSpeed = AnimationSpeed,
            
            BrainClientType = BrainClientType,
            OllamaUrl = OllamaUrl,
            OllamaModel = OllamaModel,
            
            CustomScreenBoundsEnabled = CustomScreenBoundsEnabled,
            ScreenBoundsLeft = ScreenBoundsLeft,
            ScreenBoundsTop = ScreenBoundsTop,
            ScreenBoundsRight = ScreenBoundsRight,
            ScreenBoundsBottom = ScreenBoundsBottom
        };
    }

    
    
    public void CopyFrom(IUserSettings other)
    {
        CharacterName = other.CharacterName;
        IdleMinIntervalSeconds = other.IdleMinIntervalSeconds;
        IdleMaxIntervalSeconds = other.IdleMaxIntervalSeconds;
        IdleMessagesEnabled = other.IdleMessagesEnabled;
        BubbleDisplaySeconds = other.BubbleDisplaySeconds;
        AlwaysOnTop = other.AlwaysOnTop;
        CharacterOpacity = other.CharacterOpacity;
        SoundEffectsEnabled = other.SoundEffectsEnabled;
        StartWithWindows = other.StartWithWindows;
        CharacterScale = other.CharacterScale;
        
        PersonalityType = other.PersonalityType;
        SpeechStyle = other.SpeechStyle;
        ChattinessLevel = other.ChattinessLevel;
        AccentColor = other.AccentColor;
        BubbleStyle = other.BubbleStyle;
        DarkModeEnabled = other.DarkModeEnabled;
        BounceAnimationEnabled = other.BounceAnimationEnabled;
        SparkleEffectsEnabled = other.SparkleEffectsEnabled;
        TypingAnimationEnabled = other.TypingAnimationEnabled;
        AnimationSpeed = other.AnimationSpeed;
        
        BrainClientType = other.BrainClientType;
        OllamaUrl = other.OllamaUrl;
        OllamaModel = other.OllamaModel;
        
        CustomScreenBoundsEnabled = other.CustomScreenBoundsEnabled;
        ScreenBoundsLeft = other.ScreenBoundsLeft;
        ScreenBoundsTop = other.ScreenBoundsTop;
        ScreenBoundsRight = other.ScreenBoundsRight;
        ScreenBoundsBottom = other.ScreenBoundsBottom;
    }

    
    
    public void ResetToDefaults()
    {
        CharacterName = "Youmii";
        IdleMinIntervalSeconds = 30;
        IdleMaxIntervalSeconds = 60;
        IdleMessagesEnabled = true;
        BubbleDisplaySeconds = 8;
        AlwaysOnTop = true;
        CharacterOpacity = 1.0;
        SoundEffectsEnabled = true;
        StartWithWindows = false;
        CharacterScale = 1.0;
        
        PersonalityType = "cheerful";
        SpeechStyle = "cute";
        ChattinessLevel = 50;
        AccentColor = "#FFE91E63";
        BubbleStyle = "round";
        DarkModeEnabled = false;
        BounceAnimationEnabled = true;
        SparkleEffectsEnabled = true;
        TypingAnimationEnabled = true;
        AnimationSpeed = 1.0;
        
        BrainClientType = "Auto";
        OllamaUrl = "http://localhost:11434";
        OllamaModel = "llama3.2";
        
    }
}
