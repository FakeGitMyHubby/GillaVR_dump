namespace UnityEngine.UIElements;

public struct StyleEnum`1 : T1, T
{
	[SerializeField]
	private T m_Value; //Field offset: 0x0
	[SerializeField]
	private StyleKeyword m_Keyword; //Field offset: 0x0

	public StyleKeyword keyword
	{
		 get { } //Length: 72
		 set { } //Length: 80
	}

	public T value
	{
		 get { } //Length: 224
		 set { } //Length: 284
	}

	public StyleEnum`1(T v) { }

	public StyleEnum`1(StyleKeyword keyword) { }

	internal StyleEnum`1(T v, StyleKeyword keyword) { }

	public bool Equals(StyleEnum<T> other) { }

	public override bool Equals(object obj) { }

	public StyleKeyword get_keyword() { }

	public T get_value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(StyleEnum<T> lhs, StyleEnum<T> rhs) { }

	public static StyleEnum<T> op_Implicit(StyleKeyword keyword) { }

	public static StyleEnum<T> op_Implicit(T v) { }

	public static bool op_Inequality(StyleEnum<T> lhs, StyleEnum<T> rhs) { }

	public void set_keyword(StyleKeyword value) { }

	public void set_value(T value) { }

	public override string ToString() { }

}

