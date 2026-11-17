namespace Liv.Lck;

internal interface ILckAudioMixer : IComparable<ValueTuple<T1, T2, T3>>
{

	public float GetGameOutputLevel() { }

	public LckResult<bool> GetMicrophoneCaptureActive() { }

	public float GetMicrophoneOutputLevel() { }

	public AudioBuffer GetMixedAudio(float recordingTime) { }

	public LckResult<bool> IsGameAudioMute() { }

	public void ReadAvailableAudioData() { }

	public void SetGameAudioGain(float gain) { }

	public LckResult SetGameAudioMute(bool isMute) { }

	public LckResult SetMicrophoneCaptureActive(bool isOpen) { }

	public void SetMicrophoneGain(float gain) { }

}

