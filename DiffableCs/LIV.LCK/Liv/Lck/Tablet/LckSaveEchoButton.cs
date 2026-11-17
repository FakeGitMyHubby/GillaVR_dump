namespace Liv.Lck.Tablet;

public class LckSaveEchoButton : MonoBehaviour
{
	[CompilerGenerated]
	private struct <ResetAfterError>d__12 : IDataReader<T>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LckRecordButton <>4__this; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private enum State : int
	{
		EchoStarting = null,
		Ready = null,
		LowStorage = null,
		Error = null,
	}

	private const string _echoStartingString = null; //Field offset: 0x0
	private const string _lowStorageString = null; //Field offset: 0x0
	private const string _errorString = null; //Field offset: 0x0
	private const int EchoStartingPeriodSeconds = null; //Field offset: 0x0
	[InjectLck]
	private ILckService _lckService; //Field offset: 0x20
	[SerializeField]
	private LckButton _button; //Field offset: 0x28
	[SerializeField]
	private LckDiscreetAudioController _audioController; //Field offset: 0x30
	private int _lastDisplayedSeconds; //Field offset: 0x38
	private int _maxBufferSeconds; //Field offset: 0x3C
	private bool _shouldPollEchoDuration; //Field offset: 0x40
	private State _state; //Field offset: 0x44

	public LckSaveEchoButton() { }

	private void EnsureLckService() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEchoDisabled(LckResult result, EchoDisableReason reason) { }

	private void OnEchoEnabled(LckResult result) { }

	private void OnEchoSaved(LckResult<RecordingData> result) { }

	private void OnEnable() { }

	private void OnError() { }

	[AsyncStateMachine(typeof(<ResetAfterError>d__16))]
	private Task ResetAfterError() { }

	private void Start() { }

	private void StartEchoPolling() { }

	private void Update() { }

	private void UpdateBufferDurationText() { }

	private void UpdateVisualState() { }

}

