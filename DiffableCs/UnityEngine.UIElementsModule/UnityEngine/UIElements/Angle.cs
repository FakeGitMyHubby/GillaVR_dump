namespace UnityEngine.UIElements;

public struct Angle : T
{
	internal class PropertyBag
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal bool <.cctor>b__26_0() { }

			internal bool <.cctor>b__26_1() { }

		}

		private class ValueProperty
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

			public ValueProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override float GetValue(ref Angle container) { }

			public override void SetValue(ref Angle container, float value) { }

		}


		public PropertyBag() { }

	}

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

		public override AngleUnit GetValue(ref Angle container) { }

		public override void SetValue(ref Angle container, AngleUnit value) { }

	}

	private static readonly Dictionary<string, AngleUnit> s_AngleUnitLookup; //Field offset: 0x0
	[SerializeField]
	private float m_Value; //Field offset: 0x0
	[SerializeField]
	private Unit m_Unit; //Field offset: 0x4

	public AngleUnit unit
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float value
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static Angle() { }

	public Angle(float value, AngleUnit unit) { }

	private Angle(float value, Unit unit) { }

	public static Angle Degrees(float value) { }

	public bool Equals(Angle other) { }

	public override bool Equals(object obj) { }

	public AngleUnit get_unit() { }

	public float get_value() { }

	public override int GetHashCode() { }

	internal bool IsNone() { }

	internal static Angle None() { }

	public static bool op_Equality(Angle lhs, Angle rhs) { }

	public static Angle op_Implicit(float value) { }

	public static bool op_Inequality(Angle lhs, Angle rhs) { }

	public void set_unit(AngleUnit value) { }

	public void set_value(float value) { }

	public float ToDegrees() { }

	public override string ToString() { }

}

