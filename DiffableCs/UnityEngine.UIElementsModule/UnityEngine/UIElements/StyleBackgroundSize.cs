namespace UnityEngine.UIElements;

public struct StyleBackgroundSize : T, TForwardTo
{
	[SerializeField]
	private BackgroundSize m_Value; //Field offset: 0x0
	[SerializeField]
	private StyleKeyword m_Keyword; //Field offset: 0x14

	public StyleKeyword keyword
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public BackgroundSize value
	{
		 get { } //Length: 40
		 set { } //Length: 20
	}

	public StyleBackgroundSize(BackgroundSize v) { }

	public StyleBackgroundSize(StyleKeyword keyword) { }

	internal StyleBackgroundSize(BackgroundSize v, StyleKeyword keyword) { }

	public bool Equals(StyleBackgroundSize other) { }

	public override bool Equals(object obj) { }

	public StyleKeyword get_keyword() { }

	public BackgroundSize get_value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(StyleBackgroundSize lhs, StyleBackgroundSize rhs) { }

	public static StyleBackgroundSize op_Implicit(StyleKeyword keyword) { }

	public static StyleBackgroundSize op_Implicit(BackgroundSize v) { }

	public void set_keyword(StyleKeyword value) { }

	public void set_value(BackgroundSize value) { }

	public override string ToString() { }

}

