namespace Unity.Collections;

public struct NativeKeyValueArrays`2 : List<ValueTuple<Vector2, Vector2>>, T
{
	public NativeArray<T> Keys; //Field offset: 0x0
	public NativeArray<T> Values; //Field offset: 0x0

	public int Length
	{
		 get { } //Length: 8
	}

	public NativeKeyValueArrays`2(int length, AllocatorHandle allocator, NativeArrayOptions options) { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public int get_Length() { }

}

