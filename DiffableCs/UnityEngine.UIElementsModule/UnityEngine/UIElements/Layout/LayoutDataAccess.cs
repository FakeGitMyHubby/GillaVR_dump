namespace UnityEngine.UIElements.Layout;

[IsReadOnly]
internal struct LayoutDataAccess
{
	private readonly int m_Manager; //Field offset: 0x0
	private readonly UnmanagedDataStore m_Nodes; //Field offset: 0x8
	private readonly UnmanagedDataStore m_Configs; //Field offset: 0x20

	internal LayoutDataAccess(int manager, UnmanagedDataStore nodes, UnmanagedDataStore configs) { }

	public LayoutBaselineFunction GetBaselineFunction(UnmanagedDataHandle handle) { }

	public LayoutCacheData GetCacheData(UnmanagedDataHandle handle) { }

	public LayoutComputedData GetComputedData(UnmanagedDataHandle handle) { }

	public ComputedStyle GetComputedStyle(UnmanagedDataHandle handle) { }

	public LayoutConfigData GetConfigData(UnmanagedDataHandle handle) { }

	public LayoutMeasureFunction GetMeasureFunction(UnmanagedDataHandle handle) { }

	public LayoutNodeData GetNodeData(UnmanagedDataHandle handle) { }

	public VisualElement GetOwner(UnmanagedDataHandle handle) { }

	public PanelTransformData GetPanelTransformData(UnmanagedDataHandle handle) { }

	public VisualElementTransformData* GetTransformDataPtr(UnmanagedDataHandle handle) { }

	private T GetTypedConfigDataRef(UnmanagedDataHandle handle, LayoutConfigDataType type) { }

	private T GetTypedNodeDataRef(UnmanagedDataHandle handle, LayoutNodeDataType type) { }

	public void SetMeasureFunction(UnmanagedDataHandle handle, LayoutMeasureFunction value) { }

	public void SetOwner(UnmanagedDataHandle handle, VisualElement value) { }

}

