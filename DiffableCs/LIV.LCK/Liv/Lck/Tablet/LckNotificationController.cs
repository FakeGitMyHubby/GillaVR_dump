namespace Liv.Lck.Tablet;

public class LckNotificationController : MonoBehaviour
{
	[CompilerGenerated]
	private struct <CheckInitializationAfterDelay>d__9 : IConstructor<Version>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public LckNotificationController <>4__this; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ToggleOrientation>d__78 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public LCKCameraController <>4__this; //Field offset: 0x28
		private TaskAwaiter<bool> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[InjectLck]
	private ILckService _lckService; //Field offset: 0x20
	[SerializeField]
	[Tooltip("Configure the list of all possible notifications. Drag your notification prefabs here and assign them a type.")]
	private List<InitializerNotification> _notificationsInitializer; //Field offset: 0x28
	private readonly Dictionary<NotificationType, LckBaseNotification> _notifications; //Field offset: 0x30
	private LckBaseNotification _currentNotification; //Field offset: 0x38
	[SerializeField]
	[Tooltip("The default duration in seconds that a notification will remain on screen before automatically hiding. This can be overridden by the notification itself.")]
	private float _notificationShowDuration; //Field offset: 0x40
	[SerializeField]
	[Tooltip("The parent Transform under which all notification prefabs will be instantiated.")]
	private Transform _notificationsTransform; //Field offset: 0x48
	[SerializeField]
	[Tooltip("A reference to a higher-level UI controller that may need to react when notifications appear or disappear (e.g., to adjust layout).")]
	private LckOnScreenUIController _onScreenUIController; //Field offset: 0x50

	public LckNotificationController() { }

	private void Awake() { }

	[AsyncStateMachine(typeof(<CheckInitializationAfterDelay>d__9))]
	private void CheckInitializationAfterDelay() { }

	[IteratorStateMachine(typeof(<CreateNotification>d__22))]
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

