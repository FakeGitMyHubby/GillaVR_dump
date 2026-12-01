namespace UnityEngine.InputSystem.XR;

public struct PoseState : T
{
	internal const int kSizeInBytes = null; //Field offset: 0x0
	internal static readonly FourCC s_Format; //Field offset: 0x0
	public bool isTracked; //Field offset: 0x0
	public InputTrackingState trackingState; //Field offset: 0x4
	public Vector3 position; //Field offset: 0x8
	public Quaternion rotation; //Field offset: 0x14
	public Vector3 velocity; //Field offset: 0x24
	public Vector3 angularVelocity; //Field offset: 0x30

	public FourCC format
	{
		 get { } //Length: 88
	}

	private static PoseState() { }

	public PoseState(bool isTracked, InputTrackingState trackingState, Vector3 position, Quaternion rotation, Vector3 velocity, Vector3 angularVelocity) { }

	public FourCC get_format() { }

}

