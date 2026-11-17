namespace UnityEngine.UIElements.UIR;

internal abstract class MeshManager : T
{
	private struct TessellationJob : TValue
	{
		[ReadOnly]
		public TempMeshAllocator allocator; //Field offset: 0x0
		[ReadOnly]
		public NativeSlice<TessellationJobParameters> jobParameters; //Field offset: 0x8

		private void DrawBorder(UnsafeMeshGenerationNode node, ref BorderParams borderParams) { }

		private void DrawRectangle(UnsafeMeshGenerationNode node, ref NativeRectParams rectParams, Texture tex) { }

		private void DrawSprite(UnsafeMeshGenerationNode node, ref NativeRectParams rectParams, Sprite sprite) { }

		private void DrawVectorImage(UnsafeMeshGenerationNode node, ref NativeRectParams rectParams, VectorImage vi) { }

		public void Execute(int i) { }

		private T ExtractHandle(nint handlePtr) { }

	}

	private static ProfilerMarker s_MarkerAllocate; //Field offset: 0x0
	protected readonly LinkedPool<MeshHandle> m_MeshHandles; //Field offset: 0x10
	protected uint m_NextPageVertexCount; //Field offset: 0x18
	protected readonly uint m_LargeMeshVertexCount; //Field offset: 0x1C
	protected readonly float m_IndexToVertexCountRatio; //Field offset: 0x20
	protected readonly bool m_PagesGpuDataIsMapped; //Field offset: 0x24
	protected uint m_FrameIndex; //Field offset: 0x28
	protected Page m_FirstPage; //Field offset: 0x30
	protected GpuUpdater<Vertex> m_VertexUpdater; //Field offset: 0x38
	protected GpuUpdater<ushort> m_IndexUpdater; //Field offset: 0x40
	[CompilerGenerated]
	private bool <disposed>k__BackingField; //Field offset: 0x48

	protected bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static MeshManager() { }

	protected MeshManager(uint initialVertexCapacity, uint initialIndexCapacity, GpuUpdaterType gpuUpdaterType) { }

	public virtual void AdvanceFrame() { }

	public MeshHandle Allocate(uint vertexCount, uint indexCount, out NativeSlice<Vertex> vertexData, out NativeSlice<ushort> indexData, out ushort indexOffset) { }

	protected void Allocate(MeshHandle meshHandle, uint vertexCount, uint indexCount, out NativeSlice<Vertex> vertexData, out NativeSlice<ushort> indexData, bool shortLived) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	public virtual void Free(MeshHandle mesh) { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	public void OnFrameRenderingBegin() { }

	private void PruneUnusedPages() { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

	protected bool TryAllocFromPage(Page page, uint vertexCount, uint indexCount, ref Alloc va, ref Alloc ia, bool shortLived) { }

	public abstract void Update(MeshHandle mesh, uint vertexCount, out NativeSlice<Vertex> vertexData) { }

	public abstract void Update(MeshHandle mesh, uint vertexCount, uint indexCount, out NativeSlice<Vertex> vertexData, out NativeSlice<ushort> indexData, out ushort indexOffset) { }

}

