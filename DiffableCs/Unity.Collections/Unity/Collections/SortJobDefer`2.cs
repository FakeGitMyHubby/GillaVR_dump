namespace Unity.Collections;

[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int), typeof(Unity.Collections.NativeSortExtension+DefaultComparer`1<System.Int32>)})]
public struct SortJobDefer`2
{
	[BurstCompile]
	public struct SegmentSort : Func<TSource, TResult>
	{
		[ReadOnly]
		internal NativeList<T> DataRO; //Field offset: 0x0
		[NativeDisableUnsafePtrRestriction]
		internal UnsafeList<T>* Data; //Field offset: 0x0
		internal U Comp; //Field offset: 0x0
		internal int SegmentWidth; //Field offset: 0x0

		public void Execute(int index) { }

	}

	[BurstCompile]
	public struct SegmentSortMerge : T
	{
		[NativeDisableUnsafePtrRestriction]
		internal T* Data; //Field offset: 0x0
		internal U Comp; //Field offset: 0x0
		internal int Length; //Field offset: 0x0
		internal int SegmentWidth; //Field offset: 0x0

		public void Execute() { }

	}

	public NativeList<T> Data; //Field offset: 0x0
	public U Comp; //Field offset: 0x0

	public JobHandle Schedule(JobHandle inputDeps = null) { }

}

