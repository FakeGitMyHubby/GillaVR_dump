namespace UnityEngine.UIElements;

internal class StyleRule
{
	private StyleComplexSelector[] m_ComplexSelectors; //Field offset: 0x10
	private StyleProperty[] m_Properties; //Field offset: 0x18
	internal int line; //Field offset: 0x20
	private StyleSheet <styleSheet>k__BackingField; //Field offset: 0x28
	internal int customPropertiesCount; //Field offset: 0x30

	public StyleComplexSelector[] complexSelectors
	{
		 get { } //Length: 8
	}

	public StyleProperty[] properties
	{
		 get { } //Length: 8
	}

	internal StyleSheet styleSheet
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal StyleRule(StyleSheet styleSheet) { }

	public StyleProperty AddProperty(string propertyName) { }

	private void AddPropertyToArray(StyleProperty property) { }

	public StyleComplexSelector AddSelector(string selectorStr) { }

	public StyleComplexSelector[] get_complexSelectors() { }

	public StyleProperty[] get_properties() { }

	internal StyleSheet get_styleSheet() { }

	internal void set_styleSheet(StyleSheet value) { }

	public bool TryAddSelector(string selectorStr, out StyleComplexSelector selector, out string error) { }

}

