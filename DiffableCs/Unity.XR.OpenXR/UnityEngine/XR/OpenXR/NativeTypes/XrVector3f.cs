namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrVector3f : T
{
	public float X; //Field offset: 0x0
	public float Y; //Field offset: 0x4
	public float Z; //Field offset: 0x8

	public XrVector3f(float x, float y, float z) { }

	public XrVector3f(Vector3 value) { }

	[IsReadOnly]
	public Vector3 AsVector3() { }

	[IsReadOnly]
	public bool Equals(XrVector3f other) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	public static XrVector3f FromSessionSpaceCoordinates(float x, float y, float z) { }

	public static XrVector3f FromSessionSpaceCoordinates(Vector3 position) { }

	[IsReadOnly]
	public override int GetHashCode() { }

	[IsReadOnly]
	public Vector3 ToSessionSpaceVector3() { }

}

