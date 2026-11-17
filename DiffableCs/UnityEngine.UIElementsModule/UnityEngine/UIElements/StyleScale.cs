namespace UnityEngine.UIElements;

public struct StyleScale : V, T
{
	[SerializeField]
	private Scale m_Value; //Field offset: 0x0
	[SerializeField]
	private StyleKeyword m_Keyword; //Field offset: 0x10

	public StyleKeyword keyword
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Scale value
	{
		 get { } //Length: 144
		 set { } //Length: 12
	}

	public StyleScale(Scale v) { }

	public StyleScale(StyleKeyword keyword) { }

	internal StyleScale(Scale v, StyleKeyword keyword) { }

	public bool Equals(StyleScale other) { }

	public override bool Equals(object obj) { }

	public StyleKeyword get_keyword() { }

	public Scale get_value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(StyleScale lhs, StyleScale rhs) { }

	public static StyleScale op_Implicit(StyleKeyword keyword) { }

	public static StyleScale op_Implicit(Scale v) { }

	public void set_keyword(StyleKeyword value) { }

	public void set_value(Scale value) { }

	public override string ToString() { }

}

