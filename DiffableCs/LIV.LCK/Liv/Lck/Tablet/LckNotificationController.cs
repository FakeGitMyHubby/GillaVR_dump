namespace Liv.Lck.Tablet;

public class LckNotificationController : MonoBehaviour
{
	private struct <CheckInitializationAfterDelay>d__9 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public LckNotificationController <>4__this; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ToggleOrientation>d__78 : List<GeometrySlot>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public LCKCameraController <>4__this; //Field offset: 0x28
		private TaskAwaiter<bool> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private ILckService _lckService; //Field offset: 0x20
	private List<InitializerNotification> _notificationsInitializer; //Field offset: 0x28
	private readonly Dictionary<NotificationType, LckBaseNotification> _notifications; //Field offset: 0x30
	private LckBaseNotification _currentNotification; //Field offset: 0x38
	private float _notificationShowDuration; //Field offset: 0x40
	private Transform _notificationsTransform; //Field offset: 0x48
	private LckOnScreenUIController _onScreenUIController; //Field offset: 0x50

	public LckNotificationController() { }

	private void Awake() { }

	private void CheckInitializationAfterDelay() { }

	private IEnumerator CreateNotification(NotificationType type) { }

	public void DestroyNotifications() { }

	public void HideNotifications() { }

	public void InitializeNotifications() { }

	private void OnCaptureStarted(LckResult result) { }

	private void OnDisable() { }

	private void OnEchoDisabled(LckResult result, EchoDisableReason reason) { }

	private void OnEchoSaved(LckResult<RecordingData> result) { }

	private void OnEnable() { }

	private void OnRecordingSaved(LckResult<RecordingData> result) { }

	private void OnValidate() { }

	public void SetNotificationStreamCode(string code) { }

	public void ShowNotification(NotificationType type) { }

	private void Start() { }

}

