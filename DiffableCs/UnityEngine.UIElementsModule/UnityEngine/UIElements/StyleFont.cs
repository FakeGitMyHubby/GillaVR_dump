namespace UnityEngine.UIElements;

public struct StyleFont : T1, T
{
	[SerializeField]
	private Font m_Value; //Field offset: 0x0
	[SerializeField]
	private StyleKeyword m_Keyword; //Field offset: 0x8

	public StyleKeyword keyword
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Font value
	{
		 get { } //Length: 24
		 set { } //Length: 28
	}

	public StyleFont(Font v) { }

	public StyleFont(StyleKeyword keyword) { }

	internal StyleFont(Font v, StyleKeyword keyword) { }

	public bool Equals(StyleFont other) { }

	public override bool Equals(object obj) { }

	public StyleKeyword get_keyword() { }

	public Font get_value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(StyleFont lhs, StyleFont rhs) { }

	public static StyleFont op_Implicit(StyleKeyword keyword) { }

	public static StyleFont op_Implicit(Font v) { }

	public void set_keyword(StyleKeyword value) { }

	public void set_value(Font value) { }

	public override string ToString() { }

}

