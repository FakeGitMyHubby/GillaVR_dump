namespace UnityEngine.UIElements;

public struct Length : T
{
	private class UnitProperty
	{
		[CompilerGenerated]
		private readonly string <Name>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

		public override bool IsReadOnly
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public override string Name
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public UnitProperty() { }

		[CompilerGenerated]
		public override bool get_IsReadOnly() { }

		[CompilerGenerated]
		public override string get_Name() { }

		public override LengthUnit GetValue(ref Length container) { }

		public override void SetValue(ref Length container, LengthUnit value) { }

	}

	[SerializeField]
	private float m_Value; //Field offset: 0x0
	[SerializeField]
	private LayoutUnit m_Unit; //Field offset: 0x4

	internal float pixelValue
	{
		 get { } //Length: 24
	}

	public LengthUnit unit
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float value
	{
		 get { } //Length: 8
		 set { } //Length: 40
	}

	private Length(float value, LayoutUnit unit) { }

	public Length(float value, LengthUnit unit) { }

	public Length(float value) { }

	public static Length Auto() { }

	public override bool Equals(object obj) { }

	public bool Equals(Length other) { }

	internal float get_pixelValue() { }

	public LengthUnit get_unit() { }

	public float get_value() { }

	public override int GetHashCode() { }

	public bool IsAuto() { }

	public bool IsNone() { }

	public static Length None() { }

	public static bool op_Equality(Length lhs, Length rhs) { }

	public static Length op_Implicit(float value) { }

	public static bool op_Inequality(Length lhs, Length rhs) { }

	public static Length Percent(float value) { }

	public static Length Pixels(float value) { }

	public void set_unit(LengthUnit value) { }

	public void set_value(float value) { }

	public override string ToString() { }

}

