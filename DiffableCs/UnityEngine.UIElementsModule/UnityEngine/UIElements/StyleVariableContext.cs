namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
internal class StyleVariableContext
{
	internal enum OrderedSelectorType : int
	{
		None = null,
		Name = null,
		Type = null,
		Class = null,
		Length = null,
	}

	public static readonly StyleVariableContext none; //Field offset: 0x0
	private int m_VariableHash; //Field offset: 0x10
	private List<StyleVariable> m_Variables; //Field offset: 0x18
	private List<int> m_SortedHash; //Field offset: 0x20
	private List<int> m_UnsortedHash; //Field offset: 0x28

	private static StyleVariableContext() { }

	public StyleVariableContext() { }

	public StyleVariableContext(StyleVariableContext other) { }

	[CompilerGenerated]
	internal static int <Add>g__ComputeOrderSensitiveHash|7_0(int index, ref <>c__DisplayClass7_0 unnamed_param_1) { }

	public void Add(StyleVariable sv) { }

	public void AddInitialRange(StyleVariableContext other) { }

	public void Clear() { }

	public int GetVariableHash() { }

	public bool TryFindVariable(string name, out StyleVariable v) { }

}

