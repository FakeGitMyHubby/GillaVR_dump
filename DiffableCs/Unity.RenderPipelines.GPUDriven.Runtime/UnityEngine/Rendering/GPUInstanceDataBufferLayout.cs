namespace UnityEngine.Rendering;

internal struct GPUInstanceDataBufferLayout : T, IEnumerable<TSource>, T
{
	internal static class CopyKernelID
	{
		public static readonly int kDispatchThreadGroupBase; //Field offset: 0x0
		public static readonly int kInputComponentsCount; //Field offset: 0x4
		public static readonly int kInputThreadGroupBeginIndices; //Field offset: 0x8
		public static readonly int kInputComponentDataAddresses; //Field offset: 0xC
		public static readonly int kOutputComponentDataAddresses; //Field offset: 0x10
		public static readonly int kOutputComponentDataUIntSizes; //Field offset: 0x14
		public static readonly int kInputBuffer; //Field offset: 0x18
		public static readonly int kOutputBuffer; //Field offset: 0x1C

		private static CopyKernelID() { }

	}

	public struct ReadOnly
	{
		public readonly ReadOnly<GPUArchetypeHandle> archetypes; //Field offset: 0x0
		public readonly ReadOnly<int> instancesCount; //Field offset: 0x10
		public readonly ReadOnly<int> archetypeIndex; //Field offset: 0x20

		public ReadOnly(GPUInstanceDataBufferLayout layout) { }

		public int FindArchetypeIndex(GPUArchetypeHandle archetype) { }

	}

	private NativeList<GPUArchetypeHandle> m_Archetypes; //Field offset: 0x0
	private NativeList<int> m_InstancesCount; //Field offset: 0x8
	private NativeList<int> m_ArchetypeIndex; //Field offset: 0x10

	public ReadOnly<GPUArchetypeHandle> archetypes
	{
		 get { } //Length: 72
	}

	public ReadOnly<int> instancesCount
	{
		 get { } //Length: 72
	}

	public GPUInstanceDataBufferLayout(int capacity, Allocator allocator) { }

	public GPUInstanceDataBufferLayout(in GPUInstanceDataBufferLayout otherLayout, Allocator allocator) { }

	public void Add(GPUArchetypeHandle archetype, int instanceCount) { }

	public ReadOnly AsReadOnly() { }

	public void Dispose() { }

	public bool Equals(GPUInstanceDataBufferLayout other) { }

	public int FindArchetypeIndex(GPUArchetypeHandle archetype) { }

	public ReadOnly<GPUArchetypeHandle> get_archetypes() { }

	public ReadOnly<int> get_instancesCount() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__10))]
	public IEnumerator GetEnumerator() { }

}

