namespace Liv.Lck;

internal class LckAudioCaptureFMOD : MonoBehaviour, List<TMP_Asset>
{
	private const int channels = null; //Field offset: 0x0
	private GCHandle mObjHandle; //Field offset: 0x20
	private AudioBuffer _tmpDownmixBuffer; //Field offset: 0x28
	private AudioBuffer _tmpAudio; //Field offset: 0x30
	private AudioBuffer _audioBuffer; //Field offset: 0x38
	private bool _isCapturing; //Field offset: 0x40
	private readonly object _audioThreadLock; //Field offset: 0x48

	public LckAudioCaptureFMOD() { }

	public void DisableCapture() { }

	public void EnableCapture() { }

	public void GetAudioData(AudioDataCallbackDelegate callback) { }

	public bool IsCapturing() { }

	private void OnDestroy() { }

	private void Start() { }

}

