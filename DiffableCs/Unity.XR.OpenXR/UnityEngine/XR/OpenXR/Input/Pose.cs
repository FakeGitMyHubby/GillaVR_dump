namespace UnityEngine.XR.OpenXR.Input;

public struct Pose
{
	[CompilerGenerated]
	private bool <isTracked>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private InputTrackingState <trackingState>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private Vector3 <position>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Quaternion <rotation>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private Vector3 <velocity>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private Vector3 <angularVelocity>k__BackingField; //Field offset: 0x30

	public Vector3 angularVelocity
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool isTracked
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Vector3 position
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public Quaternion rotation
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public InputTrackingState trackingState
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Vector3 velocity
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Vector3 get_angularVelocity() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_isTracked() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Vector3 get_position() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Quaternion get_rotation() { }

	[CompilerGenerated]
	[IsReadOnly]
	public InputTrackingState get_trackingState() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Vector3 get_velocity() { }

	[CompilerGenerated]
	public void set_angularVelocity(Vector3 value) { }

	[CompilerGenerated]
	public void set_isTracked(bool value) { }

	[CompilerGenerated]
	public void set_position(Vector3 value) { }

	[CompilerGenerated]
	public void set_rotation(Quaternion value) { }

	[CompilerGenerated]
	public void set_trackingState(InputTrackingState value) { }

	[CompilerGenerated]
	public void set_velocity(Vector3 value) { }

}

