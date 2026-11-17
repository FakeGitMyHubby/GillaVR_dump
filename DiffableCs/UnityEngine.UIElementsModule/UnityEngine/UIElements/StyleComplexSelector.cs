namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
internal class StyleComplexSelector
{
	[CompilerGenerated]
	private static class <>O
	{
		public static Comparison<StyleSelectorPart> <0>__StyleSelectorPartCompare; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	public struct <hashes>e__FixedBuffer
	{
		public int FixedElementField; //Field offset: 0x0

	}

	private struct PseudoStateData
	{
		public readonly PseudoStates state; //Field offset: 0x0
		public readonly bool negate; //Field offset: 0x4

		public PseudoStateData(PseudoStates state, bool negate) { }

	}

	private static Dictionary<string, PseudoStateData> s_PseudoStates; //Field offset: 0x0
	private static readonly List<StyleSelectorPart> s_HashList; //Field offset: 0x8
	public Hashes ancestorHashes; //Field offset: 0x10
	[SerializeField]
	private Specificity m_Specificity; //Field offset: 0x20
	[CompilerGenerated]
	private StyleRule <rule>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private StyleSelector[] m_Selectors; //Field offset: 0x30
	[SerializeField]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int ruleIndex; //Field offset: 0x38
	internal StyleComplexSelector nextInTable; //Field offset: 0x40
	internal int orderInStyleSheet; //Field offset: 0x48

	public bool isSimple
	{
		 get { } //Length: 32
	}

	public StyleRule rule
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 8
	}

	public StyleSelector[] selectors
	{
		 get { } //Length: 8
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 8
	}

	public Specificity specificity
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	private static StyleComplexSelector() { }

	internal StyleComplexSelector() { }

	internal void CachePseudoStateMasks(StyleSheet styleSheet) { }

	internal void CalculateHashes() { }

	public bool get_isSimple() { }

	[CompilerGenerated]
	public StyleRule get_rule() { }

	public StyleSelector[] get_selectors() { }

	public Specificity get_specificity() { }

	[CompilerGenerated]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_rule(StyleRule value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_selectors(StyleSelector[] value) { }

	internal void set_specificity(Specificity value) { }

	private static int StyleSelectorPartCompare(StyleSelectorPart x, StyleSelectorPart y) { }

	public override string ToString() { }

}

