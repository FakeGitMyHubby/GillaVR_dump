namespace UnityEngine.UIElements.Layout;

internal class LayoutManager : T
{
	private class Block
	{
		public uint start; //Field offset: 0x18
		public uint end; //Field offset: 0x1C
		public Block prev; //Field offset: 0x20
		public Block next; //Field offset: 0x28
		public Block prevAvailable; //Field offset: 0x30
		public Block nextAvailable; //Field offset: 0x38
		public bool allocated; //Field offset: 0x40

		public uint size
		{
			 get { } //Length: 12
		}

		public Block() { }

		public uint get_size() { }

	}

	private enum SharedManagerState : int
	{
		Uninitialized = null,
		Initialized = null,
		Shutdown = null,
	}

	private static SharedManagerState s_Initialized; //Field offset: 0x0
	private static bool s_AppDomainUnloadRegistered; //Field offset: 0x4
	private static LayoutManager s_SharedInstance; //Field offset: 0x8
	private static readonly List<LayoutManager> s_Managers; //Field offset: 0x10
	private readonly int m_Index; //Field offset: 0x10
	private UnmanagedDataStore m_Nodes; //Field offset: 0x18
	private UnmanagedDataStore m_Configs; //Field offset: 0x30
	private readonly ConcurrentQueue<UnmanagedDataHandle> m_NodesToFree; //Field offset: 0x48
	private readonly UnmanagedDataHandle m_DefaultConfig; //Field offset: 0x50
	private readonly ManagedObjectStore<LayoutMeasureFunction> m_ManagedMeasureFunctions; //Field offset: 0x58
	private readonly ManagedObjectStore<LayoutBaselineFunction> m_ManagedBaselineFunctions; //Field offset: 0x60
	private readonly ManagedObjectStore<GCHandle> m_ManagedOwners; //Field offset: 0x68
	private readonly ProfilerMarker m_CollectMarker; //Field offset: 0x70
	private int m_HighMark; //Field offset: 0x78
	private ComputedStyle m_InitialStyle; //Field offset: 0x80

	internal UnmanagedDataStore Configs
	{
		 get { } //Length: 20
	}

	private static int DefaultCapacity
	{
		 get { } //Length: 8
	}

	public static bool IsSharedManagerCreated
	{
		 get { } //Length: 96
	}

	internal UnmanagedDataStore Nodes
	{
		 get { } //Length: 20
	}

	public static LayoutManager SharedManager
	{
		 get { } //Length: 92
	}

	private static LayoutManager() { }

	public LayoutManager(Allocator allocator, int initialNodeCapacity) { }

	public LayoutManager(Allocator allocator) { }

	public void Collect() { }

	public LayoutConfig CreateConfig() { }

	public LayoutNode CreateNode() { }

	private LayoutNode CreateNodeInternal(UnmanagedDataHandle configHandle) { }

	public void DestroyConfig(ref LayoutConfig config) { }

	public void Dispose() { }

	private void Dispose(bool domainUnload) { }

	public void EnqueueNodeForRecycling(ref LayoutNode node) { }

	private void FreeNode(UnmanagedDataHandle handle) { }

	internal UnmanagedDataStore get_Configs() { }

	private static int get_DefaultCapacity() { }

	public static bool get_IsSharedManagerCreated() { }

	internal UnmanagedDataStore get_Nodes() { }

	public static LayoutManager get_SharedManager() { }

	private LayoutDataAccess GetAccess() { }

	public LayoutBaselineFunction GetBaselineFunction(UnmanagedDataHandle handle) { }

	public LayoutConfig GetDefaultConfig() { }

	internal static LayoutManager GetManager(int index) { }

	public LayoutMeasureFunction GetMeasureFunction(UnmanagedDataHandle handle) { }

	public VisualElement GetOwner(UnmanagedDataHandle handle) { }

	private static void Initialize() { }

	public void SetMeasureFunction(UnmanagedDataHandle handle, LayoutMeasureFunction value) { }

	public void SetOwner(UnmanagedDataHandle handle, VisualElement value) { }

	private static void Shutdown() { }

	private void TryRecycleNodes() { }

	private void TryRecycleSingleNode() { }

}

