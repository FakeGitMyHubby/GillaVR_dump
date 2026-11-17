namespace UnityEngine.UIElements;

public struct StyleRotate : U, T
{
	[SerializeField]
	private Rotate m_Value; //Field offset: 0x0
	[SerializeField]
	private StyleKeyword m_Keyword; //Field offset: 0x18

	public StyleKeyword keyword
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Rotate value
	{
		 get { } //Length: 284
		 set { } //Length: 24
	}

	public StyleRotate(Rotate v) { }

	public StyleRotate(StyleKeyword keyword) { }

	internal StyleRotate(Rotate v, StyleKeyword keyword) { }

	public bool Equals(StyleRotate other) { }

	public override bool Equals(object obj) { }

	public StyleKeyword get_keyword() { }

	public Rotate get_value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(StyleRotate lhs, StyleRotate rhs) { }

	public static StyleRotate op_Implicit(StyleKeyword keyword) { }

	public static StyleRotate op_Implicit(Rotate v) { }

	public void set_keyword(StyleKeyword value) { }

	public void set_value(Rotate value) { }

	public override string ToString() { }

}

