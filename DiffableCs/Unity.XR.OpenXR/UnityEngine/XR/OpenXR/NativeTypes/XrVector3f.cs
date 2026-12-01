namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrVector3f : List<SpriteGlyph>
{
	public float X; //Field offset: 0x0
	public float Y; //Field offset: 0x4
	public float Z; //Field offset: 0x8

	public XrVector3f(float x, float y, float z) { }

	public XrVector3f(Vector3 value) { }

	public Vector3 AsVector3() { }

	public bool Equals(XrVector3f other) { }

	public override bool Equals(object obj) { }

	public static XrVector3f FromSessionSpaceCoordinates(float x, float y, float z) { }

	public static XrVector3f FromSessionSpaceCoordinates(Vector3 position) { }

	public override int GetHashCode() { }

	public Vector3 ToSessionSpaceVector3() { }

}

