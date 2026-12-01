namespace Unity.Hierarchy;

public sealed class HierarchyCommandList : T
{
	internal delegate HandlerCreatedEventHandler
	{

		public HandlerCreatedEventHandler(object object, nint method) { }

		public virtual void Invoke(HierarchyNodeTypeHandlerBase handler) { }

	}

	private nint m_Ptr; //Field offset: 0x10
	private readonly bool m_IsOwner; //Field offset: 0x18

	private HierarchyCommandList(nint nativePtr) { }

	private static nint CreateCommandList(nint nativePtr) { }

	private static void Destroy(nint nativePtr) { }

	public void Dispose() { }

	private void Dispose(bool disposing) { }

	protected override void Finalize() { }

	internal static HierarchyCommandList FromIntPtr(nint handlePtr) { }

}

