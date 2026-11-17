namespace Liv.Lck;

public class LckDiscreetAudioController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <Start>d__3 : T, IComparable<bool>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <Start>d__3(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private struct AudioClipAndVolume
	{
		public AudioClip clip; //Field offset: 0x0
		public float volume; //Field offset: 0x8

		public AudioClipAndVolume(AudioClip clip, float volume = null) { }

	}

	[InjectLck]
	private ILckService _lckService; //Field offset: 0x20
	private Dictionary<AudioClip, AudioClipAndVolume> _allAudioClips; //Field offset: 0x28
	[Header("Audio Clips")]
	[SerializeField]
	private AudioClip _recordingStart; //Field offset: 0x30
	[SerializeField]
	private AudioClip _recordingSaved; //Field offset: 0x38
	[SerializeField]
	private AudioClip _clickDown; //Field offset: 0x40
	[SerializeField]
	private AudioClip _clickUp; //Field offset: 0x48
	[SerializeField]
	private AudioClip _hoverSound; //Field offset: 0x50
	[SerializeField]
	private AudioClip _cameraShutterSound; //Field offset: 0x58
	[SerializeField]
	private AudioClip _screenshotBeepSound; //Field offset: 0x60
	[SerializeField]
	private AudioClip _streamingStarted; //Field offset: 0x68
	[SerializeField]
	private AudioClip _streamingStopped; //Field offset: 0x70
	[Header("Audio Volumes")]
	[Range(0, 1)]
	[SerializeField]
	private float _recordingStartVolume; //Field offset: 0x78
	[Range(0, 1)]
	[SerializeField]
	private float _recordingSavedVolume; //Field offset: 0x7C
	[Range(0, 1)]
	[SerializeField]
	private float _clickDownVolume; //Field offset: 0x80
	[Range(0, 1)]
	[SerializeField]
	private float _clickUpVolume; //Field offset: 0x84
	[Range(0, 1)]
	[SerializeField]
	private float _hoverSoundVolume; //Field offset: 0x88
	[Range(0, 1)]
	[SerializeField]
	private float _cameraShutterSoundVolume; //Field offset: 0x8C
	[Range(0, 1)]
	[SerializeField]
	private float _screenshotBeepSoundVolume; //Field offset: 0x90
	[Range(0, 1)]
	[SerializeField]
	private float _streamingStartedVolume; //Field offset: 0x94
	[Range(0, 1)]
	[SerializeField]
	private float _streamingStoppedVolume; //Field offset: 0x98

	public LckDiscreetAudioController() { }

	private void Awake() { }

	private void InitializeAudioClipDictionary() { }

	public void PlayDiscreetAudioClip(AudioClip clip) { }

	private void Start() { }

}

