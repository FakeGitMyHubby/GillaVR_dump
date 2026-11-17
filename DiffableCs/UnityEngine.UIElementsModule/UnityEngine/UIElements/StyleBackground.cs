namespace UnityEngine.UIElements;

public struct StyleBackground : T, TValue
{
	[SerializeField]
	private Background m_Value; //Field offset: 0x0
	[SerializeField]
	private StyleKeyword m_Keyword; //Field offset: 0x20

	public StyleKeyword keyword
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Background value
	{
		 get { } //Length: 32
		 set { } //Length: 36
	}

	public StyleBackground(Background v) { }

	public StyleBackground(StyleKeyword keyword) { }

	internal StyleBackground(Background v, StyleKeyword keyword) { }

	public bool Equals(StyleBackground other) { }

	public override bool Equals(object obj) { }

	public StyleKeyword get_keyword() { }

	public Background get_value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(StyleBackground lhs, StyleBackground rhs) { }

	public static StyleBackground op_Implicit(StyleKeyword keyword) { }

	public static StyleBackground op_Implicit(Background v) { }

	public void set_keyword(StyleKeyword value) { }

	public void set_value(Background value) { }

	public override string ToString() { }

}

