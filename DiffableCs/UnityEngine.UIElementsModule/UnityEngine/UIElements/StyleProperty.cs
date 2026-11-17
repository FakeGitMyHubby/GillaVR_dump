namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
internal class StyleProperty
{
	[SerializeField]
	private StylePropertyId m_Id; //Field offset: 0x10
	[SerializeField]
	private string m_CustomName; //Field offset: 0x18
	[SerializeField]
	private int m_Line; //Field offset: 0x20
	[SerializeField]
	private StyleValueHandle[] m_Values; //Field offset: 0x28
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool requireVariableResolve; //Field offset: 0x30

	internal int handleCount
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		 get { } //Length: 24
	}

	public StylePropertyId id
	{
		 get { } //Length: 8
	}

	internal bool isCustomProperty
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		 get { } //Length: 16
	}

	public string name
	{
		 get { } //Length: 208
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 4
	}

	public StyleValueHandle[] values
	{
		 get { } //Length: 8
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 8
	}

	internal StyleProperty() { }

	internal void CacheId(string value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static float ConvertDimensionToFilterFloat(Dimension dim) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int get_handleCount() { }

	public StylePropertyId get_id() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool get_isCustomProperty() { }

	public string get_name() { }

	public StyleValueHandle[] get_values() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_name(string value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_values(StyleValueHandle[] value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static FilterFunctionType ToFilterFunctionType(StyleValueFunction function) { }

	public bool TryGetMaterialDefinition(StyleSheet styleSheet, ref UnmanagedMaterialDefinition value) { }

}

