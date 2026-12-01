namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrQuaternionf : List<SkinnedMeshRenderer>
{
	public float X; //Field offset: 0x0
	public float Y; //Field offset: 0x4
	public float Z; //Field offset: 0x8
	public float W; //Field offset: 0xC

	public XrQuaternionf(float x, float y, float z, float w) { }

	public XrQuaternionf(Quaternion quaternion) { }

	public Quaternion AsQuaternion() { }

	public bool Equals(XrQuaternionf other) { }

	public override bool Equals(object obj) { }

	public static XrQuaternionf FromSessionSpaceCoordinates(float x, float y, float z, float w) { }

	public static XrQuaternionf FromSessionSpaceCoordinates(Quaternion quaternion) { }

	public override int GetHashCode() { }

	public Quaternion ToSessionSpaceQuaternion() { }

}

