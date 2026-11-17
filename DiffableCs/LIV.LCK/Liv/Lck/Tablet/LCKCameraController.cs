namespace Liv.Lck.Tablet;

[DefaultExecutionOrder(-890)]
public class LCKCameraController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<QualityOption> <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <InitializeOptions>b__8_0(QualityOption x) { }

	}

	[CompilerGenerated]
	private struct <OnQualityOptionSelected>d__49 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public LCKCameraController <>4__this; //Field offset: 0x28
		public QualityOption qualityOption; //Field offset: 0x30
		private TaskAwaiter<bool> <>u__1; //Field offset: 0x68

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StopEchoIfActiveAsync>d__76 : IComparer<T>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		public LCKCameraController <>4__this; //Field offset: 0x20
		private TaskAwaiter<LckResult> <>u__1; //Field offset: 0x28

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public static bool ColliderButtonsInUse; //Field offset: 0x0
	[InjectLck]
	private ILckService _lckService; //Field offset: 0x20
	[Header("Options")]
	[SerializeField]
	[Tooltip("If true, the script will automatically manage layers and culling masks. It will move objects in the 'ObjectsHiddenFromSelfieCamera' list to the 'Tablet Rendering Layer' and adjust camera culling masks to hide this layer in Selfie mode and show it in other modes.")]
	private bool _modifyRenderLayerAndCullingMasks; //Field offset: 0x28
	[SerializeField]
	[Tooltip("The name of the Unity layer used to tag objects that should be hidden from the selfie camera. This layer must exist in the project's Tag and Layer Manager.")]
	private string _tabletRenderingLayer; //Field offset: 0x30
	[FormerlySerializedAs("_objectsOnTabletRenderingLayer")]
	[SerializeField]
	[Tooltip("A list of all GameObjects (e.g., the tablet model itself) that should be made invisible to the selfie camera.")]
	private List<GameObject> _objectsHiddenFromSelfieCamera; //Field offset: 0x38
	[SerializeReference]
	[Tooltip("A ScriptableObject that implements the ILckQualityConfig interface. This object defines the available quality levels (resolution, bitrate, etc.) for recording and streaming.")]
	private ScriptableObject _qualityConfig; //Field offset: 0x40
	[SerializeField]
	[Tooltip("The transform representing the user's head or HMD. This is the primary anchor for first-person and third-person camera positioning. If null, it will default to the main camera's transform.")]
	private Transform _hmdTransform; //Field offset: 0x48
	[SerializeField]
	[Tooltip("A multiplier applied to the value from the third-person distance UI button to determine the actual camera distance.")]
	private float _thirdPersonDistanceMultiplier; //Field offset: 0x50
	[SerializeField]
	[Tooltip("The default angle (in degrees) of the third-person camera, looking down at the player.")]
	private float _thirdPersonHeightAngle; //Field offset: 0x54
	[SerializeField]
	[Tooltip("Mode that is used to determine when the active camera's position is updated. Depending on update order / movement setup, changing this can fix tablet jitter in captures.")]
	private UpdateTimingMode _cameraPositionUpdateTimingMode; //Field offset: 0x58
	[Header("Main References")]
	[SerializeField]
	private LCKSettingsButtonsController _settingsButtonsController; //Field offset: 0x60
	[SerializeField]
	private LckTopButtonsController _topButtonsController; //Field offset: 0x68
	[SerializeField]
	private RectTransform _monitorTransform; //Field offset: 0x70
	[SerializeField]
	private LckQualitySelector _qualitySelector; //Field offset: 0x78
	[SerializeField]
	private LckNotificationController _notificationController; //Field offset: 0x80
	[Header("Button References")]
	[Header("Selfie")]
	[SerializeField]
	private LckDoubleButton _selfieFOVDoubleButton; //Field offset: 0x88
	[SerializeField]
	private LckDoubleButton _selfieSmoothingDoubleButton; //Field offset: 0x90
	[Header("First Person")]
	[SerializeField]
	private LckDoubleButton _firstPersonFOVDoubleButton; //Field offset: 0x98
	[SerializeField]
	private LckDoubleButton _firstPersonSmoothingDoubleButton; //Field offset: 0xA0
	[Header("Third Person")]
	[SerializeField]
	private LckDoubleButton _thirdPersonFOVDoubleButton; //Field offset: 0xA8
	[SerializeField]
	private LckDoubleButton _thirdPersonSmoothingDoubleButton; //Field offset: 0xB0
	[SerializeField]
	private LckDoubleButton _thirdPersonDistanceDoubleButton; //Field offset: 0xB8
	[Header("Portrait Landscape Toggle")]
	[SerializeField]
	private LckButton _orientationButton; //Field offset: 0xC0
	[Header("Camera Modes")]
	[Header("Selfie")]
	[SerializeField]
	private LckCamera _selfieCamera; //Field offset: 0xC8
	[SerializeField]
	private LckStabilizer _selfieStabilizer; //Field offset: 0xD0
	[Header("First Person")]
	[SerializeField]
	private LckCamera _firstPersonCamera; //Field offset: 0xD8
	[SerializeField]
	private LckStabilizer _firstPersonStabilizer; //Field offset: 0xE0
	[Header("Third Person")]
	[SerializeField]
	private LckCamera _thirdPersonCamera; //Field offset: 0xE8
	[SerializeField]
	private LckStabilizer _thirdPersonStabilizer; //Field offset: 0xF0
	[Header("Headset")]
	[SerializeField]
	private LckHeadsetCamera _headsetCamera; //Field offset: 0xF8
	private float _thirdPersonDistance; //Field offset: 0x100
	private bool _isThirdPersonFront; //Field offset: 0x104
	private bool _isSelfieFront; //Field offset: 0x105
	private LckCameraOrientation _currentCameraOrientation; //Field offset: 0x108
	private bool _justTransitioned; //Field offset: 0x10C
	private bool _gameAudioRecordingEnabled; //Field offset: 0x10D
	private CameraMode _currentCameraMode; //Field offset: 0x110
	public Action<CameraMode> OnCameraModeChanged; //Field offset: 0x118

	public UpdateTimingMode CameraPositionUpdateTimingMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Transform HmdTransform
	{
		 get { } //Length: 148
		 set { } //Length: 8
	}

	public LCKCameraController() { }

	private void Awake() { }

	private float CalculateCorrectFOV(float incomingVerticalFOV) { }

	private void CameraModeChanged(CameraMode mode) { }

	private void FixedUpdate() { }

	public UpdateTimingMode get_CameraPositionUpdateTimingMode() { }

	public Transform get_HmdTransform() { }

	private Camera GetCurrentModeCamera() { }

	private float GetCurrentModeFOV() { }

	private CameraTrackDescriptor GetDescriptorForCurrentOrientation(CameraTrackDescriptor descriptor) { }

	private void LateUpdate() { }

	private void OnApplicationFocus(bool focus) { }

	public void OnCaptureStart(LckResult result) { }

	public void OnCaptureStopped(LckResult result) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[AsyncStateMachine(typeof(<OnQualityOptionSelected>d__49))]
	private void OnQualityOptionSelected(QualityOption qualityOption) { }

	private void OnValidate() { }

	private void ProcessFirstCameraPosition() { }

	private void ProcessFirstPersonFov(float value) { }

	private void ProcessFirstPersonSmoothness(float value) { }

	public void ProcessSelfieFlip() { }

	private void ProcessSelfieFov(float value) { }

	private void ProcessSelfieSmoothness(float value) { }

	private void ProcessThirdCameraPosition() { }

	private void ProcessThirdPersonDistance(float value) { }

	private void ProcessThirdPersonFov(float value) { }

	public void ProcessThirdPersonPosition() { }

	private void ProcessThirdPersonSmoothness(float value) { }

	private void RestartEcho() { }

	public void SaveEcho() { }

	public void set_CameraPositionUpdateTimingMode(UpdateTimingMode value) { }

	public void set_HmdTransform(Transform value) { }

	private void SetActiveLckCamera(string cameraId) { }

	private void SetFOV(CameraMode mode, float fov) { }

	private void SetMonitorScale(CameraMode mode) { }

	public void SetOrientationQualityAndTopButtonsIsDisabledState(bool state) { }

	private void SetSelfieCameraOrientation(Vector3 position, Vector3 rotation) { }

	private void SetTabletLayer() { }

	private void Start() { }

	[AsyncStateMachine(typeof(<StopEchoIfActiveAsync>d__76))]
	private Task<bool> StopEchoIfActiveAsync() { }

	public void ToggleGameAudio() { }

	public void ToggleMicrophoneRecording(bool isMicOn) { }

	[AsyncStateMachine(typeof(<ToggleOrientation>d__78))]
	public void ToggleOrientation() { }

	public void ToggleRecording() { }

	private void Update() { }

	private void UpdateCameraPosition() { }

}

