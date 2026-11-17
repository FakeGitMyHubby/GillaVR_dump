namespace UnityEngine.UIElements.StyleSheets;

internal class StylePropertyValueMatcher : BaseStyleMatcher
{
	private List<StylePropertyValue> m_Values; //Field offset: 0x20

	private StylePropertyValue current
	{
		 get { } //Length: 132
	}

	public override bool isCurrentComma
	{
		 get { } //Length: 136
	}

	public override bool isCurrentVariable
	{
		 get { } //Length: 8
	}

	public override int valueCount
	{
		 get { } //Length: 72
	}

	public StylePropertyValueMatcher() { }

	private StylePropertyValue get_current() { }

	public override bool get_isCurrentComma() { }

	public override bool get_isCurrentVariable() { }

	public override int get_valueCount() { }

	public MatchResult Match(Expression exp, List<StylePropertyValue> values) { }

	protected override bool MatchAngle() { }

	protected override bool MatchColor() { }

	protected override bool MatchCustomIdent() { }

	protected override bool MatchFilterFunction() { }

	protected override bool MatchInteger() { }

	protected override bool MatchKeyword(string keyword) { }

	protected override bool MatchLength() { }

	protected override bool MatchMaterialPropertyValue() { }

	protected override bool MatchNumber(Expression exp) { }

	protected override bool MatchPercentage() { }

	protected override bool MatchResource() { }

	protected override bool MatchTime() { }

	protected override bool MatchUrl() { }

}

