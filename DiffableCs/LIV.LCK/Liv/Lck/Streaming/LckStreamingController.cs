namespace Liv.Lck.Streaming;

public class LckStreamingController : MonoBehaviour
{
	[CompilerGenerated]
	private struct <CheckConfiguredState>d__1 : IComparable<Substring>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LckStreamingController controller; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private TaskAwaiter<Result<bool>> <>u__1; //Field offset: 0x30
		private TaskAwaiter <>u__2; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	[Tooltip("Enable this to see detailed logs from this controller in the Unity console. Recommended for development.")]
	private bool _showDebugLogs; //Field offset: 0x20
	[InjectLck]
	private ILckService _lckService; //Field offset: 0x28
	[CompilerGenerated]
	private ILckCore <LckCore>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private ILckCosmeticsCoordinator <LckCosmeticsCoordinator>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <IsConfiguredCorrectly>k__BackingField; //Field offset: 0x40
	[SerializeField]
	[Tooltip("A reference to the controller responsible for displaying UI notifications (e.g., 'Enter this code:', 'Please subscribe'). Assign this in the Inspector.")]
	private LckNotificationController _notificationController; //Field offset: 0x48
	[SerializeField]
	[Tooltip("Reference to the Top Buttons Controller which handles switching to Camera or Stream modes on the tablet UI")]
	private LckTopButtonsController _topButtonsController; //Field offset: 0x50
	[SerializeField]
	[Tooltip("This event is invoked when the user presses the stream button but the setup is not yet complete. Use this to trigger visual feedback, like a button shake or an error icon.")]
	private UnityEvent _onStreamButtonError; //Field offset: 0x58
	[SerializeField]
	[Tooltip("This event is invoked when the user presses the stream button and the setup is complete, just before streaming starts. Use this to trigger positive feedback, like a button color change.")]
	private UnityEvent _onStreamButtonPressWithCorrectConfig; //Field offset: 0x60
	[Header("Game Objects disabled when streaming package removed")]
	[SerializeField]
	private GameObject _topButtonsControllerGameObject; //Field offset: 0x68
	[SerializeField]
	private GameObject _livHubButton; //Field offset: 0x70
	[CompilerGenerated]
	private LckStreamingBaseState <CurrentState>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private LckStreamingGetCurrentState <GetCurrentState>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private LckStreamingShowCodeState <ShowCodeState>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private LckStreamingWaitingForConfigureState <WaitingForConfigureState>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private LckStreamingConfiguredCorrectlyState <ConfiguredCorrectlyState>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private LckInternalErrorState <InternalErrorState>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private LckMissingTrackingIdState <MissingTrackingIdState>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private LckInvalidArgumentState <InvalidArgumentState>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private LckRateLimiterBackoffState <RateLimiterBackoffState>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private LckServiceUnavailableState <ServiceUnavailableState>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private CancellationTokenSource <CancellationTokenSource>k__BackingField; //Field offset: 0xC8
	private bool _shouldBePolling; //Field offset: 0xD0

	public CancellationTokenSource CancellationTokenSource
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public LckStreamingConfiguredCorrectlyState ConfiguredCorrectlyState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public LckStreamingBaseState CurrentState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public LckStreamingGetCurrentState GetCurrentState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public LckInternalErrorState InternalErrorState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public LckInvalidArgumentState InvalidArgumentState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool IsConfiguredCorrectly
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[InjectLck]
	public ILckCore LckCore
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[InjectLck]
	public ILckCosmeticsCoordinator LckCosmeticsCoordinator
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public LckMissingTrackingIdState MissingTrackingIdState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public LckRateLimiterBackoffState RateLimiterBackoffState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public LckServiceUnavailableState ServiceUnavailableState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public LckStreamingShowCodeState ShowCodeState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public LckStreamingWaitingForConfigureState WaitingForConfigureState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public LckStreamingController() { }

	private void CancelActivePolling() { }

	public void CheckCurrentState() { }

