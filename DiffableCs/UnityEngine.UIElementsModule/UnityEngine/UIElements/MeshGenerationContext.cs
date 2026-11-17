namespace UnityEngine.UIElements;

public class MeshGenerationContext
{
	private class AreaNode
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal Row <.cctor>b__21_0() { }

		}

		private static ObjectPool<AreaNode> s_Pool; //Field offset: 0x0
		public RectInt rect; //Field offset: 0x10
		public AreaNode previous; //Field offset: 0x20
		public AreaNode next; //Field offset: 0x28

		private static AreaNode() { }

		public AreaNode() { }

		public static AreaNode Acquire(RectInt rect) { }

		public void AddAfter(AreaNode previous) { }

		public void Release() { }

		public void RemoveFromChain() { }

	}

	private static readonly ProfilerMarker k_AllocateMarker; //Field offset: 0x0
	private static readonly ProfilerMarker k_DrawVectorImageMarker; //Field offset: 0x8
	[CompilerGenerated]
	private VisualElement <visualElement>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private RenderData <renderData>k__BackingField; //Field offset: 0x18
	private Painter2D m_Painter2D; //Field offset: 0x20
	private MeshWriteDataPool m_MeshWriteDataPool; //Field offset: 0x28
	private TempMeshAllocatorImpl m_Allocator; //Field offset: 0x30
	private MeshGenerationDeferrer m_MeshGenerationDeferrer; //Field offset: 0x38
	private MeshGenerationNodeManager m_MeshGenerationNodeManager; //Field offset: 0x40
	[CompilerGenerated]
	private IMeshGenerator <meshGenerator>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private EntryRecorder <entryRecorder>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Entry <parentEntry>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <disposed>k__BackingField; //Field offset: 0x60

	internal bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal EntryRecorder entryRecorder
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal bool hasPainter2D
	{
		 get { } //Length: 16
	}

	internal IMeshGenerator meshGenerator
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Painter2D painter2D
	{
		 get { } //Length: 200
	}

	internal Entry parentEntry
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal RenderData renderData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public VisualElement visualElement
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static MeshGenerationContext() { }

	internal MeshGenerationContext(MeshWriteDataPool meshWriteDataPool, EntryRecorder entryRecorder, TempMeshAllocatorImpl allocator, MeshGenerationDeferrer meshGenerationDeferrer, MeshGenerationNodeManager meshGenerationNodeManager) { }

	internal void AddMeshGenerationCallback(MeshGenerationCallback callback, object userData, MeshGenerationCallbackType callbackType, bool isJobDependent) { }

	public void AddMeshGenerationJob(JobHandle jobHandle) { }

	public void AllocateTempMesh(int vertexCount, int indexCount, out NativeSlice<Vertex> vertices, out NativeSlice<ushort> indices) { }

	internal void Begin(Entry parentEntry, VisualElement ve, RenderData renderData) { }

	internal void Dispose() { }

	private void Dispose(bool disposing) { }

	internal void End() { }

	[CompilerGenerated]
	internal bool get_disposed() { }

	[CompilerGenerated]
	internal EntryRecorder get_entryRecorder() { }

	internal bool get_hasPainter2D() { }

	[CompilerGenerated]
	internal IMeshGenerator get_meshGenerator() { }

	public Painter2D get_painter2D() { }

	[CompilerGenerated]
	internal Entry get_parentEntry() { }

	[CompilerGenerated]
	internal RenderData get_renderData() { }

	[CompilerGenerated]
	public VisualElement get_visualElement() { }

	public void GetTempMeshAllocator(out TempMeshAllocator allocator) { }

	public void InsertMeshGenerationNode(out MeshGenerationNode node) { }

	internal void InsertUnsafeMeshGenerationNode(out UnsafeMeshGenerationNode node) { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

	[CompilerGenerated]
	private void set_entryRecorder(EntryRecorder value) { }

	[CompilerGenerated]
	internal void set_meshGenerator(IMeshGenerator value) { }

	[CompilerGenerated]
	private void set_parentEntry(Entry value) { }

	[CompilerGenerated]
	private void set_renderData(RenderData value) { }

	[CompilerGenerated]
	private void set_visualElement(VisualElement value) { }

}

