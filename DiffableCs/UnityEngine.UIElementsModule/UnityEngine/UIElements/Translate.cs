namespace UnityEngine.UIElements;

public struct Translate : T2
{
	private class ZProperty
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

		public ZProperty() { }

		[CompilerGenerated]
		public override bool get_IsReadOnly() { }

		[CompilerGenerated]
		public override string get_Name() { }

		public override float GetValue(ref Translate container) { }

		public override void SetValue(ref Translate container, float value) { }

	}

	[SerializeField]
	private Length m_X; //Field offset: 0x0
	[SerializeField]
	private Length m_Y; //Field offset: 0x8
	[SerializeField]
	private float m_Z; //Field offset: 0x10
	[SerializeField]
	private bool m_isNone; //Field offset: 0x14

	public Length x
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Length y
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float z
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Translate(Length x, Length y, float z) { }

	internal Translate(Vector3 v) { }

	public bool Equals(Translate other) { }

	public override bool Equals(object obj) { }

	public Length get_x() { }

	public Length get_y() { }

	public float get_z() { }

	public override int GetHashCode() { }

	public static Translate None() { }

	public static bool op_Equality(Translate lhs, Translate rhs) { }

	public static Translate op_Implicit(Vector3 v) { }

	public static bool op_Inequality(Translate lhs, Translate rhs) { }

	public void set_x(Length value) { }

	public void set_y(Length value) { }

	public void set_z(float value) { }

	public override string ToString() { }

}

