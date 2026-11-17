namespace UnityEngine.UIElements;

public struct TimeValue : U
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

		public override TimeUnit GetValue(ref TimeValue container) { }

		public override void SetValue(ref TimeValue container, TimeUnit value) { }

	}

	[SerializeField]
	private float m_Value; //Field offset: 0x0
	[SerializeField]
	private TimeUnit m_Unit; //Field offset: 0x4

	public TimeUnit unit
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float value
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TimeValue(float value) { }

	public TimeValue(float value, TimeUnit unit) { }

	public bool Equals(TimeValue other) { }

	public override bool Equals(object obj) { }

	public TimeUnit get_unit() { }

	public float get_value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(TimeValue lhs, TimeValue rhs) { }

	public static TimeValue op_Implicit(float value) { }

	public static bool op_Inequality(TimeValue lhs, TimeValue rhs) { }

	public void set_unit(TimeUnit value) { }

	public void set_value(float value) { }

	public override string ToString() { }

}

