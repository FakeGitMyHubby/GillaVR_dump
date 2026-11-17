namespace UnityEngine.UIElements;

public struct StyleTextShadow : TBaseTypeInList, T
{
	[SerializeField]
	private StyleKeyword m_Keyword; //Field offset: 0x0
	[SerializeField]
	private TextShadow m_Value; //Field offset: 0x4

	public StyleKeyword keyword
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TextShadow value
	{
		 get { } //Length: 44
		 set { } //Length: 32
	}

	public StyleTextShadow(TextShadow v) { }

	public StyleTextShadow(StyleKeyword keyword) { }

	internal StyleTextShadow(TextShadow v, StyleKeyword keyword) { }

	public bool Equals(StyleTextShadow other) { }

	public override bool Equals(object obj) { }

	public StyleKeyword get_keyword() { }

	public TextShadow get_value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(StyleTextShadow lhs, StyleTextShadow rhs) { }

	public static StyleTextShadow op_Implicit(StyleKeyword keyword) { }

	public static StyleTextShadow op_Implicit(TextShadow v) { }

	public void set_keyword(StyleKeyword value) { }

	public void set_value(TextShadow value) { }

	public override string ToString() { }

}

