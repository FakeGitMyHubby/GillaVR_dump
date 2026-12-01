namespace UnityEngine.Rendering;

internal struct HashFNV1A32
{
	private const uint k_Prime = null; //Field offset: 0x0
	private const uint k_OffsetBasis = null; //Field offset: 0x0
	private uint m_Hash; //Field offset: 0x0

	public int value
	{
		 get { } //Length: 8
	}

	public void Append(in int input) { }

	public void Append(in uint input) { }

	public void Append(in bool input) { }

	public void Append(in float input) { }

	public void Append(in double input) { }

	public void Append(in Vector2 input) { }

	public void Append(in Vector3 input) { }

	public void Append(in Vector4 input) { }

	public void Append(T input) { }

	public static HashFNV1A32 Create() { }

	public int get_value() { }

	public override int GetHashCode() { }

}

