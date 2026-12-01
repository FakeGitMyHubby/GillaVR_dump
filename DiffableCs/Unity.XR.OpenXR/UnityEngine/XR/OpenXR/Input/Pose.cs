namespace UnityEngine.XR.OpenXR.Input;

public struct Pose
{
	private bool <isTracked>k__BackingField; //Field offset: 0x0
	private InputTrackingState <trackingState>k__BackingField; //Field offset: 0x4
	private Vector3 <position>k__BackingField; //Field offset: 0x8
	private Quaternion <rotation>k__BackingField; //Field offset: 0x14
	private Vector3 <velocity>k__BackingField; //Field offset: 0x24
	private Vector3 <angularVelocity>k__BackingField; //Field offset: 0x30

	public Vector3 angularVelocity
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public bool isTracked
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Vector3 position
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public Quaternion rotation
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public InputTrackingState trackingState
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Vector3 velocity
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public Vector3 get_angularVelocity() { }

	public bool get_isTracked() { }

	public Vector3 get_position() { }

	public Quaternion get_rotation() { }

	public InputTrackingState get_trackingState() { }

	public Vector3 get_velocity() { }

	public void set_angularVelocity(Vector3 value) { }

	public void set_isTracked(bool value) { }

	public void set_position(Vector3 value) { }

	public void set_rotation(Quaternion value) { }

	public void set_trackingState(InputTrackingState value) { }

	public void set_velocity(Vector3 value) { }

}

