namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
internal class StyleRule
{
	[SerializeField]
	private StyleComplexSelector[] m_ComplexSelectors; //Field offset: 0x10
	[SerializeField]
	private StyleProperty[] m_Properties; //Field offset: 0x18
	[SerializeField]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal int line; //Field offset: 0x20
	[CompilerGenerated]
	private StyleSheet <styleSheet>k__BackingField; //Field offset: 0x28
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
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
		[CompilerGenerated]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal StyleRule(StyleSheet styleSheet) { }

	public StyleProperty AddProperty(string propertyName) { }

	private void AddPropertyToArray(StyleProperty property) { }

	public StyleComplexSelector AddSelector(string selectorStr) { }

	public StyleComplexSelector[] get_complexSelectors() { }

	public StyleProperty[] get_properties() { }

	[CompilerGenerated]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
	internal StyleSheet get_styleSheet() { }

	[CompilerGenerated]
	internal void set_styleSheet(StyleSheet value) { }

	public bool TryAddSelector(string selectorStr, out StyleComplexSelector selector, out string error) { }

}

