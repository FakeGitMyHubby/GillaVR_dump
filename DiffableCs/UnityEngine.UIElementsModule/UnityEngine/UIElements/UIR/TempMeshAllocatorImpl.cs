namespace UnityEngine.UIElements.UIR;

internal class TempMeshAllocatorImpl : T
{
	private struct Page
	{
		public NativeArray<T> array; //Field offset: 0x0
		public int used; //Field offset: 0x0

	}

	private GCHandle m_GCHandle; //Field offset: 0x10
	private ThreadData[] m_ThreadData; //Field offset: 0x18
	private TempAllocator<Vertex> m_VertexPool; //Field offset: 0x20
	private TempAllocator<ushort> m_IndexPool; //Field offset: 0x28
	[CompilerGenerated]
	private bool <disposed>k__BackingField; //Field offset: 0x30

	protected bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public TempMeshAllocatorImpl() { }

	private NativeSlice<T> Allocate(int count, int alignment) { }

	public void AllocateTempMesh(int vertexCount, int indexCount, out NativeSlice<Vertex> vertices, out NativeSlice<ushort> indices) { }

	public void Clear() { }

	public void CreateNativeHandle(out TempMeshAllocator allocator) { }

	public void Dispose() { }

	protected void Dispose(bool disposing) { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

}

