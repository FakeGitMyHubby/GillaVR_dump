namespace UnityEngine.UIElements;

public struct FilterParameter : T
{
	[SerializeField]
	private FilterParameterType m_Type; //Field offset: 0x0
	[SerializeField]
	private float m_FloatValue; //Field offset: 0x4
	[SerializeField]
	private Color m_ColorValue; //Field offset: 0x8

	public Color colorValue
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public float floatValue
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public FilterParameterType type
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override bool Equals(object obj) { }

	public bool Equals(FilterParameter other) { }

	public Color get_colorValue() { }

	public float get_floatValue() { }

	public FilterParameterType get_type() { }

	public override int GetHashCode() { }

	public static bool op_Equality(FilterParameter a, FilterParameter b) { }

	public static bool op_Inequality(FilterParameter a, FilterParameter b) { }

	public void set_colorValue(Color value) { }

	public void set_floatValue(float value) { }

	public void set_type(FilterParameterType value) { }

	public override string ToString() { }

}

