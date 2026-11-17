namespace Liv.Lck;

public class LckTabletFollow : MonoBehaviour
{
	[Header("Settings")]
	[SerializeField]
	[Tooltip("An offset applied to the HMD's position to estimate the player's head/neck position. A small downward offset is typical.")]
	private float _heightOffsetForPlayerHead; //Field offset: 0x20
	[SerializeField]
	[Tooltip("The minimum smoothing value, preventing the tablet from becoming too rigid even at the lowest user setting.")]
	private float _minFollowSmoothing; //Field offset: 0x24
	[SerializeField]
	[Tooltip("A multiplier applied to the value from the follow distance UI button to determine the actual follow distance in world units.")]
	private float _minFollowDistanceMultiplier; //Field offset: 0x28
	[Header("References")]
	[SerializeField]
	[Tooltip("A reference to the main camera controller to get access to the HMD transform.")]
	private LCKCameraController _controller; //Field offset: 0x30
	[SerializeField]
	[Tooltip("The UI toggle that enables or disables the follow behavior.")]
	private Toggle _isFollowingToggle; //Field offset: 0x38
	[SerializeField]
	[Tooltip("A reference to the transform of the virtual selfie camera. The tablet will orient itself based on this camera's position.")]
	private Transform _selfieCamera; //Field offset: 0x40
	[SerializeField]
	[Tooltip("An optional, specific transform for the tablet to follow. If this is not set, it will default to following the user's HMD (player head).")]
	private Transform _followTarget; //Field offset: 0x48
	[SerializeField]
	[Tooltip("The UI button used to adjust the follow smoothing.")]
	private LckDoubleButton _smoothingDoubleButton; //Field offset: 0x50
	[SerializeField]
	[Tooltip("The UI button used to adjust the minimum follow distance.")]
	private LckDoubleButton _followDistanceDoubleButton; //Field offset: 0x58
	[SerializeField]
	[Tooltip("The root Rigidbody of the tablet. All movement is applied to this component.")]
	private Rigidbody _rigidbodyRoot; //Field offset: 0x60
	private bool _isInCorrectCameraMode; //Field offset: 0x68
	private bool _isFollowToggleOn; //Field offset: 0x69
	private Vector3 _followVelocity; //Field offset: 0x6C
	private Vector3 _targetPosition; //Field offset: 0x78
	private float _minFollowDistance; //Field offset: 0x84
	private float _followSmoothing; //Field offset: 0x88
	private RigidbodyInterpolation _defaultInterpolation; //Field offset: 0x8C

	public LckTabletFollow() { }

	private float CalculateFollowSmoothing(float value) { }

	private void FixedUpdate() { }

	private void OnCameraModeChanged(CameraMode mode) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnFollowDistanceChanged(float value) { }

	private void OnIsFollowToggled(bool value) { }

	private void OnSmoothingChanged(float value) { }

	private void ProcessTabletFollowingWithRigidbody() { }

	public void SetFollowTarget(Transform target) { }

	private void SetInitialValuesFromDoubleButtons() { }

	private void Start() { }

}

