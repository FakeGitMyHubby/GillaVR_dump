namespace Liv.Lck.Streaming;

public class LckStreamingController : MonoBehaviour
{
	private struct <CheckConfiguredState>d__1 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LckStreamingController controller; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private TaskAwaiter<Result<bool>> <>u__1; //Field offset: 0x30
		private TaskAwaiter <>u__2; //Field offset: 0x38

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private bool _showDebugLogs; //Field offset: 0x20
	private ILckService _lckService; //Field offset: 0x28
	private ILckCore <LckCore>k__BackingField; //Field offset: 0x30
	private ILckCosmeticsCoordinator <LckCosmeticsCoordinator>k__BackingField; //Field offset: 0x38
	private bool <IsConfiguredCorrectly>k__BackingField; //Field offset: 0x40
	private LckNotificationController _notificationController; //Field offset: 0x48
	private LckTopButtonsController _topButtonsController; //Field offset: 0x50
	private UnityEvent _onStreamButtonError; //Field offset: 0x58
	private UnityEvent _onStreamButtonPressWithCorrectConfig; //Field offset: 0x60
	private GameObject _topButtonsControllerGameObject; //Field offset: 0x68
	private GameObject _livHubButton; //Field offset: 0x70
	private LckStreamingBaseState <CurrentState>k__BackingField; //Field offset: 0x78
	private LckStreamingGetCurrentState <GetCurrentState>k__BackingField; //Field offset: 0x80
	private LckStreamingShowCodeState <ShowCodeState>k__BackingField; //Field offset: 0x88
	private LckStreamingWaitingForConfigureState <WaitingForConfigureState>k__BackingField; //Field offset: 0x90
	private LckStreamingConfiguredCorrectlyState <ConfiguredCorrectlyState>k__BackingField; //Field offset: 0x98
	private LckInternalErrorState <InternalErrorState>k__BackingField; //Field offset: 0xA0
	private LckMissingTrackingIdState <MissingTrackingIdState>k__BackingField; //Field offset: 0xA8
	private LckInvalidArgumentState <InvalidArgumentState>k__BackingField; //Field offset: 0xB0
	private LckRateLimiterBackoffState <RateLimiterBackoffState>k__BackingField; //Field offset: 0xB8
	private LckServiceUnavailableState <ServiceUnavailableState>k__BackingField; //Field offset: 0xC0
	private CancellationTokenSource <CancellationTokenSource>k__BackingField; //Field offset: 0xC8
	private bool _shouldBePolling; //Field offset: 0xD0

	public CancellationTokenSource CancellationTokenSource
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public LckStreamingConfiguredCorrectlyState ConfiguredCorrectlyState
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public LckStreamingBaseState CurrentState
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public LckStreamingGetCurrentState GetCurrentState
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public LckInternalErrorState InternalErrorState
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public LckInvalidArgumentState InvalidArgumentState
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool IsConfiguredCorrectly
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public ILckCore LckCore
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public ILckCosmeticsCoordinator LckCosmeticsCoordinator
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public LckMissingTrackingIdState MissingTrackingIdState
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public LckRateLimiterBackoffState RateLimiterBackoffState
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public LckServiceUnavailableState ServiceUnavailableState
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public LckStreamingShowCodeState ShowCodeState
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public LckStreamingWaitingForConfigureState WaitingForConfigureState
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public LckStreamingController() { }

	private void CancelActivePolling() { }

	public void CheckCurrentState() { }

	public CancellationTokenSource get_CancellationTokenSource() { }

	public LckStreamingConfiguredCorrectlyState get_ConfiguredCorrectlyState() { }

	public LckStreamingBaseState get_CurrentState() { }

	public LckStreamingGetCurrentState get_GetCurrentState() { }

	public LckInternalErrorState get_InternalErrorState() { }

	public LckInvalidArgumentState get_InvalidArgumentState() { }

	public bool get_IsConfiguredCorrectly() { }

	public ILckCore get_LckCore() { }

	public ILckCosmeticsCoordinator get_LckCosmeticsCoordinator() { }

	public LckMissingTrackingIdState get_MissingTrackingIdState() { }

	public LckRateLimiterBackoffState get_RateLimiterBackoffState() { }

	public LckServiceUnavailableState get_ServiceUnavailableState() { }

	public LckStreamingShowCodeState get_ShowCodeState() { }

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

	private void set_CancellationTokenSource(CancellationTokenSource value) { }

	private void set_ConfiguredCorrectlyState(LckStreamingConfiguredCorrectlyState value) { }

	private void set_CurrentState(LckStreamingBaseState value) { }

	private void set_GetCurrentState(LckStreamingGetCurrentState value) { }

	private void set_InternalErrorState(LckInternalErrorState value) { }

	private void set_InvalidArgumentState(LckInvalidArgumentState value) { }

	private void set_IsConfiguredCorrectly(bool value) { }

	private void set_LckCore(ILckCore value) { }

	private void set_LckCosmeticsCoordinator(ILckCosmeticsCoordinator value) { }

	private void set_MissingTrackingIdState(LckMissingTrackingIdState value) { }

	private void set_RateLimiterBackoffState(LckRateLimiterBackoffState value) { }

	private void set_ServiceUnavailableState(LckServiceUnavailableState value) { }

	private void set_ShowCodeState(LckStreamingShowCodeState value) { }

	private void set_WaitingForConfigureState(LckStreamingWaitingForConfigureState value) { }

	public void SetNotificationStreamCode(string code) { }

	public void ShowNotification(NotificationType type) { }

	private void Start() { }

	private Task StartStreamIfNoLivHubChanges() { }

	public void StartStreaming() { }

	public void StopCheckingStates() { }

	public void StopStreaming() { }

	public void SwitchState(LckStreamingBaseState state) { }

	public void ToggleCameraPage() { }

}

