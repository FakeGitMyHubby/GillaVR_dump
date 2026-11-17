namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
internal class StyleSelector
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<StyleSelector, string> <>9__23_0; //Field offset: 0x8
		public static Predicate<StyleSelectorPart> <>9__26_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <CalculateHashes>b__26_0(StyleSelectorPart p) { }

		internal string <ToString>b__23_0(StyleSelector x) { }

	}

	[SerializeField]
	private StyleSelectorPart[] m_Parts; //Field offset: 0x10
	[SerializeField]
	private StyleSelectorRelationship m_PreviousRelationship; //Field offset: 0x18
	internal int pseudoStateMask; //Field offset: 0x1C
	internal int negatedPseudoStateMask; //Field offset: 0x20

	public StyleSelectorPart[] parts
	{
		 get { } //Length: 8
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 8
	}

	public StyleSelectorRelationship previousRelationship
	{
		 get { } //Length: 8
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 8
	}

	public StyleSelector() { }

	public StyleSelectorPart[] get_parts() { }

	public StyleSelectorRelationship get_previousRelationship() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_parts(StyleSelectorPart[] value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_previousRelationship(StyleSelectorRelationship value) { }

	public override string ToString() { }

}

