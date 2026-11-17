namespace UnityEngine.XR.OpenXR;

internal class OpenXRApiVersion : T, IComparable<FixedList128Bytes<T>>
{
	[SerializeField]
	private ushort m_major; //Field offset: 0x10
	[SerializeField]
	private ushort m_minor; //Field offset: 0x12
	[SerializeField]
	private uint m_patch; //Field offset: 0x14

	internal static OpenXRApiVersion Current
	{
		 get { } //Length: 100
	}

	internal ushort Major
	{
		 get { } //Length: 8
	}

	internal ushort Minor
	{
		 get { } //Length: 8
	}

	internal uint Patch
	{
		 get { } //Length: 8
	}

	internal OpenXRApiVersion(ushort major, ushort minor, uint patch) { }

	public int CompareTo(OpenXRApiVersion other) { }

	public bool Equals(OpenXRApiVersion other) { }

	public override bool Equals(object obj) { }

	internal static OpenXRApiVersion get_Current() { }

	internal ushort get_Major() { }

	internal ushort get_Minor() { }

	internal uint get_Patch() { }

	public override int GetHashCode() { }

	public static bool op_Equality(OpenXRApiVersion lhs, OpenXRApiVersion rhs) { }

	public static bool op_GreaterThan(OpenXRApiVersion lhs, OpenXRApiVersion rhs) { }

	public static bool op_GreaterThanOrEqual(OpenXRApiVersion lhs, OpenXRApiVersion rhs) { }

	public static bool op_Inequality(OpenXRApiVersion lhs, OpenXRApiVersion rhs) { }

	public static bool op_LessThan(OpenXRApiVersion lhs, OpenXRApiVersion rhs) { }

	public static bool op_LessThanOrEqual(OpenXRApiVersion lhs, OpenXRApiVersion rhs) { }

	public override string ToString() { }

	internal static bool TryParse(string customRuntimeLoaderVersion, out OpenXRApiVersion version) { }

}

