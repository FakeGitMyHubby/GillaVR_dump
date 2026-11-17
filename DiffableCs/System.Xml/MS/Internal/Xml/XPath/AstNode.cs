namespace MS.Internal.Xml.XPath;

internal abstract class AstNode
{
	public enum DurationType : int
	{
		Duration = null,
		YearMonthDuration = null,
		DayTimeDuration = null,
	}


	public abstract XPathResultType ReturnType
	{
		 get { } //Length: 0
	}

	public abstract AstType Type
	{
		 get { } //Length: 0
	}

	protected AstNode() { }

	public abstract XPathResultType get_ReturnType() { }

	public abstract AstType get_Type() { }

}

