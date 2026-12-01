namespace Unity.Hierarchy;

public sealed class Hierarchy : PlayFabRequestEvent<PurchaseItemRequest>
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToUnmanaged(Hierarchy hierarchy) { }

	}

	public struct Enumerator : PlayFabRequestEvent<PurchaseInventoryItemsRequest>
	{
		private readonly nint[] m_Handlers; //Field offset: 0x0
		private readonly int m_Count; //Field offset: 0x8
		private int m_Index; //Field offset: 0xC

		public HierarchyNodeTypeHandlerBase Current
		{
			 get { } //Length: 128
		}

		internal Enumerator(Hierarchy hierarchy) { }

		public void Dispose() { }

		public HierarchyNodeTypeHandlerBase get_Current() { }

		public bool MoveNext() { }

	}

	private nint m_Ptr; //Field offset: 0x10
	private readonly nint m_RootPtr; //Field offset: 0x18
	private readonly nint m_VersionPtr; //Field offset: 0x20
	private readonly bool m_IsOwner; //Field offset: 0x28
	private HandlerCreatedEventHandler HandlerCreated; //Field offset: 0x30

	private Hierarchy(nint nativePtr, nint rootPtr, nint versionPtr) { }

	private static nint CreateHierarchy(nint nativePtr, nint rootPtr, nint versionPtr) { }

	private static void Destroy(nint nativePtr) { }

	public void Dispose() { }

	private void Dispose(bool disposing) { }

	public HierarchyNodeTypeHandlerBaseEnumerable EnumerateNodeTypeHandlersBase() { }

	protected override void Finalize() { }

	internal static Hierarchy FromIntPtr(nint handlePtr) { }

	internal int GetNodeTypeHandlersBaseCount() { }

	private static int GetNodeTypeHandlersBaseCount_Injected(nint _unity_self) { }

	internal int GetNodeTypeHandlersBaseSpan(Span<nint> outHandlers) { }

	private static int GetNodeTypeHandlersBaseSpan_Injected(nint _unity_self, ref ManagedSpanWrapper outHandlers) { }

	private static void InvokeHandlerCreated(nint hierarchyPtr, nint handlerPtr) { }

}

