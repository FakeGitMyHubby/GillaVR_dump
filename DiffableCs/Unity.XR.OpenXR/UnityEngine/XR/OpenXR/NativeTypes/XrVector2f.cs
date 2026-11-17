namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrVector2f : IComparable<FixedList4096Bytes<T>>
{
	public float X; //Field offset: 0x0
	public float Y; //Field offset: 0x4

	public XrVector2f(float x, float y) { }

	public XrVector2f(Vector2 value) { }

	public Vector2 AsVector2() { }

	public bool Equals(XrVector2f other) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

}

