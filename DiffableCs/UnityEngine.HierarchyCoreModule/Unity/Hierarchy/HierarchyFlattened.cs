namespace Unity.Hierarchy;

public sealed class HierarchyFlattened : PlayFabRequestEvent<PurchaseItemRequest>
{
	private nint m_Ptr; //Field offset: 0x10
	internal readonly Hierarchy m_Hierarchy; //Field offset: 0x18
	private ReadOnlyNativeVector<HierarchyFlattenedNode> m_FlattenedNodes; //Field offset: 0x20
	private int m_Version; //Field offset: 0x30
	private readonly bool m_IsOwner; //Field offset: 0x34

	private HierarchyFlattened(nint nativePtr, Hierarchy hierarchy, nint flattenedNodesPtr, int flattenedNodesCount, int version) { }

	private static nint CreateHierarchyFlattened(nint nativePtr, nint hierarchyPtr, nint flattenedNodesPtr, int flattenedNodesCount, int version) { }

	private static void Destroy(nint nativePtr) { }

	public void Dispose() { }

	private void Dispose(bool disposing) { }

	protected override void Finalize() { }

	internal static HierarchyFlattened FromIntPtr(nint handlePtr) { }

	private static void UpdateHierarchyFlattened(nint handlePtr, nint flattenedNodesPtr, int flattenedNodesCount, int version) { }

}

