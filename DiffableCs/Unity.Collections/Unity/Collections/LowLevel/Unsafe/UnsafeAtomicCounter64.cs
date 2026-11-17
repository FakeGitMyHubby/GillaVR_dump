namespace Unity.Collections.LowLevel.Unsafe;

[GenerateTestsForBurstCompatibility]
public struct UnsafeAtomicCounter64
{
	public long* Counter; //Field offset: 0x0

	public UnsafeAtomicCounter64(void* ptr) { }

	public long Add(long value) { }

	public long AddSat(long value, long max = null) { }

	public void Reset(long value = null) { }

	public long Sub(long value) { }

	public long SubSat(long value, long min = null) { }

}

