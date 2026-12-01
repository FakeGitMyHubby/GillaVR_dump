namespace UnityEngine.UIElements;

public struct UQueryBuilder`1 : T
{
	private List<StyleSelector> m_StyleSelectors; //Field offset: 0x0
	private List<StyleSelectorPart> m_Parts; //Field offset: 0x0
	private VisualElement m_Element; //Field offset: 0x0
	private List<RuleMatcher> m_Matchers; //Field offset: 0x0
	private StyleSelectorRelationship m_Relationship; //Field offset: 0x0
	private int pseudoStatesMask; //Field offset: 0x0
	private int negatedPseudoStatesMask; //Field offset: 0x0

	private List<StyleSelectorPart> parts
	{
		 get { } //Length: 132
	}

	private List<StyleSelector> styleSelectors
	{
		 get { } //Length: 132
	}

	public UQueryBuilder`1(VisualElement visualElement) { }

	private void AddClass(string c) { }

	private void AddClasses(string[] classes) { }

	private void AddName(string id) { }

	private void AddPseudoStatesRuleIfNecessasy() { }

	private UQueryBuilder<T2> AddRelationship(StyleSelectorRelationship relationship) { }

	private void AddType() { }

	public UQueryState<T2> Build() { }

	public UQueryBuilder<T2> Class(string classname) { }

	private bool CurrentSelectorEmpty() { }

	public bool Equals(UQueryBuilder<T2> other) { }

	public override bool Equals(object obj) { }

	private void FinishCurrentSelector() { }

	private void FinishSelector() { }

	private List<StyleSelectorPart> get_parts() { }

	private List<StyleSelector> get_styleSelectors() { }

	public override int GetHashCode() { }

	public UQueryBuilder<T2> Name(string id) { }

	public UQueryBuilder<T> OfType(string name = null, string[] classes) { }

	internal UQueryBuilder<T2> SingleBaseType() { }

}

