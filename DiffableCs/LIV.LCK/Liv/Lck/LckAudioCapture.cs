namespace Liv.Lck;

internal class LckAudioCapture : MonoBehaviour, T
{
	private bool _captureAudio; //Field offset: 0x20
	private AudioBuffer _audioBuffer; //Field offset: 0x28
	private readonly object _audioThreadLock; //Field offset: 0x30

	public LckAudioCapture() { }

	public void DisableCapture() { }

	public void EnableCapture() { }

	public void GetAudioData(AudioDataCallbackDelegate callback) { }

	public bool IsCapturing() { }

	protected virtual void OnAudioFilterRead(float[] data, int channels) { }

}

