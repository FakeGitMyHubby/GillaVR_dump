namespace Liv.Lck.Smoothing;

public class LckStabilizer : MonoBehaviour
{
	private Transform _stabilizationTarget; //Field offset: 0x20
	private Transform _targetToFollow; //Field offset: 0x28
	private float _positionalSmoothing; //Field offset: 0x30
	private float _rotationalSmoothing; //Field offset: 0x34
	private bool _affectPosition; //Field offset: 0x38
	private bool _affectRotation; //Field offset: 0x39
	private UpdateTimingMode _stabilizationUpdateTimingMode; //Field offset: 0x3C
	private Transform _stabilizationSpaceOrigin; //Field offset: 0x40
	private KalmanFilterVector3 _positionFilter; //Field offset: 0x48
	private KalmanFilterQuaternion _rotationFilter; //Field offset: 0x50

	public bool AffectPosition
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool AffectRotation
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private bool HasCustomStabilizationSpace
	{
		 get { } //Length: 92
	}

	public float PositionalSmoothing
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private KalmanFilterVector3 PositionFilter
	{
		 get { } //Length: 184
	}

	public float RotationalSmoothing
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private KalmanFilterQuaternion RotationFilter
	{
		 get { } //Length: 192
	}

	public Transform StabilizationSpaceOrigin
	{
		 get { } //Length: 8
		 set { } //Length: 156
	}

	public Transform StabilizationTarget
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public UpdateTimingMode StabilizationUpdateTimingMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Transform TargetToFollow
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LckStabilizer() { }

	private void DoStabilizationUpdate(float positionalSmoothing, float rotationalSmoothing) { }

	private void FixedUpdate() { }

	public bool get_AffectPosition() { }

	public bool get_AffectRotation() { }

	private bool get_HasCustomStabilizationSpace() { }

	public float get_PositionalSmoothing() { }

	private KalmanFilterVector3 get_PositionFilter() { }

	public float get_RotationalSmoothing() { }

	private KalmanFilterQuaternion get_RotationFilter() { }

	public Transform get_StabilizationSpaceOrigin() { }

	public Transform get_StabilizationTarget() { }

	public UpdateTimingMode get_StabilizationUpdateTimingMode() { }

	public Transform get_TargetToFollow() { }

	private Vector3 GetStabilizationSpacePosition(Vector3 worldPosition) { }

	private Quaternion GetStabilizationSpaceRotation(Quaternion worldRotation) { }

	private Vector3 GetWorldPosition(Vector3 stabilizationSpacePosition) { }

	private Quaternion GetWorldRotation(Quaternion stabilizationSpaceRotation) { }

	private void HandleStabilizationSpaceChanged() { }

	private void LateUpdate() { }

	public void ReachTargetInstantly() { }

	public void set_AffectPosition(bool value) { }

	public void set_AffectRotation(bool value) { }

	public void set_PositionalSmoothing(float value) { }

	public void set_RotationalSmoothing(float value) { }

	public void set_StabilizationSpaceOrigin(Transform value) { }

	public void set_StabilizationTarget(Transform value) { }

	public void set_StabilizationUpdateTimingMode(UpdateTimingMode value) { }

	public void set_TargetToFollow(Transform value) { }

	private void Update() { }

}

