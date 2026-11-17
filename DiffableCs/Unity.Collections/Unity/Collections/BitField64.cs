namespace Unity.Collections;

[DebuggerTypeProxy(typeof(BitField64DebugView))]
[GenerateTestsForBurstCompatibility]
public struct BitField64
{
	public ulong Value; //Field offset: 0x0

	public BitField64(ulong initialValue = null) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckArgs(int pos, int numBits) { }

	public void Clear() { }

	public int CountBits() { }

	public int CountLeadingZeros() { }

	public int CountTrailingZeros() { }

	public ulong GetBits(int pos, int numBits = null) { }

	public bool IsSet(int pos) { }

	public void SetBits(int pos, bool value) { }

	public void SetBits(int pos, bool value, int numBits = null) { }

	public bool TestAll(int pos, int numBits = null) { }

	public bool TestAny(int pos, int numBits = null) { }

	public bool TestNone(int pos, int numBits = null) { }

}

