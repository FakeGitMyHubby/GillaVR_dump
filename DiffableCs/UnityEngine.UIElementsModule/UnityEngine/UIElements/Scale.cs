namespace UnityEngine.UIElements;

public struct Scale : IEnumerator<T>
{
	private class ValueProperty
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

		public ValueProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override Vector3 GetValue(ref Scale container) { }

		public override void SetValue(ref Scale container, Vector3 value) { }

	}

	private Vector3 m_Scale; //Field offset: 0x0
	private bool m_IsNone; //Field offset: 0xC

	public Vector3 value
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public Scale(Vector3 scale) { }

	public bool Equals(Scale other) { }

	public override bool Equals(object obj) { }

	public Vector3 get_value() { }

	public override int GetHashCode() { }

	internal static Scale Initial() { }

	public static Scale None() { }

	public static bool op_Equality(Scale lhs, Scale rhs) { }

	public static bool op_Inequality(Scale lhs, Scale rhs) { }

	public void set_value(Vector3 value) { }

	public override string ToString() { }

}

