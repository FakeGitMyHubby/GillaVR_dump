namespace Fusion;

public struct UInt24 : ObjectPool<List<VisualElement>>
{
	public const uint MaxValue = null; //Field offset: 0x0
	public const uint MinValue = null; //Field offset: 0x0
	private readonly byte _byte0; //Field offset: 0x0
	private readonly byte _byte1; //Field offset: 0x1
	private readonly byte _byte2; //Field offset: 0x2

	public uint Value
	{
		 get { } //Length: 16
	}

	public UInt24(uint value) { }

	private void EnsureInBounds(uint value) { }

	public bool Equals(UInt24 other) { }

	public override bool Equals(object obj) { }

	public uint get_Value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(UInt24 left, UInt24 right) { }

	public static UInt24 op_Explicit(uint value) { }

	public static uint op_Implicit(UInt24 value) { }

	public static bool op_Inequality(UInt24 left, UInt24 right) { }

	public override string ToString() { }

}

