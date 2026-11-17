namespace UnityEngine.InputSystem.XR;

[AddComponentMenu("XR/Tracked Pose Driver (Input System)")]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.inputsystem@1.19/manual/TrackedInputDevices.html#tracked-pose-driver")]
public class TrackedPoseDriver : MonoBehaviour, T
{
	public class PlayerLeftEvent
	{

		public PlayerLeftEvent() { }

	}

	[Flags]
	private enum TrackingStates : int
	{
		None = null,
		Position = null,
		Rotation = null,
	}

	public enum TrackingType : int
	{
		RotationAndPosition = null,
		RotationOnly = null,
		PositionOnly = null,
	}

	[SerializeField]
	[Tooltip("Which Transform properties to update.")]
	private TrackingType m_TrackingType; //Field offset: 0x20
	[SerializeField]
	[Tooltip("Updates the Transform properties after these phases of Input System event processing.")]
	private UpdateType m_UpdateType; //Field offset: 0x24
	[SerializeField]
	[Tooltip("Ignore Tracking State and always treat the input pose as valid.")]
	private bool m_IgnoreTrackingState; //Field offset: 0x28
	[SerializeField]
	[Tooltip("The input action to read the position value of a tracked device. Must be a Vector 3 control type.")]
	private InputActionProperty m_PositionInput; //Field offset: 0x30
	[SerializeField]
	[Tooltip("The input action to read the rotation value of a tracked device. Must be a Quaternion control type.")]
	private InputActionProperty m_RotationInput; //Field offset: 0x48
	[SerializeField]
	[Tooltip("The input action to read the tracking state value of a tracked device. Identifies if position and rotation have valid data. Must be an Integer control type.")]
	private InputActionProperty m_TrackingStateInput; //Field offset: 0x60
	private Vector3 m_CurrentPosition; //Field offset: 0x78
	private Quaternion m_CurrentRotation; //Field offset: 0x84
	private TrackingStates m_CurrentTrackingState; //Field offset: 0x94
	private bool m_RotationBound; //Field offset: 0x98
	private bool m_PositionBound; //Field offset: 0x99
	private bool m_TrackingStateBound; //Field offset: 0x9A
	private bool m_IsFirstUpdate; //Field offset: 0x9B
	[HideInInspector]
	[Obsolete]
	[SerializeField]
	private InputAction m_PositionAction; //Field offset: 0xA0
	[HideInInspector]
	[Obsolete]
	[SerializeField]
	private InputAction m_RotationAction; //Field offset: 0xA8

	public bool ignoreTrackingState
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public InputAction positionAction
	{
		 get { } //Length: 12
		 set { } //Length: 72
	}

	public InputActionProperty positionInput
	{
		 get { } //Length: 20
		 set { } //Length: 204
	}

	public InputAction rotationAction
	{
		 get { } //Length: 12
		 set { } //Length: 72
	}

	public InputActionProperty rotationInput
	{
		 get { } //Length: 20
		 set { } //Length: 204
	}

	public InputActionProperty trackingStateInput
	{
		 get { } //Length: 20
		 set { } //Length: 204
	}

	public TrackingType trackingType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public UpdateType updateType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TrackedPoseDriver() { }

	protected virtual void Awake() { }

	private void BindActions() { }

	private void BindPosition() { }

	private void BindRotation() { }

	private void BindTrackingState() { }

	public bool get_ignoreTrackingState() { }

	public InputAction get_positionAction() { }

	public InputActionProperty get_positionInput() { }

	public InputAction get_rotationAction() { }

	public InputActionProperty get_rotationInput() { }

	public InputActionProperty get_trackingStateInput() { }

	public TrackingType get_trackingType() { }

	public UpdateType get_updateType() { }

	private static bool HasResolvedControl(InputAction action) { }

	protected virtual void OnBeforeRender() { }

	protected virtual void OnDestroy() { }

	private void OnDeviceChanged(InputDevice inputDevice, InputDeviceChange inputDeviceChange) { }

	protected void OnDisable() { }

	protected void OnEnable() { }

	private void OnPositionCanceled(CallbackContext context) { }

	private void OnPositionPerformed(CallbackContext context) { }

	private void OnRotationCanceled(CallbackContext context) { }

	private void OnRotationPerformed(CallbackContext context) { }

	private void OnTrackingStateCanceled(CallbackContext context) { }

	private void OnTrackingStatePerformed(CallbackContext context) { }

	protected virtual void OnUpdate() { }

	protected virtual void PerformUpdate() { }

	private void ReadTrackingState() { }

	private void ReadTrackingStateWithoutTrackingAction() { }

	private static void RenameAndEnable(InputAction action, string name) { }

	protected void Reset() { }

	public void set_ignoreTrackingState(bool value) { }

	public void set_positionAction(InputAction value) { }

	public void set_positionInput(InputActionProperty value) { }

	public void set_rotationAction(InputAction value) { }

	public void set_rotationInput(InputActionProperty value) { }

	public void set_trackingStateInput(InputActionProperty value) { }

	public void set_trackingType(TrackingType value) { }

	public void set_updateType(UpdateType value) { }

	protected virtual void SetLocalTransform(Vector3 newPosition, Quaternion newRotation) { }

	private void UnbindActions() { }

	private void UnbindPosition() { }

	private void UnbindRotation() { }

	private void UnbindTrackingState() { }

	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	protected void UpdateCallback() { }

}

