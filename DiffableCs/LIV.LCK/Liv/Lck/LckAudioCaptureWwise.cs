namespace Liv.Lck;

internal class LckAudioCaptureWwise : MonoBehaviour, IComparable<byte>
{
	public delegate AudioDataCallbackDelegate
	{

		public AudioDataCallbackDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(AudioBuffer audioBuffer, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(AudioBuffer audioBuffer) { }

	}

	private bool _captureAudio; //Field offset: 0x20
	private AudioBuffer _audioBuffer; //Field offset: 0x28

	public LckAudioCaptureWwise() { }

	public virtual void DisableCapture() { }

	public virtual void EnableCapture() { }

	public void GetAudioData(AudioDataCallbackDelegate callback) { }

	public bool IsCapturing() { }

	private void OnDestroy() { }

	[IteratorStateMachine(typeof(<Start>d__3))]
	private IEnumerator Start() { }

}

