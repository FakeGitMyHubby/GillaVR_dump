namespace UnityEngine.UIElements;

public struct StyleBackgroundRepeat : T, TImplementation
{
	[SerializeField]
	private BackgroundRepeat m_Value; //Field offset: 0x0
	[SerializeField]
	private StyleKeyword m_Keyword; //Field offset: 0x8

	public StyleKeyword keyword
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public BackgroundRepeat value
	{
		 get { } //Length: 24
		 set { } //Length: 12
	}

	public StyleBackgroundRepeat(BackgroundRepeat v) { }

	public StyleBackgroundRepeat(StyleKeyword keyword) { }

	internal StyleBackgroundRepeat(BackgroundRepeat v, StyleKeyword keyword) { }

	public bool Equals(StyleBackgroundRepeat other) { }

	public override bool Equals(object obj) { }

	public StyleKeyword get_keyword() { }

	public BackgroundRepeat get_value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(StyleBackgroundRepeat lhs, StyleBackgroundRepeat rhs) { }

	public static StyleBackgroundRepeat op_Implicit(StyleKeyword keyword) { }

	public static StyleBackgroundRepeat op_Implicit(BackgroundRepeat v) { }

	public void set_keyword(StyleKeyword value) { }

	public void set_value(BackgroundRepeat value) { }

	public override string ToString() { }

}

