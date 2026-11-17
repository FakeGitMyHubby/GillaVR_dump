namespace UnityEngine.UIElements;

public struct StyleBackgroundPosition : T, TValue
{
	[SerializeField]
	private BackgroundPosition m_Value; //Field offset: 0x0
	[SerializeField]
	private StyleKeyword m_Keyword; //Field offset: 0xC

	public StyleKeyword keyword
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public BackgroundPosition value
	{
		 get { } //Length: 36
		 set { } //Length: 12
	}

	public StyleBackgroundPosition(BackgroundPosition v) { }

	public StyleBackgroundPosition(StyleKeyword keyword) { }

	internal StyleBackgroundPosition(BackgroundPosition v, StyleKeyword keyword) { }

	public bool Equals(StyleBackgroundPosition other) { }

	public override bool Equals(object obj) { }

	public StyleKeyword get_keyword() { }

	public BackgroundPosition get_value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(StyleBackgroundPosition lhs, StyleBackgroundPosition rhs) { }

	public static StyleBackgroundPosition op_Implicit(StyleKeyword keyword) { }

	public static StyleBackgroundPosition op_Implicit(BackgroundPosition v) { }

	public void set_keyword(StyleKeyword value) { }

	public void set_value(BackgroundPosition value) { }

	public override string ToString() { }

}

