namespace UnityEngine.UIElements;

public struct StyleTextAutoSize : IEnumerator<TResult2>, T
{
	private StyleKeyword m_Keyword; //Field offset: 0x0
	private TextAutoSize m_Value; //Field offset: 0x4

	public StyleKeyword keyword
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TextAutoSize value
	{
		 get { } //Length: 40
		 set { } //Length: 24
	}

	public StyleTextAutoSize(TextAutoSize v) { }

	public StyleTextAutoSize(StyleKeyword keyword) { }

	internal StyleTextAutoSize(TextAutoSize v, StyleKeyword keyword) { }

	public bool Equals(StyleTextAutoSize other) { }

	public override bool Equals(object obj) { }

	public StyleKeyword get_keyword() { }

	public TextAutoSize get_value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(StyleTextAutoSize lhs, StyleTextAutoSize rhs) { }

	public static StyleTextAutoSize op_Implicit(StyleKeyword keyword) { }

	public static StyleTextAutoSize op_Implicit(TextAutoSize v) { }

	public void set_keyword(StyleKeyword value) { }

	public void set_value(TextAutoSize value) { }

	public override string ToString() { }

}

