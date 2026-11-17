namespace Liv.Lck.Tablet;

public class LckTopButtonsController : MonoBehaviour
{
	[CompilerGenerated]
	private struct <WaitForTriggerExitOrDelay>d__20 : IDataReader<float>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LckStreamButton <>4__this; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal enum TopButtonPage : int
	{
		Null = null,
		Camera = null,
		Stream = null,
		Echo = null,
	}

	[InjectLck]
	private ILckService _lckService; //Field offset: 0x20
	[SerializeField]
	private GameObject _streamToggleGameObject; //Field offset: 0x28
	[SerializeField]
	private RectTransform _echoToggleRectTransform; //Field offset: 0x30
	[SerializeField]
	private LckNotificationController _notificationController; //Field offset: 0x38
	[SerializeField]
	private LckPhotoModeController _photoModeController; //Field offset: 0x40
	[SerializeField]
	private List<GameObject> _cameraPageButtons; //Field offset: 0x48
	[SerializeField]
	private List<GameObject> _streamPageButtons; //Field offset: 0x50
	[SerializeField]
	private List<GameObject> _echoPageButtons; //Field offset: 0x58
	[Header("Top Button Events")]
	[SerializeField]
	private UnityEvent _onCameraPageOpened; //Field offset: 0x60
	[SerializeField]
	private UnityEvent _onStreamPageOpened; //Field offset: 0x68
	[SerializeField]
	private UnityEvent _onEchoPageOpened; //Field offset: 0x70
	private ILckTopButtons _topButtonsHelper; //Field offset: 0x78
	private TopButtonPage _currentPage; //Field offset: 0x80
	private bool _buttonsDisabled; //Field offset: 0x84

	internal TopButtonPage CurrentPage
	{
		 get { } //Length: 8
	}

	public LckTopButtonsController() { }

	private void DisableEchoIfActive() { }

	internal TopButtonPage get_CurrentPage() { }

	private void OnApplicationFocus(bool focus) { }

	[IteratorStateMachine(typeof(<ResetAfterApplicationFocus>d__19))]
	private IEnumerator ResetAfterApplicationFocus() { }

	public void SetCameraPageVisualsManually() { }

	public void SetTopButtonsIsDisabledState(bool isDisabled) { }

	private void Start() { }

	public void ToggleCameraPage(bool state) { }

	public void ToggleEchoPage(bool state) { }

	public void ToggleStreamPage(bool state) { }

}

