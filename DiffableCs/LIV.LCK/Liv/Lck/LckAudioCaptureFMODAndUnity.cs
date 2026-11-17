namespace Liv.Lck;

internal class LckAudioCaptureFMODAndUnity : MonoBehaviour, IComparable<BigInteger>
{
	private GCHandle _mObjHandle; //Field offset: 0x20
	private readonly AudioBuffer _tmpRemixBuffer; //Field offset: 0x28
	private readonly AudioBuffer _tmpAudio; //Field offset: 0x30
	private readonly AudioBuffer _fmodBuffer; //Field offset: 0x38
	private readonly AudioBuffer _unityBuffer; //Field offset: 0x40
	private readonly AudioBuffer _mixBuffer; //Field offset: 0x48
	private int _fmodSampleRate; //Field offset: 0x50
	private int _unitySampleRate; //Field offset: 0x54
	private bool _isCapturing; //Field offset: 0x58
	private readonly object _audioThreadLock; //Field offset: 0x60

	public LckAudioCaptureFMODAndUnity() { }

	private static void AppendToBufferAsStereo(float[] sourceAudioBuffer, int sourceAudioStartIdx, int sourceAudioLength, int sourceChannels, AudioBuffer destBuffer, AudioBuffer remixBuffer) { }

	public void DisableCapture() { }

	public void EnableCapture() { }

	public void GetAudioData(AudioDataCallbackDelegate callback) { }

	public bool IsCapturing() { }

	protected virtual void OnAudioFilterRead(float[] data, int channels) { }

	private void OnDestroy() { }

	private void Start() { }

	private static void TryAppendToBuffer(float[] srcDataBuffer, int srcStartIdx, int srcDataLength, AudioBuffer destBuffer) { }

	private static void TryAppendToBuffer(AudioBuffer srcBuffer, AudioBuffer destBuffer) { }

}

