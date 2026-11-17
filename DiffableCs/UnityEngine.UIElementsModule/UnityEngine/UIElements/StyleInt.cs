namespace UnityEngine.UIElements;

public struct StyleInt : T1, T
{
	[SerializeField]
	private int m_Value; //Field offset: 0x0
	[SerializeField]
	private StyleKeyword m_Keyword; //Field offset: 0x4

	public StyleKeyword keyword
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int value
	{
		 get { } //Length: 24
		 set { } //Length: 8
	}

	public StyleInt(int v) { }

	public StyleInt(StyleKeyword keyword) { }

	internal StyleInt(int v, StyleKeyword keyword) { }

	public bool Equals(StyleInt other) { }

	public override bool Equals(object obj) { }

	public StyleKeyword get_keyword() { }

	public int get_value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(StyleInt lhs, StyleInt rhs) { }

	public static StyleInt op_Implicit(StyleKeyword keyword) { }

	public static StyleInt op_Implicit(int v) { }

	public void set_keyword(StyleKeyword value) { }

	public void set_value(int value) { }

	public override string ToString() { }

}

