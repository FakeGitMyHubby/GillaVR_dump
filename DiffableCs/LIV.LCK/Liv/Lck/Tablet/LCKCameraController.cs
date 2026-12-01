namespace Liv.Lck.Tablet;

public class LCKCameraController : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<QualityOption> <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <InitializeOptions>b__8_0(QualityOption x) { }

	}

	private struct <OnQualityOptionSelected>d__49 : List<MenuItem>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public LCKCameraController <>4__this; //Field offset: 0x28
		public QualityOption qualityOption; //Field offset: 0x30
		private TaskAwaiter<bool> <>u__1; //Field offset: 0x68

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <StopEchoIfActiveAsync>d__76 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		public LCKCameraController <>4__this; //Field offset: 0x20
		private TaskAwaiter<LckResult> <>u__1; //Field offset: 0x28

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public static bool ColliderButtonsInUse; //Field offset: 0x0
	private ILckService _lckService; //Field offset: 0x20
	private bool _modifyRenderLayerAndCullingMasks; //Field offset: 0x28
	private string _tabletRenderingLayer; //Field offset: 0x30
	private List<GameObject> _objectsHiddenFromSelfieCamera; //Field offset: 0x38
	private ScriptableObject _qualityConfig; //Field offset: 0x40
	private Transform _hmdTransform; //Field offset: 0x48
	private float _thirdPersonDistanceMultiplier; //Field offset: 0x50
	private float _thirdPersonHeightAngle; //Field offset: 0x54
	private UpdateTimingMode _cameraPositionUpdateTimingMode; //Field offset: 0x58
	private LCKSettingsButtonsController _settingsButtonsController; //Field offset: 0x60
	private LckTopButtonsController _topButtonsController; //Field offset: 0x68
	private RectTransform _monitorTransform; //Field offset: 0x70
	private LckQualitySelector _qualitySelector; //Field offset: 0x78
	private LckNotificationController _notificationController; //Field offset: 0x80
	private LckDoubleButton _selfieFOVDoubleButton; //Field offset: 0x88
	private LckDoubleButton _selfieSmoothingDoubleButton; //Field offset: 0x90
	private LckDoubleButton _firstPersonFOVDoubleButton; //Field offset: 0x98
	private LckDoubleButton _firstPersonSmoothingDoubleButton; //Field offset: 0xA0
	private LckDoubleButton _thirdPersonFOVDoubleButton; //Field offset: 0xA8
	private LckDoubleButton _thirdPersonSmoothingDoubleButton; //Field offset: 0xB0
	private LckDoubleButton _thirdPersonDistanceDoubleButton; //Field offset: 0xB8
	private LckButton _orientationButton; //Field offset: 0xC0
	private LckCamera _selfieCamera; //Field offset: 0xC8
	private LckStabilizer _selfieStabilizer; //Field offset: 0xD0
	private LckCamera _firstPersonCamera; //Field offset: 0xD8
	private LckStabilizer _firstPersonStabilizer; //Field offset: 0xE0
	private LckCamera _thirdPersonCamera; //Field offset: 0xE8
	private LckStabilizer _thirdPersonStabilizer; //Field offset: 0xF0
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

	private Task<bool> StopEchoIfActiveAsync() { }

	public void ToggleGameAudio() { }

	public void ToggleMicrophoneRecording(bool isMicOn) { }

	public void ToggleOrientation() { }

	public void ToggleRecording() { }

	private void Update() { }

	private void UpdateCameraPosition() { }

}