	[CompilerGenerated]
	public CancellationTokenSource get_CancellationTokenSource() { }

	[CompilerGenerated]
	public LckStreamingConfiguredCorrectlyState get_ConfiguredCorrectlyState() { }

	[CompilerGenerated]
	public LckStreamingBaseState get_CurrentState() { }

	[CompilerGenerated]
	public LckStreamingGetCurrentState get_GetCurrentState() { }

	[CompilerGenerated]
	public LckInternalErrorState get_InternalErrorState() { }

	[CompilerGenerated]
	public LckInvalidArgumentState get_InvalidArgumentState() { }

	[CompilerGenerated]
	public bool get_IsConfiguredCorrectly() { }

	[CompilerGenerated]
	public ILckCore get_LckCore() { }

	[CompilerGenerated]
	public ILckCosmeticsCoordinator get_LckCosmeticsCoordinator() { }

	[CompilerGenerated]
	public LckMissingTrackingIdState get_MissingTrackingIdState() { }

	[CompilerGenerated]
	public LckRateLimiterBackoffState get_RateLimiterBackoffState() { }

	[CompilerGenerated]
	public LckServiceUnavailableState get_ServiceUnavailableState() { }

	[CompilerGenerated]
	public LckStreamingShowCodeState get_ShowCodeState() { }

	[CompilerGenerated]
	public LckStreamingWaitingForConfigureState get_WaitingForConfigureState() { }

	public void GoToErrorState() { }

	public void HideNotifications() { }

	public void Log(string message) { }

	public void LogError(string error) { }

	private void OnApplicationLifecycle(ApplicationLifecycleEventType eventType) { }

	private void OnDestroy() { }

	private void OnHMDActive() { }

	private void OnHMDIdle() { }

	private void OnStreamingStarted(LckResult result) { }

	private void OnSystemPaused() { }

	private void OnSystemResumed() { }

	private void OnValidate() { }

	[CompilerGenerated]
	private void set_CancellationTokenSource(CancellationTokenSource value) { }

	[CompilerGenerated]
	private void set_ConfiguredCorrectlyState(LckStreamingConfiguredCorrectlyState value) { }

	[CompilerGenerated]
	private void set_CurrentState(LckStreamingBaseState value) { }

	[CompilerGenerated]
	private void set_GetCurrentState(LckStreamingGetCurrentState value) { }

	[CompilerGenerated]
	private void set_InternalErrorState(LckInternalErrorState value) { }

	[CompilerGenerated]
	private void set_InvalidArgumentState(LckInvalidArgumentState value) { }

	[CompilerGenerated]
	private void set_IsConfiguredCorrectly(bool value) { }

	[CompilerGenerated]
	private void set_LckCore(ILckCore value) { }

	[CompilerGenerated]
	private void set_LckCosmeticsCoordinator(ILckCosmeticsCoordinator value) { }

	[CompilerGenerated]
	private void set_MissingTrackingIdState(LckMissingTrackingIdState value) { }

	[CompilerGenerated]
	private void set_RateLimiterBackoffState(LckRateLimiterBackoffState value) { }

	[CompilerGenerated]
	private void set_ServiceUnavailableState(LckServiceUnavailableState value) { }

	[CompilerGenerated]
	private void set_ShowCodeState(LckStreamingShowCodeState value) { }

	[CompilerGenerated]
	private void set_WaitingForConfigureState(LckStreamingWaitingForConfigureState value) { }

	public void SetNotificationStreamCode(string code) { }

	public void ShowNotification(NotificationType type) { }

	private void Start() { }

	[AsyncStateMachine(typeof(<StartStreamIfNoLivHubChanges>d__76))]
	private Task StartStreamIfNoLivHubChanges() { }

	public void StartStreaming() { }

	public void StopCheckingStates() { }

	public void StopStreaming() { }

	public void SwitchState(LckStreamingBaseState state) { }

	public void ToggleCameraPage() { }

}

