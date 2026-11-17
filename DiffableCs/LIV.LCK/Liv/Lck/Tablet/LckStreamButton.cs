namespace Liv.Lck.Tablet;

public class LckStreamButton : MonoBehaviour, T, IDictionaryPropertyBag<TDictionary, TKey, TValue>, T, IDictionaryPropertyBag<Dictionary<TKey, TValue>, TKey, TValue>, T
{
	[CompilerGenerated]
	private struct <ResetAfterError>d__16 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LckSaveEchoButton <>4__this; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28
		private TaskAwaiter<LckResult> <>u__2; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ResetAfterError>d__17 : IDataReader<T>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LckStreamButton <>4__this; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <StoppingAnimationVisual>d__34 : T, IDataReader<T>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LckStreamButton <>4__this; //Field offset: 0x20
		private float <startTime>5__2; //Field offset: 0x28
		private float <currentProgress>5__3; //Field offset: 0x2C
		private float <stoppingDuration>5__4; //Field offset: 0x30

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
		public <StoppingAnimationVisual>d__34(int <>1__state) { }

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

	private enum State : int
	{
		Idle = null,
		WaitingForStreamingStart = null,
		Streaming = null,
		DoingStoppingAnimation = null,
		StoppingAnimationCompleted = null,
		WaitUntilTriggerExitOrDelay = null,
		Error = null,
	}

	[InjectLck]
	private ILckService _lckService; //Field offset: 0x20
	[Header("References")]
	[SerializeField]
	private LckStreamingController _streamingController; //Field offset: 0x28
	[SerializeField]
	private LckDiscreetAudioController _audioController; //Field offset: 0x30
	[SerializeField]
	private TMP_Text _streamButtonText; //Field offset: 0x38
	[SerializeField]
	private Renderer _renderer; //Field offset: 0x40
	[SerializeField]
	private RectTransform _visuals; //Field offset: 0x48
	[Header("Settings")]
	[SerializeField]
	private LckButtonColors _defaultColors; //Field offset: 0x50
	[SerializeField]
	private LckButtonColors _streamingColors; //Field offset: 0x58
	[SerializeField]
	private Vector3 _buttonPressedPosition; //Field offset: 0x60
	private bool _collided; //Field offset: 0x6C
	private GameObject _clickedObject; //Field offset: 0x70
	private State _state; //Field offset: 0x78

	public LckStreamButton() { }

	private bool IsValidTap(Vector3 tapPosition) { }

	private void OnApplicationFocus(bool focus) { }

	private void OnDestroy() { }

	[ContextMenu("test error")]
	public void OnError() { }

	public void OnPointerDown(PointerEventData eventData) { }

	public void OnPointerEnter(PointerEventData eventData) { }

	public void OnPointerExit(PointerEventData eventData) { }

	public void OnPointerUp(PointerEventData eventData) { }

	private void OnStreamingStarted(LckResult result) { }

	private void OnStreamingStopped(LckResult result) { }

	private void OnTriggerEnter(Collider other) { }

	private void OnTriggerExit(Collider other) { }

	[AsyncStateMachine(typeof(<ResetAfterError>d__17))]
	private Task ResetAfterError() { }

	private void SetDefaultColor(Color color) { }

	private void SetStoppingAnimationValue(float value) { }

	private void SetStreamingColor(Color color) { }

	private void Start() { }

	[IteratorStateMachine(typeof(<StoppingAnimationVisual>d__34))]
	private IEnumerator StoppingAnimationVisual() { }

	private void Update() { }

	private void UpdateStreamDurationText() { }

	private void ValidateMeshColors(bool isPressed = null, bool isHovering = null) { }

	[AsyncStateMachine(typeof(<WaitForTriggerExitOrDelay>d__20))]
	private Task WaitForTriggerExitOrDelay() { }

}

