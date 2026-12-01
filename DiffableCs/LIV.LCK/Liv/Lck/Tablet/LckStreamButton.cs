namespace Liv.Lck.Tablet;

public class LckStreamButton : MonoBehaviour, List<Touch>, T, List<Touch>, T, List<Part>
{
	private struct <ResetAfterError>d__16 : List<ForeignPiece>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LckSaveEchoButton <>4__this; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28
		private TaskAwaiter<LckResult> <>u__2; //Field offset: 0x30

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ResetAfterError>d__17 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LckStreamButton <>4__this; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private sealed class <StoppingAnimationVisual>d__34 : List<ForeignPiece>, T, List<PartyLine>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LckStreamButton <>4__this; //Field offset: 0x20
		private float <startTime>5__2; //Field offset: 0x28
		private float <currentProgress>5__3; //Field offset: 0x2C
		private float <stoppingDuration>5__4; //Field offset: 0x30

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <StoppingAnimationVisual>d__34(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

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

	private ILckService _lckService; //Field offset: 0x20
	private LckStreamingController _streamingController; //Field offset: 0x28
	private LckDiscreetAudioController _audioController; //Field offset: 0x30
	private TMP_Text _streamButtonText; //Field offset: 0x38
	private Renderer _renderer; //Field offset: 0x40
	private RectTransform _visuals; //Field offset: 0x48
	private LckButtonColors _defaultColors; //Field offset: 0x50
	private LckButtonColors _streamingColors; //Field offset: 0x58
	private Vector3 _buttonPressedPosition; //Field offset: 0x60
	private bool _collided; //Field offset: 0x6C
	private GameObject _clickedObject; //Field offset: 0x70
	private State _state; //Field offset: 0x78

	public LckStreamButton() { }

	private bool IsValidTap(Vector3 tapPosition) { }

	private void OnApplicationFocus(bool focus) { }

	private void OnDestroy() { }

	public void OnError() { }

	public void OnPointerDown(PointerEventData eventData) { }

	public void OnPointerEnter(PointerEventData eventData) { }

	public void OnPointerExit(PointerEventData eventData) { }

	public void OnPointerUp(PointerEventData eventData) { }

	private void OnStreamingStarted(LckResult result) { }

	private void OnStreamingStopped(LckResult result) { }

	private void OnTriggerEnter(Collider other) { }

	private void OnTriggerExit(Collider other) { }

	private Task ResetAfterError() { }

	private void SetDefaultColor(Color color) { }

	private void SetStoppingAnimationValue(float value) { }

	private void SetStreamingColor(Color color) { }

	private void Start() { }

	private IEnumerator StoppingAnimationVisual() { }

	private void Update() { }

	private void UpdateStreamDurationText() { }

	private void ValidateMeshColors(bool isPressed = null, bool isHovering = null) { }

	private Task WaitForTriggerExitOrDelay() { }

}

