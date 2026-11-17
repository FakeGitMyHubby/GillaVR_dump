namespace Unity.Hierarchy;

[NativeHeader("Modules/HierarchyCore/HierarchyNodeTypeHandlerBaseBindings.h")]
[NativeHeader("Modules/HierarchyCore/Public/HierarchyNodeTypeHandlerBase.h")]
[RequiredByNativeCode]
public abstract class HierarchyNodeTypeHandlerBase
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToUnmanaged(HierarchyNodeTypeHandlerBase handler) { }

	}

	[AutoStaticsCleanupOnCodeReload]
	private static readonly Dictionary<Type, int> s_NodeTypes; //Field offset: 0x0
	internal readonly nint m_Ptr; //Field offset: 0x10
	private readonly Hierarchy m_Hierarchy; //Field offset: 0x18
	private readonly HierarchyCommandList m_CommandList; //Field offset: 0x20

	private static HierarchyNodeTypeHandlerBase() { }

	[EditorBrowsable(1)]
	[FreeFunction("HierarchyNodeTypeHandlerBaseBindings::ChangesPending", HasExplicitThis = True, IsThreadSafe = True)]
	[Obsolete("ChangesPending is obsolete, it is replaced by adding commands into the hierarchy node type handler's CommandList.", False)]
	protected virtual bool ChangesPending() { }

	private static bool ChangesPending_Injected(nint _unity_self) { }

	[RequiredByNativeCode]
	private static nint CreateNodeTypeHandlerFromType(nint nativePtr, Type handlerType, nint hierarchyPtr, nint cmdListPtr) { }

	protected virtual void Dispose(bool disposing) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.HierarchyModule"})]
	internal static HierarchyNodeTypeHandlerBase FromIntPtr(nint handlePtr) { }

	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	public virtual HierarchyNodeFlags GetDefaultNodeFlags(in HierarchyNode node, HierarchyNodeFlags defaultFlags = null) { }

	private static HierarchyNodeFlags GetDefaultNodeFlags_Injected(nint _unity_self, in HierarchyNode node, HierarchyNodeFlags defaultFlags) { }

	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	public virtual int GetNodeHashCode(in HierarchyNode node) { }

	private static int GetNodeHashCode_Injected(nint _unity_self, in HierarchyNode node) { }

	[NativeMethod(IsThreadSafe = True)]
	public virtual string GetNodeTypeName() { }

	private static void GetNodeTypeName_Injected(nint _unity_self, out ManagedSpanWrapper ret) { }

	protected virtual void Initialize() { }

	[EditorBrowsable(1)]
	[FreeFunction("HierarchyNodeTypeHandlerBaseBindings::IntegrateChanges", HasExplicitThis = True, IsThreadSafe = True)]
	[Obsolete("IntegrateChanges is obsolete, it is replaced by adding commands into the hierarchy node type handler's CommandList.", False)]
	protected virtual bool IntegrateChanges(HierarchyCommandList cmdList) { }

	private static bool IntegrateChanges_Injected(nint _unity_self, nint cmdList) { }

	internal void Internal_SearchBegin(HierarchySearchQueryDescriptor query) { }

	[RequiredByNativeCode]
	private static bool InvokeChangesPending(nint handlePtr) { }

	[RequiredByNativeCode]
	private static void InvokeDispose(nint handlePtr) { }

	[RequiredByNativeCode]
	private static int InvokeGetDefaultNodeFlags(nint handlePtr, in HierarchyNode node, HierarchyNodeFlags defaultFlags) { }

	[RequiredByNativeCode]
	private static int InvokeGetNodeHashCode(nint handlePtr, in HierarchyNode node) { }

	[RequiredByNativeCode]
	private static string InvokeGetNodeTypeName(nint handlePtr) { }

	[RequiredByNativeCode]
	private static void InvokeInitialize(nint handlePtr) { }

	[RequiredByNativeCode]
	private static bool InvokeIntegrateChanges(nint handlePtr, nint cmdListPtr) { }

	[RequiredByNativeCode]
	private static void InvokeSearchEnd(nint handlePtr) { }

	[RequiredByNativeCode]
	private static bool InvokeSearchMatch(nint handlePtr, in HierarchyNode node) { }

	[RequiredByNativeCode]
	private static void InvokeViewModelPostUpdate(nint handlePtr, nint viewModelPtr) { }

	protected virtual void SearchBegin(HierarchySearchQueryDescriptor query) { }

	protected virtual void SearchEnd() { }

	protected virtual bool SearchMatch(in HierarchyNode node) { }

	[RequiredByNativeCode]
	private static bool TryGetStaticNodeType(Type handlerType, out int nodeType) { }

	protected virtual void ViewModelPostUpdate(HierarchyViewModel viewModel) { }

}

