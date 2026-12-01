namespace Unity.Hierarchy;

public sealed class HierarchyViewModel : PlayFabRequestEvent<RedeemCouponRequest>
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<HierarchySearchFilter, bool> <>9__36_0; //Field offset: 0x8
		public static Func<HierarchySearchFilter, bool> <>9__36_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <.ctor>b__36_0(HierarchySearchFilter f) { }

		internal bool <.ctor>b__36_1(HierarchySearchFilter f) { }

	}

	internal static class BindingsMarshaller
	{

		public static nint ConvertToUnmanaged(HierarchyViewModel viewModel) { }

	}

	private nint m_Ptr; //Field offset: 0x10
	internal readonly Hierarchy m_Hierarchy; //Field offset: 0x18
	internal readonly HierarchyFlattened m_HierarchyFlattened; //Field offset: 0x20
	private ReadOnlyNativeVector<HierarchyFlattenedNode> m_FlattenedNodes; //Field offset: 0x28
	private ReadOnlyNativeVector<HierarchyNode> m_Nodes; //Field offset: 0x38
	private int m_Version; //Field offset: 0x48
	private readonly bool m_IsOwner; //Field offset: 0x4C
	private FlagsChangedEventHandler FlagsChanged; //Field offset: 0x50
	private IHierarchySearchQueryParser <QueryParser>k__BackingField; //Field offset: 0x58

	internal HierarchySearchQueryDescriptor Query
	{
		 get { } //Length: 80
	}

	internal IHierarchySearchQueryParser QueryParser
	{
		 set { } //Length: 8
	}

	private HierarchyViewModel(nint nativePtr, HierarchyFlattened hierarchyFlattened, nint flattenedNodesPtr, int flattenedNodesCount, nint nodesPtr, int nodesCount, int version) { }

	private static nint CreateHierarchyViewModel(nint nativePtr, nint flattenedPtr, nint flattenedNodesPtr, int flattenedNodesCount, nint nodesPtr, int nodesCount, int version) { }

	private static void Destroy(nint nativePtr) { }

	public void Dispose() { }

	private void Dispose(bool disposing) { }

	protected override void Finalize() { }

	internal static HierarchyViewModel FromIntPtr(nint handlePtr) { }

	internal HierarchySearchQueryDescriptor get_Query() { }

	private static HierarchySearchQueryDescriptor get_Query_Injected(nint _unity_self) { }

	private static void InvokeFlagsChanged(nint handlePtr, HierarchyNodeFlags flags) { }

	private static void SearchBegin(nint handlePtr) { }

	internal void set_QueryParser(IHierarchySearchQueryParser value) { }

	private static void UpdateHierarchyViewModel(nint handlePtr, nint flattenedNodesPtr, int flattenedNodesCount, nint nodesPtr, int nodesCount, int version) { }

}

