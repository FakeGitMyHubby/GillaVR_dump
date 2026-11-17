namespace UnityEngine.UIElements;

public struct StyleLength : TCollectionAccessor, T
{
	[SerializeField]
	private Length m_Value; //Field offset: 0x0
	[SerializeField]
	private StyleKeyword m_Keyword; //Field offset: 0x8

	public StyleKeyword keyword
	{
		 get { } //Length: 8
		 set { } //Length: 52
	}

	public Length value
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public StyleLength(float v) { }

	public StyleLength(Length v) { }

	public StyleLength(StyleKeyword keyword) { }

	internal StyleLength(Length v, StyleKeyword keyword) { }

	public bool Equals(StyleLength other) { }

	public override bool Equals(object obj) { }

	public StyleKeyword get_keyword() { }

	public Length get_value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(StyleLength lhs, StyleLength rhs) { }

	public static StyleLength op_Implicit(StyleKeyword keyword) { }

	public static StyleLength op_Implicit(float v) { }

	public static StyleLength op_Implicit(Length v) { }

	public void set_keyword(StyleKeyword value) { }

	public void set_value(Length value) { }

	public override string ToString() { }

}

