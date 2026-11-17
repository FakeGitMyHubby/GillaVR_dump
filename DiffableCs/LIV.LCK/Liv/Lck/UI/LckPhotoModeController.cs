namespace Liv.Lck.UI;

public class LckPhotoModeController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair<string, object>, string> <>9__10_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <ToString>b__10_0(KeyValuePair<string, object> kvp) { }

	}

	[CompilerGenerated]
	private sealed class <CountdownSequence>d__18 : T, IComparer<T>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LckPhotoModeController <>4__this; //Field offset: 0x20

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
		public <CountdownSequence>d__18(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <FadeImageAlpha>d__20 : IComparer<TKey>, T, IComparer<T>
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
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <FadeImageAlpha>d__20(int <>1__state) { }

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

	[InjectLck]
	private ILckService _lckService; //Field offset: 0x20
	[SerializeField]
	[Tooltip("The UI Image component that creates the 'flash' effect when a photo is taken. It should cover the entire screen.")]
	private Image _photoFlash; //Field offset: 0x28
	[SerializeField]
	[Tooltip("The parent GameObject for the countdown UI elements. This will be enabled and disabled by the controller.")]
	private GameObject _countdownBG; //Field offset: 0x30
	[SerializeField]
	[Tooltip("The TextMeshPro text element used to display the '3, 2, 1' countdown.")]
	private TMP_Text _countdownText; //Field offset: 0x38
	[SerializeField]
	[Tooltip("The duration in seconds for the flash effect to fade out.")]
	private float _fadeOutDuration; //Field offset: 0x40
	[SerializeField]
	[Tooltip("A short delay in seconds after the flash appears before it begins to fade out.")]
	private float _delayBeforeFade; //Field offset: 0x44
	[SerializeField]
	[Tooltip("A reference to the controller responsible for playing short, non-diegetic audio clips like beeps and shutter sounds.")]
	private LckDiscreetAudioController _audioController; //Field offset: 0x48
	[SerializeField]
	[Tooltip("A reference to the controller used to show the 'Photo Saved' notification after the sequence is complete.")]
	private LckNotificationController _notificationController; //Field offset: 0x50
	[SerializeField]
	[Tooltip("This event is invoked at the exact moment the photo is captured. Use it to temporarily disable UI buttons or trigger other game-specific logic such as a flash light being enabled.")]
	private UnityEvent _onPhotoCaptured; //Field offset: 0x58
	[Tooltip("The starting alpha (opacity) of the flash effect. A value of 0.9 is recommended over 1.0 to avoid a harsh, fully opaque flash.")]
	private float _flashAlpha; //Field offset: 0x60

	public LckPhotoModeController() { }

	[IteratorStateMachine(typeof(<CountdownSequence>d__18))]
	private IEnumerator CountdownSequence() { }

	[IteratorStateMachine(typeof(<FadeImageAlpha>d__20))]
	private IEnumerator FadeImageAlpha(float startAlpha, float endAlpha, float duration) { }

	[IteratorStateMachine(typeof(<FadeSequence>d__19))]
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

