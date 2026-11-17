namespace Unity.Collections.LowLevel.Unsafe;

[GenerateTestsForBurstCompatibility]
public struct UnsafeAtomicCounter32
{
	public int* Counter; //Field offset: 0x0

	public UnsafeAtomicCounter32(void* ptr) { }

	public int Add(int value) { }

	public int AddSat(int value, int max = null) { }

	public void Reset(int value = null) { }

	public int Sub(int value) { }

	public int SubSat(int value, int min = null) { }

}

