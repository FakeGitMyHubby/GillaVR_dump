namespace Liv.Lck.Smoothing;

[DefaultExecutionOrder(1000)]
public class LckSimpleStabilizer : MonoBehaviour
{
	public Transform _stabilizationTarget; //Field offset: 0x20
	public Transform _targetToFollow; //Field offset: 0x28
	public float _followTime; //Field offset: 0x30
	public float _rotateTime; //Field offset: 0x34
	private Vector3 _velocity; //Field offset: 0x38
	private Vector3 _rotationVelocity; //Field offset: 0x44
	private Vector3 _lastPosition; //Field offset: 0x50
	private Quaternion _lastRotation; //Field offset: 0x5C

	public LckSimpleStabilizer() { }

	private void LateUpdate() { }

	private void OnEnable() { }

	public void ReachTargetInstantly() { }

}

