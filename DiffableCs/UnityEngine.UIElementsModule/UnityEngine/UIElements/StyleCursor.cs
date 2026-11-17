namespace UnityEngine.UIElements;

public struct StyleCursor : T, T1
{
	[SerializeField]
	private Cursor m_Value; //Field offset: 0x0
	[SerializeField]
	private StyleKeyword m_Keyword; //Field offset: 0x18

	public StyleKeyword keyword
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Cursor value
	{
		 get { } //Length: 40
		 set { } //Length: 24
	}

	public StyleCursor(Cursor v) { }

	public StyleCursor(StyleKeyword keyword) { }

	internal StyleCursor(Cursor v, StyleKeyword keyword) { }

	public bool Equals(StyleCursor other) { }

	public override bool Equals(object obj) { }

	public StyleKeyword get_keyword() { }

	public Cursor get_value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(StyleCursor lhs, StyleCursor rhs) { }

	public static StyleCursor op_Implicit(StyleKeyword keyword) { }

	public static StyleCursor op_Implicit(Cursor v) { }

	public void set_keyword(StyleKeyword value) { }

	public void set_value(Cursor value) { }

	public override string ToString() { }

}

