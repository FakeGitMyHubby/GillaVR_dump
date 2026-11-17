namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrPosef : IComparable<FixedList4096Bytes<T>>
{
	public XrQuaternionf Orientation; //Field offset: 0x0
	public XrVector3f Position; //Field offset: 0x10

	public XrPosef(Vector3 vec3, Quaternion quaternion) { }

	public XrPosef(Pose pose) { }

	public bool Equals(XrPosef other) { }

	public override bool Equals(object obj) { }

	public static XrPosef FromSessionSpaceCoordinates(Vector3 position, Quaternion rotation) { }

	public static XrPosef FromSessionSpaceCoordinates(Pose pose) { }

	public override int GetHashCode() { }

	public Pose ToSessionSpacePose() { }

}

