namespace UnityEngine.UIElements.UIR;

internal sealed class MeshManagerTracked : MeshManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<MeshHandle> <>9__15_0; //Field offset: 0x8
		public static Action<MeshHandle> <>9__15_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal MeshHandle <.ctor>b__15_0() { }

		internal void <.ctor>b__15_1(MeshHandle mh) { }

	}

	internal struct AllocToUpdate
	{
		public uint id; //Field offset: 0x0
		public uint allocTime; //Field offset: 0x4
		public MeshHandle meshHandle; //Field offset: 0x8
		public Alloc permAllocVerts; //Field offset: 0x10
		public Alloc permAllocIndices; //Field offset: 0x28
		public Page permPage; //Field offset: 0x40
		public bool copyBackIndices; //Field offset: 0x48

	}

	private List<List<AllocToFree>> m_DeferredFrees; //Field offset: 0x50
	private List<List<AllocToUpdate>> m_Updates; //Field offset: 0x58
	private uint m_NextUpdateID; //Field offset: 0x60

	public MeshManagerTracked(uint initialVertexCapacity, uint initialIndexCapacity) { }

	internal List<AllocToUpdate> ActiveUpdatesForMeshHandle(MeshHandle mesh) { }

	public override void AdvanceFrame() { }

	protected override void Dispose(bool disposing) { }

	public override void Free(MeshHandle mesh) { }

	public override void Update(MeshHandle mesh, uint vertexCount, out NativeSlice<Vertex> vertexData) { }

	public override void Update(MeshHandle mesh, uint vertexCount, uint indexCount, out NativeSlice<Vertex> vertexData, out NativeSlice<ushort> indexData, out ushort indexOffset) { }

	private void UpdateAfterGPUUsedData(MeshHandle mesh, uint vertexCount, uint indexCount, out NativeSlice<Vertex> vertexData, out NativeSlice<ushort> indexData, out ushort indexOffset, bool copyBackIndices) { }

	private void UpdateCopyBackIndices(MeshHandle mesh, bool copyBackIndices) { }

}

