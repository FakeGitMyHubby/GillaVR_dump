namespace Unity.Collections;

public struct SortJob`2
{
	public struct SegmentSort : T
	{
		internal T* Data; //Field offset: 0x0
		internal U Comp; //Field offset: 0x0
		internal int Length; //Field offset: 0x0
		internal int SegmentWidth; //Field offset: 0x0

		public void Execute(int index) { }

	}

	private struct SortIndicesComparer`2 : List<ValueTuple<SkinnedMeshRenderer, Mesh, Mesh>>
	{
		internal U* data; //Field offset: 0x0
		internal T comp; //Field offset: 0x0

		public int Compare(int x, int y) { }

	}

	public T* Data; //Field offset: 0x0
	public U Comp; //Field offset: 0x0
	public int Length; //Field offset: 0x0

	public JobHandle Schedule(JobHandle inputDeps = null) { }

}

