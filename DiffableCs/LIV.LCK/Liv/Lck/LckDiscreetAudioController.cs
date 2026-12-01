namespace Liv.Lck;

public class LckDiscreetAudioController : MonoBehaviour
{
	private sealed class <Start>d__3 : List<TMP_FontAsset>, T, List<TMP_Glyph>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <Start>d__3(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private struct AudioClipAndVolume
	{
		public AudioClip clip; //Field offset: 0x0
		public float volume; //Field offset: 0x8

		public AudioClipAndVolume(AudioClip clip, float volume = null) { }

	}

	private ILckService _lckService; //Field offset: 0x20
	private Dictionary<AudioClip, AudioClipAndVolume> _allAudioClips; //Field offset: 0x28
	private AudioClip _recordingStart; //Field offset: 0x30
	private AudioClip _recordingSaved; //Field offset: 0x38
	private AudioClip _clickDown; //Field offset: 0x40
	private AudioClip _clickUp; //Field offset: 0x48
	private AudioClip _hoverSound; //Field offset: 0x50
	private AudioClip _cameraShutterSound; //Field offset: 0x58
	private AudioClip _screenshotBeepSound; //Field offset: 0x60
	private AudioClip _streamingStarted; //Field offset: 0x68
	private AudioClip _streamingStopped; //Field offset: 0x70
	private float _recordingStartVolume; //Field offset: 0x78
	private float _recordingSavedVolume; //Field offset: 0x7C
	private float _clickDownVolume; //Field offset: 0x80
	private float _clickUpVolume; //Field offset: 0x84
	private float _hoverSoundVolume; //Field offset: 0x88
	private float _cameraShutterSoundVolume; //Field offset: 0x8C
	private float _screenshotBeepSoundVolume; //Field offset: 0x90
	private float _streamingStartedVolume; //Field offset: 0x94
	private float _streamingStoppedVolume; //Field offset: 0x98

	public LckDiscreetAudioController() { }

	private void Awake() { }

	private void InitializeAudioClipDictionary() { }

	public void PlayDiscreetAudioClip(AudioClip clip) { }

	private void Start() { }

}

