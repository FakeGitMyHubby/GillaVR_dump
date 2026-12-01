namespace UnityEngine.UIElements;

public struct Rotate : T
{
	private class AxisProperty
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

		public AxisProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override Vector3 GetValue(ref Rotate container) { }

		public override void SetValue(ref Rotate container, Vector3 value) { }

	}

	private Angle m_Angle; //Field offset: 0x0
	private Vector3 m_Axis; //Field offset: 0x8
	private bool m_IsNone; //Field offset: 0x14

	public Angle angle
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal Vector3 axis
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public Rotate(Angle angle, Vector3 axis) { }

	public Rotate(Angle angle) { }

	public Rotate(Quaternion quaternion) { }

	public bool Equals(Rotate other) { }

	public override bool Equals(object obj) { }

	public Angle get_angle() { }

	internal Vector3 get_axis() { }

	public override int GetHashCode() { }

	internal static Rotate Initial() { }

	public static Rotate None() { }

	public static bool op_Equality(Rotate lhs, Rotate rhs) { }

	public static bool op_Inequality(Rotate lhs, Rotate rhs) { }

	public void set_angle(Angle value) { }

	internal void set_axis(Vector3 value) { }

	internal Quaternion ToQuaternion() { }

	public override string ToString() { }

}

