namespace UnityEngine.UIElements;

public struct StyleTranslate : U, T
{
	[SerializeField]
	private Translate m_Value; //Field offset: 0x0
	[SerializeField]
	private StyleKeyword m_Keyword; //Field offset: 0x18

	public StyleKeyword keyword
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Translate value
	{
		 get { } //Length: 232
		 set { } //Length: 24
	}

	public StyleTranslate(Translate v) { }

	public StyleTranslate(StyleKeyword keyword) { }

	internal StyleTranslate(Translate v, StyleKeyword keyword) { }

	public bool Equals(StyleTranslate other) { }

	public override bool Equals(object obj) { }

	public StyleKeyword get_keyword() { }

	public Translate get_value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(StyleTranslate lhs, StyleTranslate rhs) { }

	public static StyleTranslate op_Implicit(StyleKeyword keyword) { }

	public static StyleTranslate op_Implicit(Translate v) { }

	public static StyleTranslate op_Implicit(Vector3 v) { }

	public void set_keyword(StyleKeyword value) { }

	public void set_value(Translate value) { }

	public override string ToString() { }

}

