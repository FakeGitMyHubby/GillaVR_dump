namespace Unity.Hierarchy;

[NativeHeader("Modules/HierarchyCore/HierarchyCommandListBindings.h")]
[NativeHeader("Modules/HierarchyCore/Public/HierarchyCommandList.h")]
[RequiredByNativeCode]
public sealed class HierarchyCommandList : IEquatable<GlyphRect>
{
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.HierarchyModule"})]
	internal delegate HandlerCreatedEventHandler
	{

		public HandlerCreatedEventHandler(object object, nint method) { }

		public virtual void Invoke(HierarchyNodeTypeHandlerBase handler) { }

	}

	private nint m_Ptr; //Field offset: 0x10
	private readonly bool m_IsOwner; //Field offset: 0x18

	private HierarchyCommandList(nint nativePtr) { }

	[RequiredByNativeCode]
	private static nint CreateCommandList(nint nativePtr) { }

	[FreeFunction("HierarchyCommandListBindings::Destroy", IsThreadSafe = True)]
	private static void Destroy(nint nativePtr) { }

	public void Dispose() { }

	private void Dispose(bool disposing) { }

	protected override void Finalize() { }

	internal static HierarchyCommandList FromIntPtr(nint handlePtr) { }

}

