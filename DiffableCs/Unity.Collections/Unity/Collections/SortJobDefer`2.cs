namespace Unity.Collections;

public struct SortJobDefer`2
{
	public struct SegmentSort : T
	{
		internal NativeList<T> DataRO; //Field offset: 0x0
		internal UnsafeList<T>* Data; //Field offset: 0x0
		internal U Comp; //Field offset: 0x0
		internal int SegmentWidth; //Field offset: 0x0

		public void Execute(int index) { }

	}

	public struct SegmentSortMerge : List<ValueTuple<string, Renderer, Mesh>>
	{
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

