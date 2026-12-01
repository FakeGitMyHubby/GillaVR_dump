namespace Liv.Lck;

public class LckTabletFollow : MonoBehaviour
{
	private float _heightOffsetForPlayerHead; //Field offset: 0x20
	private float _minFollowSmoothing; //Field offset: 0x24
	private float _minFollowDistanceMultiplier; //Field offset: 0x28
	private LCKCameraController _controller; //Field offset: 0x30
	private Toggle _isFollowingToggle; //Field offset: 0x38
	private Transform _selfieCamera; //Field offset: 0x40
	private Transform _followTarget; //Field offset: 0x48
	private LckDoubleButton _smoothingDoubleButton; //Field offset: 0x50
	private LckDoubleButton _followDistanceDoubleButton; //Field offset: 0x58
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

