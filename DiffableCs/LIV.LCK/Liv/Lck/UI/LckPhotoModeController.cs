namespace Liv.Lck.UI;

public class LckPhotoModeController : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair<string, object>, string> <>9__10_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <ToString>b__10_0(KeyValuePair<string, object> kvp) { }

	}

	private sealed class <CountdownSequence>d__18 : List<XmlReflectionMember>, T, List<ZipArchiveEntry>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LckPhotoModeController <>4__this; //Field offset: 0x20

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <CountdownSequence>d__18(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private sealed class <FadeImageAlpha>d__20 : T, List<ZipGenericExtraField>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LckPhotoModeController <>4__this; //Field offset: 0x20
		public float duration; //Field offset: 0x28
		public float startAlpha; //Field offset: 0x2C
		public float endAlpha; //Field offset: 0x30
		private float <elapsedTime>5__2; //Field offset: 0x34
		private Color <currentColor>5__3; //Field offset: 0x38

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <FadeImageAlpha>d__20(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private ILckService _lckService; //Field offset: 0x20
	private Image _photoFlash; //Field offset: 0x28
	private GameObject _countdownBG; //Field offset: 0x30
	private TMP_Text _countdownText; //Field offset: 0x38
	private float _fadeOutDuration; //Field offset: 0x40
	private float _delayBeforeFade; //Field offset: 0x44
	private LckDiscreetAudioController _audioController; //Field offset: 0x48
	private LckNotificationController _notificationController; //Field offset: 0x50
	private UnityEvent _onPhotoCaptured; //Field offset: 0x58
	private float _flashAlpha; //Field offset: 0x60

	public LckPhotoModeController() { }

	private IEnumerator CountdownSequence() { }

	private IEnumerator FadeImageAlpha(float startAlpha, float endAlpha, float duration) { }

	private IEnumerator FadeSequence() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnRecordingStarted(LckResult result) { }

	public void PlayPhotoSequence() { }

	private void ResetCountdownVisuals() { }

	private void ResetFlashVisuals() { }

	private void Start() { }

	public void StopAndResetSequence() { }

}

