namespace Domains{
    /// <summary>
    /// 現在の声の大きさを保持するモデル
    /// </summary>
    public class Voice
    {
        public VoiceVolume Value { get; set; }

        public Voice()
        {
            Value = new VoiceVolume(0f);
        }
    }
}