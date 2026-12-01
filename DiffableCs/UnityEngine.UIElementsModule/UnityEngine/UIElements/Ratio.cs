namespace UnityEngine.UIElements;

public struct Ratio : IEnumerator<K>
{
	private class AutoProperty
	{
		private readonly string <Name>k__BackingField; //Field offset: 0x18
		private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public override string Name
		{
			 get { } //Length: 8
		}

		public AutoProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override bool GetValue(ref Ratio container) { }

		public override void SetValue(ref Ratio container, bool value) { }

	}

	private readonly float m_Value; //Field offset: 0x0

	public float value
	{
		 get { } //Length: 8
	}

	public Ratio(float value) { }

	public static Ratio Auto() { }

	public bool Equals(Ratio other) { }

	public override bool Equals(object obj) { }

	public float get_value() { }

	public override int GetHashCode() { }

	public bool IsAuto() { }

	public static bool op_Equality(Ratio lhs, Ratio rhs) { }

	public static Ratio op_Implicit(float value) { }

	public static float op_Implicit(Ratio value) { }

	public static bool op_Inequality(Ratio lhs, Ratio rhs) { }

	public override string ToString() { }

}

