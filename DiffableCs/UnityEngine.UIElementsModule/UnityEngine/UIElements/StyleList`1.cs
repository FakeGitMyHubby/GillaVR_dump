namespace UnityEngine.UIElements;

public struct StyleList`1 : TTo, T
{
	[SerializeField]
	private StyleKeyword m_Keyword; //Field offset: 0x0
	[SerializeField]
	private List<T> m_Value; //Field offset: 0x0

	public StyleKeyword keyword
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public List<T> value
	{
		 get { } //Length: 24
		 set { } //Length: 28
	}

	public StyleList`1(List<T> v) { }

	public StyleList`1(StyleKeyword keyword) { }

	internal StyleList`1(List<T> v, StyleKeyword keyword) { }

	public bool Equals(StyleList<T> other) { }

	public override bool Equals(object obj) { }

	public StyleKeyword get_keyword() { }

	public List<T> get_value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(StyleList<T> lhs, StyleList<T> rhs) { }

	public static StyleList<T> op_Implicit(StyleKeyword keyword) { }

	public static StyleList<T> op_Implicit(List<T> v) { }

	public void set_keyword(StyleKeyword value) { }

	public void set_value(List<T> value) { }

	public override string ToString() { }

}

