namespace UnityEngine.UIElements;

public struct StyleColor : T, T1
{
	[SerializeField]
	private Color m_Value; //Field offset: 0x0
	[SerializeField]
	private StyleKeyword m_Keyword; //Field offset: 0x10

	public StyleKeyword keyword
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Color value
	{
		 get { } //Length: 40
		 set { } //Length: 16
	}

	public StyleColor(Color v) { }

	public StyleColor(StyleKeyword keyword) { }

	internal StyleColor(Color v, StyleKeyword keyword) { }

	public bool Equals(StyleColor other) { }

	public override bool Equals(object obj) { }

	public StyleKeyword get_keyword() { }

	public Color get_value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(StyleColor lhs, StyleColor rhs) { }

	public static StyleColor op_Implicit(StyleKeyword keyword) { }

	public static StyleColor op_Implicit(Color v) { }

	public void set_keyword(StyleKeyword value) { }

	public void set_value(Color value) { }

	public override string ToString() { }

}

