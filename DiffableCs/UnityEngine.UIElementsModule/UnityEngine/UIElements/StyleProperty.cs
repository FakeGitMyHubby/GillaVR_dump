namespace UnityEngine.UIElements;

internal class StyleProperty
{
	private StylePropertyId m_Id; //Field offset: 0x10
	private string m_CustomName; //Field offset: 0x18
	private int m_Line; //Field offset: 0x20
	private StyleValueHandle[] m_Values; //Field offset: 0x28
	internal bool requireVariableResolve; //Field offset: 0x30

	internal int handleCount
	{
		 get { } //Length: 24
	}

	public StylePropertyId id
	{
		 get { } //Length: 8
	}

	internal bool isCustomProperty
	{
		 get { } //Length: 16
	}

	public string name
	{
		 get { } //Length: 208
		internal set { } //Length: 4
	}

	public StyleValueHandle[] values
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	internal StyleProperty() { }

	internal void CacheId(string value) { }

	internal static float ConvertDimensionToFilterFloat(Dimension dim) { }

	internal int get_handleCount() { }

	public StylePropertyId get_id() { }

	internal bool get_isCustomProperty() { }

	public string get_name() { }

	public StyleValueHandle[] get_values() { }

	internal void set_name(string value) { }

	internal void set_values(StyleValueHandle[] value) { }

	internal static FilterFunctionType ToFilterFunctionType(StyleValueFunction function) { }

	public bool TryGetMaterialDefinition(StyleSheet styleSheet, ref UnmanagedMaterialDefinition value) { }

}

