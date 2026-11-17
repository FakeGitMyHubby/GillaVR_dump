namespace Unity.Collections;

[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int), typeof(Unity.Collections.NativeSortExtension+DefaultComparer`1<System.Int32>)})]
public struct SortJob`2
{
	[BurstCompile]
	public struct SegmentSort : Func<TSource, TResult>
	{
		[NativeDisableUnsafePtrRestriction]
		internal T* Data; //Field offset: 0x0
		internal U Comp; //Field offset: 0x0
		internal int Length; //Field offset: 0x0
		internal int SegmentWidth; //Field offset: 0x0

		public void Execute(int index) { }

	}

	private struct SortIndicesComparer`2 : T
	{
		internal T* data; //Field offset: 0x0
		internal U comp; //Field offset: 0x0

		public int Compare(int x, int y) { }

	}

	public T* Data; //Field offset: 0x0
	public U Comp; //Field offset: 0x0
	public int Length; //Field offset: 0x0

	public JobHandle Schedule(JobHandle inputDeps = null) { }

}

