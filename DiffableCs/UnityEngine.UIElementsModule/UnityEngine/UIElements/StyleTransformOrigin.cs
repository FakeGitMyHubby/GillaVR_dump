namespace UnityEngine.UIElements;

public struct StyleTransformOrigin : TArg2, T
{
	[SerializeField]
	private TransformOrigin m_Value; //Field offset: 0x0
	[SerializeField]
	private StyleKeyword m_Keyword; //Field offset: 0x14

	public StyleKeyword keyword
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TransformOrigin value
	{
		 get { } //Length: 120
		 set { } //Length: 20
	}

	public StyleTransformOrigin(TransformOrigin v) { }

	public StyleTransformOrigin(StyleKeyword keyword) { }

	internal StyleTransformOrigin(TransformOrigin v, StyleKeyword keyword) { }

	public bool Equals(StyleTransformOrigin other) { }

	public override bool Equals(object obj) { }

	public StyleKeyword get_keyword() { }

	public TransformOrigin get_value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(StyleTransformOrigin lhs, StyleTransformOrigin rhs) { }

	public static StyleTransformOrigin op_Implicit(StyleKeyword keyword) { }

	public static StyleTransformOrigin op_Implicit(TransformOrigin v) { }

	public void set_keyword(StyleKeyword value) { }

	public void set_value(TransformOrigin value) { }

	public override string ToString() { }

}

