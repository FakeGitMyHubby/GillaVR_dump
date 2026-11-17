namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
internal static class DataBindingUtility
{
	public struct IgnoreUIChangesScope : T2
	{
		private IgnoreUIChangesData m_ScopeData; //Field offset: 0x0
		private DataBindingManager manager; //Field offset: 0xA8

		internal IgnoreUIChangesScope(DataBindingManager manager, VisualElement target, BindingId bindingId, Binding binding) { }

		public void Dispose() { }

	}

	private static readonly ObjectPool<TypePathVisitor> k_TypeVisitors; //Field offset: 0x0
	private static readonly ObjectPool<AutoCompletePathVisitor> k_AutoCompleteVisitors; //Field offset: 0x8
	private static readonly Regex s_ReplaceIndices; //Field offset: 0x10

	private static DataBindingUtility() { }

	public static bool TryGetBinding(VisualElement element, in BindingId bindingId, out BindingInfo bindingInfo) { }

}

