using UnityEngine;

public static class UniversalConstants
{
    public static class PlayerPrefsKeys
    {
        public const string MusicKey = "Settings_Music";
        public const string SfxKey = "Settings_SFX";
        public const string SensitivityKey = "Sensitivity";
    }
    public static class AnimationHashes
    {
        public static readonly int OpenAnimHash = Animator.StringToHash("Entry");
        public static readonly int CloseAnimHash = Animator.StringToHash("Exit");
    }
}
