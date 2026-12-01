namespace Unity.Hierarchy;

public abstract class HierarchyNodeTypeHandlerBase
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToUnmanaged(HierarchyNodeTypeHandlerBase handler) { }

	}

	private static readonly Dictionary<Type, int> s_NodeTypes; //Field offset: 0x0
	internal readonly nint m_Ptr; //Field offset: 0x10
	private readonly Hierarchy m_Hierarchy; //Field offset: 0x18
	private readonly HierarchyCommandList m_CommandList; //Field offset: 0x20

	private static HierarchyNodeTypeHandlerBase() { }

	protected virtual bool ChangesPending() { }

	private static bool ChangesPending_Injected(nint _unity_self) { }

	private static nint CreateNodeTypeHandlerFromType(nint nativePtr, Type handlerType, nint hierarchyPtr, nint cmdListPtr) { }

	protected virtual void Dispose(bool disposing) { }

	internal static HierarchyNodeTypeHandlerBase FromIntPtr(nint handlePtr) { }

	public virtual HierarchyNodeFlags GetDefaultNodeFlags(in HierarchyNode node, HierarchyNodeFlags defaultFlags = null) { }

	private static HierarchyNodeFlags GetDefaultNodeFlags_Injected(nint _unity_self, in HierarchyNode node, HierarchyNodeFlags defaultFlags) { }

	public virtual int GetNodeHashCode(in HierarchyNode node) { }

	private static int GetNodeHashCode_Injected(nint _unity_self, in HierarchyNode node) { }

	public virtual string GetNodeTypeName() { }

	private static void GetNodeTypeName_Injected(nint _unity_self, out ManagedSpanWrapper ret) { }

	protected virtual void Initialize() { }

	protected virtual bool IntegrateChanges(HierarchyCommandList cmdList) { }

	private static bool IntegrateChanges_Injected(nint _unity_self, nint cmdList) { }

	internal void Internal_SearchBegin(HierarchySearchQueryDescriptor query) { }

	private static bool InvokeChangesPending(nint handlePtr) { }

	private static void InvokeDispose(nint handlePtr) { }

	private static int InvokeGetDefaultNodeFlags(nint handlePtr, in HierarchyNode node, HierarchyNodeFlags defaultFlags) { }

	private static int InvokeGetNodeHashCode(nint handlePtr, in HierarchyNode node) { }

	private static string InvokeGetNodeTypeName(nint handlePtr) { }

	private static void InvokeInitialize(nint handlePtr) { }

	private static bool InvokeIntegrateChanges(nint handlePtr, nint cmdListPtr) { }

	private static void InvokeSearchEnd(nint handlePtr) { }

	private static bool InvokeSearchMatch(nint handlePtr, in HierarchyNode node) { }

	private static void InvokeViewModelPostUpdate(nint handlePtr, nint viewModelPtr) { }

	protected virtual void SearchBegin(HierarchySearchQueryDescriptor query) { }

	protected virtual void SearchEnd() { }

	protected virtual bool SearchMatch(in HierarchyNode node) { }

	private static bool TryGetStaticNodeType(Type handlerType, out int nodeType) { }

	protected virtual void ViewModelPostUpdate(HierarchyViewModel viewModel) { }

}

