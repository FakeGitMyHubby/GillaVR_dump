namespace Unity.Collections;

[DebuggerTypeProxy(typeof(BitField32DebugView))]
[GenerateTestsForBurstCompatibility]
public struct BitField32
{
	public uint Value; //Field offset: 0x0

	public BitField32(uint initialValue = null) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckArgs(int pos, int numBits) { }

	public void Clear() { }

	public int CountBits() { }

	public int CountLeadingZeros() { }

	public int CountTrailingZeros() { }

	public uint GetBits(int pos, int numBits = null) { }

	public bool IsSet(int pos) { }

	public void SetBits(int pos, bool value) { }

	public void SetBits(int pos, bool value, int numBits) { }

	public bool TestAll(int pos, int numBits = null) { }

	public bool TestAny(int pos, int numBits = null) { }

	public bool TestNone(int pos, int numBits = null) { }

}

