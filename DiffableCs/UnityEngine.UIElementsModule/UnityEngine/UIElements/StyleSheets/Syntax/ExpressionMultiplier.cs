namespace UnityEngine.UIElements.StyleSheets.Syntax;

internal struct ExpressionMultiplier
{
	private ExpressionMultiplierType m_Type; //Field offset: 0x0
	public int min; //Field offset: 0x4
	public int max; //Field offset: 0x8

	public ExpressionMultiplierType type
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public ExpressionMultiplier(ExpressionMultiplierType type = null) { }

	public ExpressionMultiplierType get_type() { }

	public void set_type(ExpressionMultiplierType value) { }

	private void SetType(ExpressionMultiplierType value) { }

}

